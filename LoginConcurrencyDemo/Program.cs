var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};


app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// Endpoint de login simulado
app.MapPost("/login", (LoginRequest req) =>
{
    // Usuarios válidos de ejemplo
    var validUsers = new[]
    {
        new { Username = "user1", Password = "pass1" },
        new { Username = "user2", Password = "pass2" },
        new { Username = "user3", Password = "pass3" }
    };
    var isValid = validUsers.Any(u => u.Username == req.Username && u.Password == req.Password);
    if (isValid)
        return Results.Ok(new { message = "Login exitoso" });
    return Results.Unauthorized();
});




app.Run();


record LoginRequest(string Username, string Password);
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
