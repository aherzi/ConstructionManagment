using ConstructionAppServer;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders().AddConsole();
builder.Configuration.AddJsonFile("notifications.local.json", optional: true).AddEnvironmentVariables();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, NotificationUserIdProvider>();
var app = builder.Build();
app.UseHttpsRedirection();
app.MapHub<NotificationHub>("/notificationHub");
app.Run();

