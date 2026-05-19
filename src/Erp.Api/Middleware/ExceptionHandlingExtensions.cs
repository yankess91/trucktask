using Erp.Application.Exceptions;
using Erp.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace Erp.Api.Middleware;

public static class ExceptionHandlingExtensions
{
    public static WebApplication UseGlobalExceptionHandling(this WebApplication app)
    {
        app.UseExceptionHandler(handler =>
            handler.Run(async context =>
            {
                var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                var (code, title) = exception switch
                {
                    NotFoundException => (404, "Not Found"),
                    ConflictException => (409, "Conflict"),
                    ValidationException or DomainException => (400, "Validation Error"),
                    _ => (500, "Server Error")
                };

                context.Response.StatusCode = code;
                await context.Response.WriteAsJsonAsync(new { title, status = code, detail = exception?.Message });
            }));

        return app;
    }
}