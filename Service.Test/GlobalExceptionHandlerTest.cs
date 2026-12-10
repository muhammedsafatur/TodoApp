using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Core.Exceptions;
using Microsoft.AspNetCore.Http;
using WebApi.Middlewares;

namespace Service.Test;

public class GlobalExceptionHandlerTest
{
    [TestCase("missing", 404, "Task bulunamadı.")]
    [TestCase("business", 400, "Görev zaten var.")]
    [TestCase("validation", 400, "Validation failed.")]
    [TestCase("unexpected", 500, "Beklenmeyen bir sunucu hatası oluştu.")]
    public async Task WritesOneJsonErrorWithMatchingStatus(string errorType, int status, string message)
    {
        var context = new DefaultHttpContext();
        using var body = new MemoryStream();
        context.Response.Body = body;
        const string privateDetail = "internal diagnostic";
        Exception exception = errorType switch
        {
            "missing" => new NotFoundException(message),
            "business" => new BusinessException(message),
            "validation" => new ValidationException("Başlık gerekli."),
            _ => new InvalidOperationException(privateDetail)
        };

        var handled = await new GlobalExceptionHandler().TryHandleAsync(context, exception, CancellationToken.None);

        Assert.That(handled, Is.True);
        Assert.That(context.Response.StatusCode, Is.EqualTo(status));
        Assert.That(context.Response.ContentType, Does.StartWith("application/json"));
        body.Position = 0;
        // Parsing the entire response also rejects a second, concatenated JSON object.
        using var doc = await JsonDocument.ParseAsync(body);
        var response = doc.RootElement;
        Assert.That(response.GetProperty("status").GetInt32(), Is.EqualTo(status));
        Assert.That(response.GetProperty("success").GetBoolean(), Is.False);
        Assert.That(response.GetProperty("message").GetString(), Is.EqualTo(message));
        Assert.That(response.GetRawText(), Does.Not.Contain(privateDetail));
        if (errorType == "validation")
            Assert.That(response.GetProperty("data")[0].GetString(), Is.EqualTo("Başlık gerekli."));
    }
}
