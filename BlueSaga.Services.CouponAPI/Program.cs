using System.Text;
using BlueSaga.Services.CouponAPI;
using BlueSaga.Services.CouponAPI.Data;
using BlueSaga.Services.CouponAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// --------------------
// Add services
// --------------------

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

// JWT Configuration
var jwtSection = builder.Configuration.GetSection("ApiSettings:JwtOptions");
var jwtOptions = jwtSection.Get<JwtOptions>();

if (jwtOptions == null || 
    string.IsNullOrEmpty(jwtOptions.Secret) ||
    string.IsNullOrEmpty(jwtOptions.Issuer) ||
    string.IsNullOrEmpty(jwtOptions.Audience))
{
    throw new Exception("JWT configuration is missing or incomplete in appsettings.json");
}

if (jwtOptions.Secret.Length < 32)
{
    throw new Exception("JWT Secret must be at least 32 characters long");
}

builder.Services.Configure<JwtOptions>(jwtSection);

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
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(jwtOptions.Secret)
            ),
            ClockSkew = TimeSpan.Zero
        };

        // ADD THIS EVENT HANDLER TO SEE ERRORS
         options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();
                
                // Read token from cookie (use your actual cookie name)
                var token = context.Request.Cookies["access_token"]; // ⚠️ Change "AccessToken" to match SD.AccessToken
                
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                    logger.LogInformation($"✅ Token found in cookie, length: {token.Length}");
                }
                else
                {
                    // Fallback to Authorization header
                    var authHeader = context.Request.Headers["Authorization"].ToString();
                    if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    {
                        token = authHeader.Substring(7);
                        context.Token = token;
                        logger.LogInformation($"✅ Token found in Authorization header");
                    }
                    else
                    {
                        logger.LogWarning("⚠️ No token found in cookie or Authorization header");
                    }
                }
                
                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();
                
                logger.LogError($"❌ Authentication failed: {context.Exception.Message}");
                
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();
                
                logger.LogInformation("✅ Token validated successfully!");
                
                return Task.CompletedTask;
            }
        };
    });


builder.Services.AddAuthorization();

// AutoMapper - Choose ONE approach
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// --------------------
// Build app
// --------------------

var app = builder.Build();

// --------------------
// Middleware pipeline
// --------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

ApplyPendingMigrations();

app.Run();

// --------------------
// Helper Methods
// --------------------

void ApplyPendingMigrations()
{
    try
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        if (context.Database.GetPendingMigrations().Any())
        {
            Console.WriteLine("Applying pending migrations...");
            context.Database.Migrate();
            Console.WriteLine("Migrations applied successfully.");
        }
        else
        {
            Console.WriteLine("No pending migrations.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error applying migrations: {ex.Message}");
        throw;
    }
}