using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using TS.Result;

namespace AkilliDepoYonetimi.WebApi;

public sealed class ExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        httpContext.Response.ContentType = "application/json";

        Result<string> result;

       
        if (exception is ValidationException validationException)
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            result = Result<string>.Failure(
                400,
                validationException.Errors
                    .Select(x => x.ErrorMessage)
                    .ToList()
            );

            await httpContext.Response.WriteAsJsonAsync(result, cancellationToken);
            return true;
        }

      
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        result = Result<string>.Failure(exception.Message);

        await httpContext.Response.WriteAsJsonAsync(result, cancellationToken);
        return true;
    }
}