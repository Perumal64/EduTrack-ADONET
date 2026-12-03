
using EduTrack.ADONET.API.Configuration;
using EduTrack.ADONET.API.Data;
using EduTrack.ADONET.API.Interfaces.Repositories;
using EduTrack.ADONET.API.Interfaces.Services;
using EduTrack.ADONET.API.Models;
using EduTrack.ADONET.API.Repositories;
using EduTrack.ADONET.API.Services;
using EduTrack.ADONET.API.Middleware;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// =========================================
// 1. CONTROLLER SERVICES
// =========================================

builder.Services.AddControllers();

// =========================================
// 2. OPENAPI AND SWAGGER JWT CONFIGURATION
// =========================================

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
            document.Components ??=
                new OpenApiComponents();

            document.Components.SecuritySchemes ??=
                new Dictionary<string, OpenApiSecurityScheme>();

            document.Components.SecuritySchemes["Bearer"] =
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description =
                        "Enter the JWT token received after login."
                };

            return Task.CompletedTask;
        });

    options.AddOperationTransformer(
        (operation, context, cancellationToken) =>
        {
            var metadata = context.Description
                .ActionDescriptor.EndpointMetadata;

            bool requiresAuthorization =
                metadata.OfType<IAuthorizeData>().Any();

            bool allowsAnonymous =
                metadata.OfType<IAllowAnonymous>().Any();

            if (requiresAuthorization && !allowsAnonymous)
            {
                operation.Security ??=
                    new List<OpenApiSecurityRequirement>();

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference =
                                    new OpenApiReference
                                    {
                                        Type =
                                            ReferenceType.SecurityScheme,
                                        Id = "Bearer"
                                    }
                            },
                            Array.Empty<string>()
                        }
                    });
            }

            return Task.CompletedTask;
        });
});

// =========================================
// 3. STANDARD API ERROR RESPONSES
// =========================================

builder.Services.AddProblemDetails();

// =========================================
// 4. DATABASE CONNECTION FACTORY
// =========================================

builder.Services.AddSingleton<SqlConnectionFactory>();

// =========================================
// 5. REPOSITORY DEPENDENCY INJECTION
// =========================================


// REPOSITORY DEPENDENCY INJECTION

builder.Services.AddScoped<
    ICategoryRepository,
    CategoryRepository>();

builder.Services.AddScoped<
    IUserRepository,
    UserRepository>();

builder.Services.AddScoped<
    ICourseRepository,
    CourseRepository>();

builder.Services.AddScoped<
    IResourceRepository,
    ResourceRepository>();

builder.Services.AddScoped<
    IDashboardRepository,
    DashboardRepository>();




// =========================================
// 6. SERVICE DEPENDENCY INJECTION
// =========================================

builder.Services.AddScoped<
    ICategoryService,
    CategoryService>();

builder.Services.AddScoped<
    IAuthService,
    AuthService>();

builder.Services.AddScoped<
    IJwtService,
    JwtService>();

builder.Services.AddScoped<
    ICourseService,
    CourseService>();

builder.Services.AddScoped<
    IResourceService,
    ResourceService>();

builder.Services.AddScoped<
    IDashboardService,
    DashboardService>();
// =========================================
// 7. PASSWORD HASHING
// =========================================

builder.Services.AddScoped<
    IPasswordHasher<User>,
    PasswordHasher<User>>();

// =========================================
// 8. LOAD JWT SETTINGS
// =========================================

var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "JWT configuration is missing.");

if (string.IsNullOrWhiteSpace(jwtSettings.Key))
{
    throw new InvalidOperationException(
        "JWT signing key is missing. Configure User Secrets.");
}

var keyBytes =
    Convert.FromBase64String(jwtSettings.Key);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "JWT signing key must be at least 32 bytes.");
}

builder.Services.AddSingleton(jwtSettings);

// =========================================
// 9. JWT AUTHENTICATION
// =========================================

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidIssuer = jwtSettings.Issuer,

                ValidateAudience = true,

                ValidAudience = jwtSettings.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(keyBytes),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                NameClaimType = "name",

                RoleClaimType = "role",

                ClockSkew = TimeSpan.Zero
            };
    });

// =========================================
// 10. AUTHORIZATION
// =========================================

builder.Services.AddAuthorization();


// =========================================
// 11. BUILD APPLICATION
// =========================================

var app = builder.Build();

// =========================================
// 12. GLOBAL EXCEPTION HANDLING
// =========================================

app.UseMiddleware<ExceptionMiddleware>();

// =========================================
// 13. SWAGGER DEVELOPMENT CONFIGURATION
// =========================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "EduTrack ADO.NET API V1");

        options.RoutePrefix = "swagger";
    });
}

// =========================================
// 14. HTTPS REDIRECTION
// =========================================

app.UseHttpsRedirection();

// =========================================
// 15. ANGULARJS FRONTEND HOSTING
// =========================================

app.UseDefaultFiles();

app.UseStaticFiles();

// =========================================
// 16. AUTHENTICATION MIDDLEWARE
// =========================================

app.UseAuthentication();

// =========================================
// 17. AUTHORIZATION MIDDLEWARE
// =========================================

app.UseAuthorization();

// =========================================
// 18. MAP REST API CONTROLLERS
// =========================================

app.MapControllers();

// =========================================
// 19. REDIRECT ROOT URL TO FRONTEND
// =========================================

app.MapGet("/", () =>
    Results.Redirect("/edutrack/"))
    .ExcludeFromDescription();

// =========================================
// 20. START APPLICATION
// =========================================

app.Run();
