using Microsoft.EntityFrameworkCore;
using CarMarketplace.Api.Data;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using CarMarketplace.Api.Interfaces;
using CarMarketplace.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// -------------------------
// 1. Database Configuration
// -------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 34)),
        mySqlOptions => mySqlOptions.MigrationsAssembly(typeof(Program).Assembly.FullName)
    )
);

// -------------------------
// 2. Add Controllers
// -------------------------
builder.Services.AddControllers();

// -------------------------
// 3. Swagger
// -------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// -------------------------
// 4. JWT Authentication
// -------------------------
var jwtKey = builder.Configuration["Jwt:Key"];
var issuer = builder.Configuration["Jwt:Issuer"];
var audience = builder.Configuration["Jwt:Audience"];

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };
    });

// -------------------------
// 5. Register Services
// -------------------------
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// -------------------------
// 6. Swagger UI
// -------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// -------------------------
// 7. Authentication / Authorization
// -------------------------
app.UseAuthentication();
app.UseAuthorization();

// -------------------------
// 8. Map Controllers
// -------------------------
app.MapControllers();

// -------------------------
// 9. Old example endpoint (keep it, no problem)
// -------------------------
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild",
    "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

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
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();

// -------------------------
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
