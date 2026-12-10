using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace HandsOn14.Tests.Integration;

public sealed class SecurityValidationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;

    public SecurityValidationTests(
        WebApplicationFactory<Program> factory)
    {
        this.factory = factory;
    }

    private HttpClient Client(
        bool before = false,
        string environment = "Development")
    {
        return factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);

            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Lab:Before"] = before.ToString()
                    });
            });
        }).CreateClient();
    }

    [Fact]
    public async Task ProductionIgnoresBeforeMode()
    {
        using var client = Client(
            before: true,
            environment: "Production");

        using var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.Equal(
            "AFTER",
            json.RootElement.GetProperty("mode").GetString());

        Assert.Equal(
            "DENY",
            Assert.Single(
                response.Headers.GetValues("X-Frame-Options")));
    }

    [Fact]
    public async Task ProductionDoesNotExposeOpenApi()
    {
        using var client = Client(
            environment: "Production");

        using var response =
            await client.GetAsync("/openapi/v1.json");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Theory]
    [InlineData("X-Content-Type-Options", "nosniff")]
    [InlineData("X-Frame-Options", "DENY")]
    [InlineData(
        "Content-Security-Policy",
        "default-src 'none'; frame-ancestors 'none'; " +
        "form-action 'none'; base-uri 'none'")]
    [InlineData("Cache-Control", "no-store")]
    public async Task AfterReturnsExpectedHeaderValues(
        string header,
        string expected)
    {
        using var client = Client();

        using var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            expected,
            Assert.Single(response.Headers.GetValues(header)));
    }

    [Fact]
    public async Task BeforeReportsCorrectMode()
    {
        using var client = Client(before: true);

        using var json = JsonDocument.Parse(
            await client.GetStringAsync("/api/health"));

        Assert.Equal(
            "BEFORE",
            json.RootElement.GetProperty("mode").GetString());
    }

    [Fact]
    public async Task AfterReportsCorrectMode()
    {
        using var client = Client();

        using var json = JsonDocument.Parse(
            await client.GetStringAsync("/api/health"));

        Assert.Equal(
            "AFTER",
            json.RootElement.GetProperty("mode").GetString());
    }

    [Fact]
    public async Task PreviewWithoutTextReturnsEmptyBody()
    {
        using var client = Client();

        var result = await client.GetStringAsync("/preview");

        Assert.Equal(
            "<html><body></body></html>",
            result);
    }

    [Fact]
    public async Task ProductsWithoutNameReturnsDemo()
    {
        using var client = Client();

        var result =
            await client.GetStringAsync("/api/products");

        Assert.Equal("[\"Demo\"]", result);
    }

    [Fact]
    public async Task ProductNameAtMaximumLengthIsAccepted()
    {
        using var client = Client();

        using var response = await client.GetAsync(
            "/api/products?name=" + new string('a', 100));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            "[]",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task SqlInjectionIsTreatedAsLiteral()
    {
        using var client = Client();

        var input = Uri.EscapeDataString("' OR '1'='1");

        using var response = await client.GetAsync(
            "/api/products?name=" + input);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal(
            "[]",
            await response.Content.ReadAsStringAsync());
    }
}