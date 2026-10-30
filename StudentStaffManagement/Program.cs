using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using StudentStaffManagementSystem.Data;
using StudentStaffManagementSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// SERVICES
// MVC/API controllers.
builder.Services.AddControllers();

// Swagger allows us to test the API through a browser.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token as: Bearer {token}"
    });


    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

});

// DATABASE
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString));
});

// HTTP CONTEXT
// Allows services such as TenantService to access
// the currently authenticated HTTP request.
builder.Services.AddHttpContextAccessor();

// APPLICATION SERVICES
builder.Services.AddScoped<PasswordService>();

builder.Services.AddScoped<JwtService>();

builder.Services.AddScoped<TenantService>();

builder.Services.AddScoped<AuditService>();

// JWT AUTHENTICATION
var jwtKey =
    builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT key is missing from appsettings.json.");

var jwtIssuer =
    builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "JWT issuer is missing from appsettings.json.");

var jwtAudience =
    builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "JWT audience is missing from appsettings.json.");

builder.Services
    .AddAuthentication(options =>
    {
        // JWT Bearer authentication is used for API requests.
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                // Check that the token was created by our application.
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                // Check that the token is intended for our application.
                ValidateAudience = true,
                ValidAudience = jwtAudience,

                // Check the signature.
                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),

                // Check that the token has not expired.
                ValidateLifetime = true,

                // Small clock tolerance between systems.
                ClockSkew = TimeSpan.FromMinutes(1)
            };
    });

// Authorization enables [Authorize] and role-based
// [Authorize(Roles = "...")] attributes.
builder.Services.AddAuthorization();

var app = builder.Build();

// DATABASE INITIALISATION
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context =
        services.GetRequiredService<AppDbContext>();

    var passwordService =
        services.GetRequiredService<PasswordService>();

    // Run migrations and insert demo data.
    await DbSeeder.SeedAsync(
        context,
        passwordService);
}

// HTTP REQUEST PIPELINE
// Swagger is useful during development/testing.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

// Redirect HTTP to HTTPS where HTTPS is configured.
app.UseHttpsRedirection();

// Serve HTML/CSS/JavaScript from wwwroot.
app.UseDefaultFiles();
app.UseStaticFiles();

// Authentication MUST come before Authorization.
app.UseAuthentication();

app.UseAuthorization();

// API controllers.
app.MapControllers();


//Frontend Fallback

// If the browser requests an unknown non-API route,
// return index.html.
//
// This allows our simple frontend to work as part of the
// same ASP.NET Core application.
app.MapFallbackToFile("index.html");

app.Run();

//stopped at 13.Build Application