namespace Pinetree.Middleware;

public class LegacyHostRedirectMiddleware(RequestDelegate next)
{
    private const string LegacyHost = "pine-tree.site";
    private const string CurrentOrigin = "https://pinetree.binnmti.net";

    public Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        // POST stays on the legacy host because webhook senders do not follow redirects
        var isPageRequest = HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method);
        if (!isPageRequest || !string.Equals(request.Host.Host, LegacyHost, StringComparison.OrdinalIgnoreCase))
        {
            return next(context);
        }

        context.Response.Redirect($"{CurrentOrigin}{request.PathBase}{request.Path}{request.QueryString}", permanent: true);
        return Task.CompletedTask;
    }
}
