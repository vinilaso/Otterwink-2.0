using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Otterwink.Application.Mappings.Identity;
using System.Text;

namespace Otterwink.WebApp
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddWebServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers();

            AddApiExplorer(services);
            AddApiAuthentication(services, configuration);
            AddCorsPolicy(services, CorsPolicy.AllowReactApp);

            return services;
        }
        private static void AddApiExplorer(IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Otterwink API", Version = "v1" });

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
                        Array.Empty<string>()
                    }
                });
            });
        }

        private static void AddCorsPolicy(IServiceCollection services, CorsPolicy corsPolicy)
        {
            services.AddCors(options =>
            {
                options.AddPolicy(corsPolicy.Name,
                    policy =>
                    {
                        policy.WithOrigins(corsPolicy.Origins);

                        if (corsPolicy.AllowedHeaders.Length == 0) policy.AllowAnyHeader();
                        else policy.WithHeaders(corsPolicy.AllowedHeaders);

                        if (corsPolicy.AllowedMethods.Length == 0) policy.AllowAnyMethod();
                        else policy.WithMethods(corsPolicy.AllowedMethods);
                    });
            });

            CorsPolicy.AddedPolicies.Add(corsPolicy);
        }

        private static void AddApiAuthentication(IServiceCollection services, IConfiguration configuration)
        {
            JWTSection jwtSettings = configuration.GetJWTSection();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(jwtSettings.Key),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });
        }
    }
}
