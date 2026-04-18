using System.Text;
using EventManager.Api;
using EventManager.Api.Endpoints;
using EventManager.Api.Middleware;
using EventManager.Data;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ──── Database ────
builder.Services.AddDbContext<EventManagerDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ──── Authentication (JWT) ────
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key must be configured in appsettings.json");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// ──── FluentValidation ────
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// ──── Swagger / OpenAPI ────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EventManager API",
        Version = "v1",
        Description = "Event management platform API"
    });

    // JWT auth in Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ──── Middleware ────
app.UseGlobalErrorHandling();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Auto-migrate and seed demo data in development
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<EventManagerDbContext>();
        await db.Database.MigrateAsync();
    }
    await app.SeedDemoDataAsync();
}

// ──── Route Groups ────
app.MapGroup("/api/auth")
    .MapAuthEndpoints()
    .WithTags("Auth");

app.MapGroup("/api/events")
    .MapEventEndpoints()
    .WithTags("Events")
    .RequireAuthorization();

app.MapGroup("/api/events")
    .MapRegistrationEndpoints()
    .WithTags("Registrations")
    .RequireAuthorization();

app.MapGroup("/api/events")
    .MapSessionEndpoints()
    .WithTags("Sessions")
    .RequireAuthorization();

app.MapGroup("/api/venues")
    .MapVenueEndpoints()
    .WithTags("Venues")
    .RequireAuthorization();

app.MapGroup("/api/speakers")
    .MapSpeakerEndpoints()
    .WithTags("Speakers")
    .RequireAuthorization();

app.MapGroup("/api/categories")
    .MapCategoryEndpoints()
    .WithTags("Categories")
    .RequireAuthorization();

app.Run();

// Make Program accessible for integration tests (WebApplicationFactory)
public partial class Program { }
