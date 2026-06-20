using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using PlacementAI.API.Data;
using PlacementAI.API.Services;

var builder = WebApplication.CreateBuilder(args);

// DB Context Configuration (PostgreSQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsqlOptions => npgsqlOptions.EnableRetryOnFailure()
    ).ConfigureWarnings(w =>
        // Suppress the warning that blocks startup when model has pending changes.
        // Run 'dotnet ef migrations add <Name>' to generate a proper migration.
        w.Ignore(RelationalEventId.PendingModelChangesWarning)
    ));

// Authentication & JWT Config
var jwtKey = builder.Configuration["Jwt:Key"] ?? "superSecretPlacementAI360KeySecretKey!";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "placementai.com",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "placementai-client",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireStudent", policy => policy.RequireRole("Student"));
    options.AddPolicy("RequireRecruiter", policy => policy.RequireRole("Recruiter"));
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
});

// Dependency Injection registrations
builder.Services.AddScoped<IAIEngineService, AIEngineService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAIPlacementPredictionService, AIPlacementPredictionService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add CORS Policy for React Client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactClient", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:5175", "http://localhost:5176", "http://localhost:5177", "http://localhost:5178", "http://localhost:5179")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Automatically apply pending migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        // Log but don't crash - app still works with existing schema
        Console.WriteLine($"[Startup] Migration warning (non-fatal): {ex.Message}");
        try { db.Database.EnsureCreated(); } catch { /* ignore */ }
    }
    try
    {
        DbInitializer.Initialize(db);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Startup] Seeding error: {ex.Message}");
    }
}

// Configure the HTTP request pipeline.
app.UseCors("AllowReactClient");

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
