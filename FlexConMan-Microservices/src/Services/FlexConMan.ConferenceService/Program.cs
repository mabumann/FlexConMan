using FlexConMan.ConferenceService.Data;
using FlexConMan.ConferenceService.Services;
using FlexConMan.Shared.Infrastructure.Auth;
using FlexConMan.Shared.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// Database
builder.Services.AddDbContext<ConferenceDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// RabbitMQ
builder.Services.AddRabbitMqMessaging(builder.Configuration);

// HTTP Clients for inter-service communication
builder.Services.AddHttpClient<IVenueServiceClient, VenueServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:VenueService"]
        ?? "http://localhost:5002");
});

// Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ConferenceDbContext>();
    await context.Database.EnsureCreatedAsync();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
