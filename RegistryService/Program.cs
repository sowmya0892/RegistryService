using Amazon.S3;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.Certificate;
using Microsoft.AspNetCore.Server.Kestrel.Https;
using Microsoft.EntityFrameworkCore;
using RegistryService.Data.DataSeeder;
using RegistryService.Data.DBContext;
using RegistryService.Features.GetDevice;
using RegistryService.Features.RegisterDevice;
using RegistryService.Mappers;
using RegistryService.Middleware;
using RegistryService.MigrationRunner.Extensions;
using RegistryService.MigrationRunner.Models;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;

var builder = WebApplication.CreateBuilder(args);

// ----- Logging -----
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// ----- Kestrel: split mTLS (devices) vs Admin (Angular) -----
builder.WebHost.ConfigureKestrel(o =>
{
    // Devices (mTLS required)
    o.ListenAnyIP(5001, lo =>
    {       
            lo.UseHttps(https =>
            {
                https.ClientCertificateMode = ClientCertificateMode.RequireCertificate;
                https.CheckCertificateRevocation = false; //devonly
            });        
    });

    // Admin (no client cert) — for Angular & Swagger calls
    o.ListenAnyIP(5003, lo =>
    {        
            lo.UseHttps(https =>
            {
                https.ClientCertificateMode = ClientCertificateMode.RequireCertificate;
                https.CheckCertificateRevocation = false; //devonly
            });        
    });
});

// ----- Services -----
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var dbConfig = builder.Configuration.GetSection("DatabaseConfig")
                                    .Get<DatabaseConfiguration>();

builder.Services.AddDbContext<RegistryDbContext>(options =>
{
    var appSettings = new AppSettings { DatabaseConfig = dbConfig };
    options.ConfigureFromAppSettings(appSettings);
});

// S3 via AWS extensions (single registration; remove any manual IAmazonS3 AddSingleton)
builder.Services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
builder.Services.AddAWSService<IAmazonS3>();

// AutoMapper (profile scanning)
builder.Services.AddAutoMapper(cfg => { cfg.AddProfile<AutoMapperProfile>(); });

builder.Services.AddControllers();

// CORS for Angular dev (http://localhost:4200)
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("ng", p => p
        .WithOrigins("http://localhost:4200", "https://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .WithExposedHeaders("X-Correlation-Id", "X-Request-ID"));
});

// Certificate Authentication (mTLS)
builder.Services.AddAuthentication(CertificateAuthenticationDefaults.AuthenticationScheme)
    .AddCertificate(options =>
    {
        options.AllowedCertificateTypes = CertificateTypes.Chained;
        options.ValidateValidityPeriod = true;
        options.RevocationMode = X509RevocationMode.NoCheck; // DEV only

        options.Events = new CertificateAuthenticationEvents
        {
            OnCertificateValidated = ctx =>
            {
                var cert = ctx.ClientCertificate;

                // must have ClientAuth EKU
                var hasClientAuthEku = cert.Extensions
                    .OfType<X509EnhancedKeyUsageExtension>()
                    .SelectMany(e => e.EnhancedKeyUsages.Cast<System.Security.Cryptography.Oid>())
                    .Any(oid => oid.Value == "1.3.6.1.5.5.7.3.2");
                if (!hasClientAuthEku)
                {
                    ctx.Fail("Client certificate missing ClientAuth EKU");
                    return Task.CompletedTask;
                }

                // role mapping: OU=Admin => Admin, else Device
                var subject = cert.Subject ?? "";
                var role = subject.Contains("OU=Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Device";

                ctx.Principal = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, subject),
                    new Claim(ClaimTypes.Thumbprint, cert.Thumbprint ?? ""),
                    new Claim(ClaimTypes.Role, role),
                }, ctx.Scheme.Name));

                ctx.Success();
                return Task.CompletedTask;
            }
        };
    });


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DeviceOnly", p => p.RequireRole("Device"));
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
});

// Scan the assembly (or use AddValidatorsFromAssemblies if you have multiple)
builder.Services.AddValidatorsFromAssemblyContaining<GetDeviceValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterDeviceValidator>();

// app services & behaviors
RegisterServices(builder.Services);

var app = builder.Build();

// ----- Swagger (admin port friendly) -----
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ----- Middlewares (order matters) -----
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment() && OperatingSystem.IsWindows())
{
    app.UseHttpsRedirection(); // only when local Windows dev with dev certs
}


// AuthN/Z must be before MapControllers
app.UseAuthentication();
app.UseAuthorization();

// CORS for Angular must be before endpoints
app.UseCors("ng");

// ----- Optional: fail-fast if AutoMapper config is broken -----
using (var scope = app.Services.CreateScope())
{
    var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
    mapper.ConfigurationProvider.AssertConfigurationIsValid();
}

// ----- DB seed -----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RegistryDbContext>();
    db.Database.Migrate();

    var seedData = scope.ServiceProvider.GetRequiredService<DataSeed>();
    await seedData.DeviceStatusAsync();
}

// ----- Health -----
app.MapGet("/health/live", () => Results.Ok(new { ok = true })).AllowAnonymous();
app.MapGet("/health/ready", () => Results.Ok(new { ok = true })).AllowAnonymous();

// Controllers (admin endpoints should be reachable on 5003; device endpoints on 5001)
app.MapControllers();

app.Run();

void RegisterServices(IServiceCollection services)
{
    services.AddScoped<IDataSeedValidation, DataSeedValidation>();
    services.AddScoped<DataSeed>();   
}
