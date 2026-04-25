using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using TaskFlow.Api.Middleware;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Tests.Integration.Api;

/// <summary>Tests the GlobalExceptionHandler middleware in isolation.</summary>
public sealed class GlobalExceptionHandlerTests
{
    // CA2000: factory disposal is tracked by the caller via `using var factory = BuildFactory(...)`.
#pragma warning disable CA2000
    private static WebApplicationFactory<Program> BuildFactory(string throwPath, Exception ex) =>
        new WebApplicationFactory<Program>()
#pragma warning restore CA2000
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(_ => { });
                builder.Configure(app =>
                {
                    app.UseMiddleware<GlobalExceptionHandler>();
                    app.Run(ctx =>
                    {
                        if (ctx.Request.Path.Value == throwPath)
                            throw ex;

                        ctx.Response.StatusCode = 200;
                        return Task.CompletedTask;
                    });
                });
            });

    [Fact]
    public async Task UnhandledException_Returns500WithProblemDetails()
    {
        using var factory = BuildFactory("/test/throw", new InvalidOperationException("something broke"));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/test/throw");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        var body = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        body!.Title.Should().Be("Internal server error");
        body.Detail.Should().Be("An unexpected error occurred");
    }

    [Fact]
    public async Task NormalRequest_PassesThrough_WithoutInterference()
    {
        using var factory = BuildFactory("/test/throw", new InvalidOperationException("not this path"));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/healthy");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DomainException_WithCause_Returns400WithDomainDetail()
    {
        using var factory = BuildFactory("/test/domain", new DomainException(new InvalidTitleError()));
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/test/domain");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        body!.Title.Should().Be("Domain error");
        body.Detail.Should().Contain("title");
    }
}
