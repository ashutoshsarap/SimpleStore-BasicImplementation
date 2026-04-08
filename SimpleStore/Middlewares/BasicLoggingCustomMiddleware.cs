using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace SimpleStore.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class BasicLoggingCustomMiddleware 
    {
        //Stores the reference of next middleware in the pipeline
        private readonly RequestDelegate _next;

        //Constructor to initialize the next middleware reference
        //The next parameter is automatically provided by the framework when the middleware is added to the pipeline
        //This constructor is called when the middleware is added to the pipeline using app.UseMiddleware<BasicLoggingCustomMiddleware>()
        public BasicLoggingCustomMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        //Invoke method is called for each HTTP request that passes through the middleware
        //This is the entry point of the middleware where you can perform your custom logic
        //httpContext parameter provides access to the current HTTP request and response objects, as well as other context information
        //We need HttpContext to read request details and log them
        public async Task Invoke(HttpContext httpContext)
        {
            Console.WriteLine($"Request: {httpContext.Request.Method} {httpContext.Request.Path}");
            // Passes control to the next middleware in the pipeline
            await _next(httpContext);
            Console.WriteLine($"Response: {httpContext.Response.StatusCode}");
        }

        
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<BasicLoggingCustomMiddleware>();
        }
    }
}
