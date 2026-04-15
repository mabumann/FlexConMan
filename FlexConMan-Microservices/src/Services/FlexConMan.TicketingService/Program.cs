using FlexConMan.Shared.Infrastructure.Auth;
using FlexConMan.Shared.Infrastructure.Messaging;
using FlexConMan.TicketingService.Data;
using FlexConMan.TicketingService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// Database
builder.Services.AddDbContext<TicketingDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT Authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// RabbitMQ
builder.Services.AddRabbitMqMessaging(builder.Configuration);

// HTTP Clients for inter-service communication
builder.Services.AddHttpClient<IConferenceServiceClient, ConferenceServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:ConferenceService"]
        ?? "http://localhost:5003");
});

// Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TicketingDbContext>();
    await context.Database.EnsureCreatedAsync();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
