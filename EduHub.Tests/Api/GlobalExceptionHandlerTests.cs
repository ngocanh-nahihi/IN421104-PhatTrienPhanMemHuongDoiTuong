using System.Text.Json;
using EduHub.API.Middleware;
using EduHub.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Api;

public class GlobalExceptionHandlerTests
{
    private static (GlobalExceptionHandler handler, DefaultHttpContext context) Setup(string environment)
    {
        var env = new Mock<IHostEnvironment>();
        env.SetupGet(e => e.EnvironmentName).Returns(environment);
        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance, env.Object);
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return (handler, context);
    }

    private static async Task<JsonDocument> ReadBodyAsync(DefaultHttpContext context)
    {
        context.Response.Body.Position = 0;
        var json = await new StreamReader(context.Response.Body).ReadToEndAsync();
        return JsonDocument.Parse(json);
    }

    [Fact]
    public async Task NotFoundException_Returns404ProblemDetailsWithTraceId()
    {
        var (handler, context) = Setup("Development");

        var handled = await handler.TryHandleAsync(
            context, new NotFoundException("Sự kiện không tồn tại."), default);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);
        using var body = await ReadBodyAsync(context);
        Assert.Equal(404, body.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("Sự kiện không tồn tại.", body.RootElement.GetProperty("detail").GetString());
        Assert.True(body.RootElement.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task UnexpectedException_InProduction_HidesInternalDetail()
    {
        var (handler, context) = Setup("Production");

        var handled = await handler.TryHandleAsync(
            context, new InvalidOperationException("connection string = secret"), default);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        using var body = await ReadBodyAsync(context);
        Assert.DoesNotContain("secret", body.RootElement.GetProperty("detail").GetString());
    }
}
