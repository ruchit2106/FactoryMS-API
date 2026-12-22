using FactoryMS.API;
using FactoryMS.Application.Mappings;
using FactoryMS.Application.Validators.Auth;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Hosting;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Run as a Windows Service when started by the Service Control Manager (no effect under dotnet run).
builder.Host.UseWindowsService();

// File logging, only where a "Serilog" config section exists (the in-house server). Without it (Azure, dev) nothing changes.
Serilog.Core.Logger? fileLogger = null;
if (builder.Configuration.GetSection("Serilog").Exists())
{
    fileLogger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .CreateLogger();
    builder.Logging.AddSerilog(fileLogger, dispose: true);
    builder.Services.AddSingleton(new DiagnosticContext(fileLogger));
}

// Validators
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services
    .AddDatabase(builder.Configuration)
    .AddApplicationServices();

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(CompanyProfile).Assembly));

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policyBuilder =>
        policyBuilder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!))
        };
    });

// Authorization
var ownerEmail = builder.Configuration["Owner:Email"]!;

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("OwnerOnly", policy =>
        policy.RequireClaim("email", ownerEmail));
});

var app = builder.Build();

// Serve the built React frontend from wwwroot. Must run before routing, or the SPA fallback swallows asset requests.
app.UseStaticFiles();

// One log line per request: 5xx as errors, 4xx as warnings. Bodies, headers and query strings are not logged.
if (fileLogger is not null)
{
    app.UseSerilogRequestLogging(options =>
    {
        options.Logger = fileLogger;
        options.MessageTemplate = "{ClientIp} {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0} ms";
        options.EnrichDiagnosticContext = (diagnostics, context) =>
        {
            var ip = context.Connection.RemoteIpAddress;
            diagnostics.Set("ClientIp", (ip is { IsIPv4MappedToIPv6: true } ? ip.MapToIPv4() : ip)?.ToString() ?? "-");
        };
        options.GetLevel = (context, _, exception) =>
            exception is not null || context.Response.StatusCode >= 500 ? LogEventLevel.Error
            : context.Response.StatusCode >= 400 ? LogEventLevel.Warning
            : LogEventLevel.Information;
    });
}

app.UseRouting();

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Unknown non-API paths fall back to the React SPA (client-side routes like /furnaces).
app.MapFallbackToFile("index.html");

app.Run();
