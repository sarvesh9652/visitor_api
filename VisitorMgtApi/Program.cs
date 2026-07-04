using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using VisitorMgtApi.Security;
using VisitorMgtApi.Data;
using VisitorMgtApi.Repositories;

using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.IO;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




builder.Services.AddControllers();

builder.Services.AddDbContext<VisitorMgtApi.Data.VisitorMgtDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));

builder.Services.AddScoped<PostgresAuthRepository>();
builder.Services.AddScoped<PostgresResidentRepository>();
builder.Services.AddScoped<PostgresVisitorRepository>();

// JWT
var jwtSection = builder.Configuration.GetSection("Jwt");

var jwt = new JwtSettings
{
    Issuer = jwtSection["Issuer"] ?? "VisitorMgtApi",
    Audience = jwtSection["Audience"] ?? "VisitorMgtApi",
    SigningKey = jwtSection["SigningKey"] ?? "change-me-signing-key-change-me",
    ExpiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var m) ? m : 120
};
builder.Services.AddSingleton(jwt);
builder.Services.AddSingleton<JwtTokenService>();

// Ensure the signing key meets the minimum size for HS256 (>= 256 bits).
// If the configured key is shorter, derive a 32-byte key via SHA-256 so it is valid.
var signingKeyBytes = Encoding.UTF8.GetBytes(jwt.SigningKey ?? string.Empty);
if (signingKeyBytes.Length < 32)
{
    signingKeyBytes = SHA256.HashData(signingKeyBytes);
}
var signingSecurityKey = new SymmetricSecurityKey(signingKeyBytes);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = signingSecurityKey
    };
});

// Configure CORS to allow requests from frontend origins (update as needed)
var allowedOrigins = new[] { "http://localhost:4404", "https://localhost:4404", "capacitor://localhost" };
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalHosts", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddAuthorization();

var app = builder.Build();


// Enable swagger in all environments for convenience (adjust as needed)
app.UseSwagger();
app.UseSwaggerUI();

// Ensure wwwroot/visitor-images exists and enable static file serving so saved images are accessible
var webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
Directory.CreateDirectory(Path.Combine(webRoot, "visitor-images"));
app.UseStaticFiles();

app.UseHttpsRedirection();

// Enable CORS middleware so responses include Access-Control-Allow-Origin etc.
app.UseCors("AllowLocalHosts");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

