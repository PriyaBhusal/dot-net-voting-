using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using VotingSystem.Data;
using VotingSystem.Services;
using DotNetEnv; // Add this for environment variables

var builder = WebApplication.CreateBuilder(args);

// Load environment variables from .env file
Env.Load();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger with JWT support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Voting System API", Version = "v1" });
    
    // Add JWT Bearer token support in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Configure Entity Framework with MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configure JWT authentication - Use environment variable
var jwtSecret = Environment.GetEnvironmentVariable("VOTINGSYSTEM_JWT_SECRET") 
    ?? throw new InvalidOperationException("JWT Secret is not configured. Set VOTINGSYSTEM_JWT_SECRET environment variable.");

// Validate length
if (jwtSecret.Length < 32)
{
    throw new ArgumentException($"JWT Secret must be at least 32 characters long. Current length: {jwtSecret.Length}");
}

var key = Encoding.ASCII.GetBytes(jwtSecret);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key), // ← This must use the 'key' from above
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

// Register services
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SetupService>(); // Add SetupService

var app = builder.Build();

// Add right after var app = builder.Build();
Console.WriteLine("=== JWT SECRET VERIFICATION ===");
//var jwtSecrett = Environment.GetEnvironmentVariable("VOTINGSYSTEM_JWT_SECRET");
Console.WriteLine($"JWT Secret being used: {jwtSecret}");
Console.WriteLine($"Secret length: {jwtSecret?.Length ?? 0}");
Console.WriteLine("===============================");

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    var configuration = services.GetRequiredService<IConfiguration>(); // Get configuration
    DbInitializer.Initialize(context, configuration); // Pass both parameters
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
// Add debug middleware
app.Use(async (context, next) =>
{
    // Check authentication status
    var authHeader = context.Request.Headers["Authorization"].ToString();
    Console.WriteLine($"Request: {context.Request.Path}");
    Console.WriteLine($"Auth Header: {authHeader}");
    
    await next();
    
    if (context.Response.StatusCode == 401)
    {
        Console.WriteLine("AUTH FAILED: 401 Unauthorized");
    }
});
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();