using HotChocolate.Execution;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

namespace Nntc.HotChocolate.Test;

public class TestEmptyDictionaryKeys
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "xUnit1051:Calls to methods which accept CancellationToken should use TestContext.Current.CancellationToken", Justification = "<Pending>")]
    [Fact]
    public async Task InsertFunctionWithDirective__GetModifiedResponse()
	{
        var executor = await new ServiceCollection()
            .AddGraphQL()
            .AddQueryType(q => q.Field("data").Resolve(ctx => new Dictionary<string, object?>() { { "", 1 } }).Type<AnyType>())
            .AddTypeConverter<Dictionary<string, object?>, JsonElement>(value => JsonSerializer.SerializeToElement(value))
            .BuildRequestExecutorAsync();
        var response = await executor.ExecuteAsync("query { data }");
        var operationResult = response.ExpectOperationResult();
        Assert.Empty(operationResult!.Errors);
    }
}


