using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.CustomeMiddlewares
{
    public class ExceptionHandlerMiddleware(RequestDelegate _next, ILogger<ExceptionHandlerMiddleware> _logger)
    {
        public async Task InvokeAsync(HttpContext http)
        {
            try
            {
                await _next.Invoke(http);
            }
            catch (Exception ex)
            {
                http.Response.StatusCode=StatusCodes.Status500InternalServerError;
                _logger.LogError(ex, "An unhandled exception occurred during request processing");
                var problem = new ProblemDetails { Detail=ex.Message, Status=StatusCodes.Status500InternalServerError, Instance=http.Request.Path, Title="ServerError" };
                await http.Response.WriteAsJsonAsync(problem);
            }
        }
    }
}
