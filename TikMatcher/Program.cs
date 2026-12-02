
using CollectionFactory;
using Serilog;
using SignaRStream;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSignalR(option =>
{
     option.EnableDetailedErrors = true;
}).AddMessagePackProtocol();

builder.Services.AddMyServices();

var config = builder.Configuration;

Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(config).CreateLogger();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapHub<StreamHub>("/streamhub");

app.Run();
