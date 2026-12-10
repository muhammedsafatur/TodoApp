using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Core.Entities;
using Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace WebApi.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, message) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ValidationException => (StatusCodes.Status400BadRequest, "Validation failed."),
            BusinessException => (StatusCodes.Status400BadRequest, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen bir sunucu hatası oluştu.")
        };
        var error = new ReturnModel<List<string>?>
        {
            Status = status,
            Success = false,
            Message = message,
            Data = exception is ValidationException ? new List<string> { exception.Message } : null
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(error, JsonOptions, cancellationToken);
        return true;
    }
}
