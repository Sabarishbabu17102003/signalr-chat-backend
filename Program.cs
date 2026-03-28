using Signal.Hubs;
using Signal.Interface;
using Signal.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy.WithOrigins("https://signalr-chat-frontend.vercel.app")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

// Dependency Injection
builder.Services.AddSingleton<IChatService, ChatService>();

var app = builder.Build();

// Middleware
app.UseCors("AllowReact");

app.UseRouting();

app.MapControllers();
app.MapHub<ChatHub>("/chatHub");

app.Run();