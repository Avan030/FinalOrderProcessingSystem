using Microsoft.Azure.Cosmos;
using OrderSystem.Shared.Models;
using OrderSystem.Api.Services;
using Serilog;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;



Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Host.UseSerilog();




var jwtKey = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(jwtKey)
        };
    });


builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddHttpClient();

var useCosmos = builder.Configuration.GetValue<bool>("UseCosmos");


    var account = builder.Configuration["Cosmos:Account"];
    var key = builder.Configuration["Cosmos:Key"];
    var client = new CosmosClient(account, key, new CosmosClientOptions
    {
        ApplicationName = "OrderSystem",
        MaxRetryAttemptsOnRateLimitedRequests = 9,
        MaxRetryWaitTimeOnRateLimitedRequests = TimeSpan.FromSeconds(30)
    });
    builder.Services.AddSingleton(client);
    builder.Services.AddScoped<IOrderRepository, CosmosOrderRepository>();

//else
//{
//    builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
//}

builder.Services.AddSingleton<IEventPublisher, EventPublisher>();

//builder.Services.AddHostedService<EventHubWorker>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<JwtService>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    
}


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
