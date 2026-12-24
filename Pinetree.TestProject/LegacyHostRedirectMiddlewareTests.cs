using Microsoft.AspNetCore.Http;
using Pinetree.Middleware;

namespace Pinetree.TestProject;

[TestClass]
public class LegacyHostRedirectMiddlewareTests
{
    [TestMethod]
    [DataRow("GET", "/", "", "https://pinetree.binnmti.net/")]
    [DataRow("HEAD", "/play", "", "https://pinetree.binnmti.net/play")]
    [DataRow("GET", "/View/binnmti/日本 語", "?a=1&b=%E3%81%82", "https://pinetree.binnmti.net/View/binnmti/%E6%97%A5%E6%9C%AC%20%E8%AA%9E?a=1&b=%E3%81%82")]
    public async Task LegacyHost_RedirectsPermanentlyKeepingPathAndQuery(string method, string path, string query, string expected)
    {
        var (context, nextCalled) = await InvokeAsync(method, "pine-tree.site", path, query);

        Assert.IsFalse(nextCalled);
        Assert.AreEqual(StatusCodes.Status301MovedPermanently, context.Response.StatusCode);
        Assert.AreEqual(expected, context.Response.Headers.Location.ToString());
    }

    [TestMethod]
    [DataRow("GET", "pinetree.binnmti.net")]
    [DataRow("GET", "pinetree.azurewebsites.net")]
    [DataRow("GET", "pinetree-staging.azurewebsites.net")]
    [DataRow("GET", "localhost")]
    [DataRow("POST", "pine-tree.site")]
    public async Task OtherRequests_PassThrough(string method, string host)
    {
        var (_, nextCalled) = await InvokeAsync(method, host, "/api/payments/webhook", "");

        Assert.IsTrue(nextCalled);
    }

    private static async Task<(HttpContext Context, bool NextCalled)> InvokeAsync(string method, string host, string path, string query)
    {
        var nextCalled = false;
        var middleware = new LegacyHostRedirectMiddleware(_ =>
        {
            nextCalled = true;
            return Task.CompletedTask;
        });
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Scheme = "https";
        context.Request.Host = new HostString(host);
        context.Request.Path = path;
        context.Request.QueryString = new QueryString(query);

        await middleware.InvokeAsync(context);
        return (context, nextCalled);
    }
}
