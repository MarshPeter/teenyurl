using Routes;
using Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DbContext configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


// Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "TeenyURL";
    config.Title = "TeenyURL API";
    config.Version = "v1";
});

var app = builder.Build();

// Check for DB connection
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Database.CanConnect())
    {
        Console.WriteLine("CANNOT CONNECT TO THE DATABASE, CHECK CONNECTION STRING");
        app.Lifetime.StopApplication();
    }
}

// Attach development middleware
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.MapUrlRoutes();

// app.MapGet("/", () => "Hello World!");

app.Run();
