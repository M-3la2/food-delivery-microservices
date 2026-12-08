using FoodDelivery.Services.Shared;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Squirrel.Core.Security;

namespace FoodDelivery.Services.Billing.Shared.Extensions.HostApplicationBuilderExtensions;

public static partial class HostApplicationBuilderExtensions
{
    public static IHostApplicationBuilder AddCustomAuthentication(this IHostApplicationBuilder builder)
    {
        // Configure JWT Bearer authentication
        builder
            .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = builder.Configuration["Jwt:Authority"];
                options.Audience = builder.Configuration["Jwt:Audience"];
                options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    NameClaimType = "name",
                    RoleClaimType = "role",
                };

                // Preserve ALL claims from the token
                options.MapInboundClaims = false;
            });

        return builder;
    }

    public static IHostApplicationBuilder AddCustomAuthorization(this IHostApplicationBuilder builder)
    {
        builder.Services.AddAuthorization(options =>
        {
            // Read policy - allows reading billing data
            options.AddPolicy(
                Authorization.Policies.BillingReadPolicy,
                policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(
                        ClaimsType.Scope,
                        Authorization.Scopes.BillingRead,
                        Authorization.Scopes.BillingFull
                    );
                    policy.RequireClaim(
                        ClaimsType.Permission,
                        Authorization.UserPermissions.BillingRead,
                        Authorization.UserPermissions.BillingFull
                    );
                }
            );

            // Write policy - allows writing billing data
            options.AddPolicy(
                Authorization.Policies.BillingWritePolicy,
                policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(
                        ClaimsType.Scope,
                        Authorization.Scopes.BillingWrite,
                        Authorization.Scopes.BillingFull
                    );
                    policy.RequireClaim(
                        ClaimsType.Permission,
                        Authorization.UserPermissions.BillingWrite,
                        Authorization.UserPermissions.BillingFull
                    );
                }
            );

            // Role-based policies
            options.AddPolicy(
                Authorization.Policies.AdminPolicy,
                x => x.RequireRole(Authorization.Roles.Admin)
            );
            options.AddPolicy(
                Authorization.Policies.UserPolicy,
                x => x.RequireRole(Authorization.Roles.User)
            );
        });

        return builder;
    }
}