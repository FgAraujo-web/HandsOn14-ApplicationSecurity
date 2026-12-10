using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace HandsOn14.Tests.Integration;
public sealed class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> factory;
    public HealthEndpointTests(WebApplicationFactory<Program> factory) => this.factory = factory;
    private HttpClient Client(bool before = false) => factory.WithWebHostBuilder(b =>
    {
        b.UseEnvironment("Development");
        b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?> { ["Lab:Before"] = before.ToString() }));
    }).CreateClient();
    [Fact] public async Task HealthReturnsOk() { using var c = Client(); Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/health")).StatusCode); }
    [Theory]
    [InlineData("X-Content-Type-Options")]
    [InlineData("X-Frame-Options")]
    [InlineData("Content-Security-Policy")]
    [InlineData("Cache-Control")]
    public async Task AfterIncludesHeader(string header) { using var c = Client(); using var response = await c.GetAsync("/"); Assert.True(response.Headers.Contains(header)); }
    [Fact] public async Task BeforeOmitsFrameHeader() { using var c = Client(true); Assert.False((await c.GetAsync("/")).Headers.Contains("X-Frame-Options")); }
    [Fact] public async Task PreviewEncodesMarkup() { using var c = Client(); Assert.Contains("&lt;b&gt;", await c.GetStringAsync("/preview?text=%3Cb%3E")); }
    [Fact] public async Task ProductsReturnsDemo() { using var c = Client(); Assert.Equal("[\"Demo\"]", await c.GetStringAsync("/api/products?name=Demo")); }
    [Fact] public async Task UnknownProductReturnsEmpty() { using var c = Client(); Assert.Equal("[]", await c.GetStringAsync("/api/products?name=Unknown")); }
    [Fact] public async Task LongNameRejected() { using var c = Client(); Assert.Equal(HttpStatusCode.BadRequest, (await c.GetAsync("/api/products?name=" + new string('a',101))).StatusCode); }
    [Fact] public async Task PrivateEndpointRejectsAnonymous() { using var c = Client(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync("/api/private")).StatusCode); }
}
