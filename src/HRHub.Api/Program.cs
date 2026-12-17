using HRHub.Api.Services;
using HRHub.Infrastructure;
using HRHub.Infrastructure.Interceptors;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ---- Services ----------------------------------------------------------

builder.Services.AddControllers();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddInfrastructure(builder.Configuration);

// Microsoft Entra ID (Azure AD) JWT bearer authentication.
// Fill in the "AzureAd" section of appsettings.json (or appsettings.Development.json /
// user-secrets / environment variables) with your App Registration's TenantId, ClientId
// and Audience before running this API.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization();

const string CorsPolicyName = "DefaultCors";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicyName, policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
    });
});

builder.Services.AddEndpointsApiExplorer();
var azureTenantId = builder.Configuration["AzureAd:TenantId"] ?? "<tenant-id>";
var azureClientId = builder.Configuration["AzureAd:ClientId"] ?? "<client-id>";
var azureAudience = builder.Configuration["AzureAd:Audience"] ?? $"api://{azureClientId}";
var apiScope = $"{azureAudience}/Hub.Access";

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HR Hub API",
        Version = "v1",
        Description = $$"""
            ## Authentication (Microsoft Entra ID Bearer JWT)

            Every endpoint requires a valid Microsoft Entra ID access token (`Authorization: Bearer <token>`).

            | Setting | Value |
            |---|---|
            | **Tenant ID** | `{{azureTenantId}}` |
            | **Client ID** | `{{azureClientId}}` |
            | **Scope** | `{{apiScope}}` |

            ### How to get a token & authorize in Swagger
            1. **From the Employee Connect frontend (MSAL):**
               Request scope `["{{apiScope}}"]` via `acquireTokenSilent` / `acquireTokenPopup`, then copy the returned `accessToken` (or grab it from Browser DevTools -> Network -> `Authorization: Bearer ...` header).
            2. **Click `Authorize` (top right)** in Swagger UI.
            3. Paste **only the raw JWT token** (do **not** prefix with `Bearer ` — Swagger adds it automatically) and click **Authorize**.
            4. Test with **`GET /api/statuses`** (expects `200 OK` with baseline `ACT` and `DEL` statuses).

            ### API Conventions
            - **Audit fields** (`createdBy`, `createdDate`, `modifiedBy`, `modifiedDate`) are populated automatically from the token's `oid` claim.
            - **Soft delete** uses `PATCH /api/<resource>/{id}` (sets `statusId` to the `DEL` status). Only `/api/statuses/{id}` uses `DELETE`.
            """
    });

    var bearerScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = $"Paste the raw Microsoft Entra ID access token (JWT) for scope `{apiScope}`. Do NOT include the `Bearer ` prefix.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", bearerScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { { bearerScheme, Array.Empty<string>() } });
});

var app = builder.Build();

// ---- Pipeline ------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("v1/swagger.json", "HR Hub API v1");
    });
}

app.UseHttpsRedirection();

app.UseCors(CorsPolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
