using System.Text.Encodings.Web;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false);
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
var app = builder.Build();
var before = app.Environment.IsDevelopment()
    && app.Configuration.GetValue<bool>("Lab:Before");
app.UseExceptionHandler();
app.Use(async (context, next) =>
{
    if (!before)
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        context.Response.Headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'; form-action 'none'; base-uri 'none'";
        context.Response.Headers["Cache-Control"] = "no-store";
    }
    await next();
});
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.MapGet("/api/health", () => Results.Ok(new { status = "OK", application = "Application Security Lab", mode = before ? "BEFORE" : "AFTER" }));
app.MapGet("/", () => Results.Content("<html><body><h1>Application Security Lab</h1><a href='/api/health'>Health</a><a href='/api/products?name=Demo'>Products</a><a href='/preview?text=Demo'>Preview</a></body></html>", "text/html"));
app.MapGet("/preview", (string? text) => Results.Content("<html><body>" + HtmlEncoder.Default.Encode(text ?? "") + "</body></html>", "text/html"));
app.MapGet("/api/products", (string? name) =>
{
    if (name is { Length: > 100 }) return Results.BadRequest();
    using var db = new SqliteConnection("Data Source=:memory:");
    db.Open();
    using var seed = db.CreateCommand();
    seed.CommandText = "CREATE TABLE Products (Name TEXT); INSERT INTO Products VALUES ('Demo'), ('Sample');";
    seed.ExecuteNonQuery();
    using var query = db.CreateCommand();
    query.CommandText = "SELECT Name FROM Products WHERE Name = $name";
    query.Parameters.AddWithValue("$name", name ?? "Demo");
    using var reader = query.ExecuteReader();
    var names = new List<string>();
    while (reader.Read()) names.Add(reader.GetString(0));
    return Results.Ok(names);
});
app.MapGet("/api/private", (HttpContext context) => Results.StatusCode(401));
await app.RunAsync();
