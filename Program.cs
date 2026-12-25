var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!, DotNetMirror");

var products = new[]
{
    new { Id = 1, Name = "Mechanical Keyboard", Price = 89.99m },
    new { Id = 2, Name = "USB-C Dock", Price = 49.50m },
    new { Id = 3, Name = "27-inch Monitor", Price = 299.00m }
};

app.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }));
app.MapGet("/api/products", () => Results.Ok(products));
app.Run();
