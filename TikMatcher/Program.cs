
using System.Text;
using ApplicationDbContextUser;
using CollectionFactory;
using ContractsRepository;
using Datalayer;
using DataLayer.Seeders;
using DatalayerRepository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SignaRStream;
using TikMatcherServices;
using TikMatchWebViewService;
using TikTokDbModels;
using WevViewServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();


var configuration = builder.Configuration;


builder.Services.AddSignalR(option =>
{
     option.EnableDetailedErrors = true;

}).AddMessagePackProtocol();

builder.Services.AddMyServices();

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IDataBaseExecution, DataBaseExecution>();
builder.Services.AddScoped<IWebViewService, WebViewService>();

var jwt = configuration.GetSection("Jwt") ?? throw new Exception("Authentication config section not found");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(option =>
{
    option.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
        ValidIssuer = jwt["Issuer"],
        ValidAudience = jwt["Audience"],
        ClockSkew = TimeSpan.FromSeconds(30)

    };


    option.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.TryGetValue("accessToken", out var a))
                context.Token = a;

            return Task.CompletedTask;
        },
         OnChallenge = context =>
         {
              context.HandleResponse();
              context.Response.Redirect("/login");
              return Task.CompletedTask; 
         }


    };




});

builder.Services.AddIdentityCore<ApplicationUser>()
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();


builder.Services.AddDbContext<ApplicationDbContext>(option =>
{
     option.UseSqlite(configuration.GetSection("ConnectionStrings")["ConnectionString"]);
});



var config = builder.Configuration;

Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(config).CreateLogger();

var app = builder.Build();
app.UseHsts();

if (!app.Environment.IsDevelopment())
{
    // app.UseHsts();
}


using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<StartupDataSeeder>();

    await seeder.SeedRolesAsync();

}


app.UseStaticFiles();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHub<StreamHub>("/streamhub");

app.Run();
