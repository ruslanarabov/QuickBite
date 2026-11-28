using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuickBite.Application.Configuration;
using QuickBite.Application.Interfaces;
using QuickBite.Application.Services;
using QuickBite.Infrastructure.Authentication;
using QuickBite.Persistence.Context;
using QuickBite.Persistence.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<QuickBiteDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var jwtSettingsSection = builder.Configuration.GetSection(JwtSettings.SectionName);
var configuredJwtSettings = jwtSettingsSection.Get<JwtSettings>() ?? new JwtSettings();
if (string.IsNullOrWhiteSpace(configuredJwtSettings.SecretKey) ||
    Encoding.UTF8.GetByteCount(configuredJwtSettings.SecretKey) < 32 ||
    string.IsNullOrWhiteSpace(configuredJwtSettings.Issuer) ||
    string.IsNullOrWhiteSpace(configuredJwtSettings.Audience) ||
    configuredJwtSettings.ExpirationMinutes <= 0)
{
    throw new InvalidOperationException(
        "JWT settings are missing or invalid. Configure a signing key of at least 32 UTF-8 bytes, issuer, audience, and a positive expiration.");
}

builder.Services.AddOptions<JwtSettings>()
    .Bind(jwtSettingsSection)
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.SecretKey) &&
                          Encoding.UTF8.GetByteCount(settings.SecretKey) >= 32,
        "JwtSettings:SecretKey must contain at least 32 UTF-8 bytes.")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Issuer),
        "JwtSettings:Issuer is required.")
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Audience),
        "JwtSettings:Audience is required.")
    .Validate(settings => settings.ExpirationMinutes > 0,
        "JwtSettings:ExpirationMinutes must be greater than zero.")
    .ValidateOnStart();

var signingSecret = configuredJwtSettings.SecretKey;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingSecret ?? string.Empty)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettingsSection["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSettingsSection["Audience"],
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddSingleton(new AuthTokenSettings
{
    ExpirationMinutes = builder.Configuration.GetValue<int>($"{JwtSettings.SectionName}:ExpirationMinutes")
});
builder.Services.AddSingleton(new AdminSeedSettings
{
    FullName = builder.Configuration["AdminSeed:FullName"],
    Email = builder.Configuration["AdminSeed:Email"],
    Password = builder.Configuration["AdminSeed:Password"]
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAdminSeeder, AdminSeeder>();
builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<IAdminSeeder>().SeedAsync();
}

app.Run();
