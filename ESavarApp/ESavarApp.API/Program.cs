using ESavarApp.API.Extensions;
using ESavarApp.API.Logging;
using ESavarApp.API.Middleware;
using ESavarApp.BusinessLogic.Contracts;
using ESavarApp.BusinessLogic.Implimentation;
using ESavarApp.BusinessLogic.Pagination;
using ESavarApp.BusinessLogic.Settings;
using ESavarApp.DataAccess;
using ESavarApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddProvider(new FileLoggerProvider());

// Add services to the container.

builder.Services.AddControllers()
    .AddNewtonsoftJson();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddScoped(typeof(IPagination<>), typeof(Pagination<>));

builder.Services.AddScoped<IOrderService,OrderService>();


builder.Services.Configure<ESavarAppSettings>(builder.Configuration.GetSection("ESavarAppSettings"));

builder.Services
    .AddApplicationDbContexts(builder.Configuration)
    .AddApplicationRepositories()
    .AddApplicationCaching()
    .AddApplicationCors()
    .AddJwtAuthentication(builder.Configuration);

builder.Services.AddAutoMapper();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDBContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("corsPolicy");


app.UseMiddleware<ExceptionMiddleware>();
app.UseRequestLogging();
app.UseMiddleware<HttpRequestLoggingMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Application Started");

app.MapControllers();

app.Lifetime.ApplicationStopped.Register(() =>
{
    logger.LogInformation("Application Stopped");
});

app.Run();
