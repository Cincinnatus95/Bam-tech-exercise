using Microsoft.AspNetCore.Diagnostics;

public class GlobalHttpExeptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = 500;
        httpContext.Response.ContentType = "text/HTML";

        await httpContext.Response.WriteAsync("<p>an error has occured</p>");
        return true;
    }
}