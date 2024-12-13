using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/profile", (ClaimsPrincipal claimsPrincipal) =>
{
    return new {
        IsAuthenticated = claimsPrincipal.Identity?.IsAuthenticated ?? false,
        claimsPrincipal.Identity?.Name
    };
});
app.MapGet("/login", async (HttpContext httpContext) => {
    await httpContext.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(new[] {
        new Claim(ClaimsIdentity.DefaultNameClaimType, "Test User")
    }, CookieAuthenticationDefaults.AuthenticationScheme)));
    return Results.Ok();
});
app.MapGet("/logout", async (HttpContext httpContext) => {
    await httpContext.SignOutAsync();
    return Results.Ok();
});

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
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

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
