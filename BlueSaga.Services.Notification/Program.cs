using BlueSaga.Services.Notification.Data;
using BlueSaga.Services.NotificationAPI.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// Logging (IMPORTANT for RabbitMQ consumer logs)
// --------------------------------------------------
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// --------------------------------------------------
// CORS
// --------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "https://bluesaga.vercel.app/")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// --------------------------------------------------
// Services
// --------------------------------------------------

// RabbitMQ setup (exchange + queue binding)
builder.Services.AddSingleton<RabbitMQSetupService>();

// ✅ RabbitMQ Background Consumer (THIS WAS MISSING)
builder.Services.AddHostedService<RabbitMQEventConsumer>();

builder.Services.AddControllers();

// --------------------------------------------------
// Database
// --------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// --------------------------------------------------
// Swagger
// --------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --------------------------------------------------
// Build app
// --------------------------------------------------
var app = builder.Build();

// --------------------------------------------------
// RabbitMQ setup at startup
// --------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var rabbitSetup = scope.ServiceProvider.GetRequiredService<RabbitMQSetupService>();
    rabbitSetup.SetupRabbitMQ();
}

// --------------------------------------------------
// Middleware pipeline
// --------------------------------------------------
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

app.Run();
