using System.Net.Mime;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using GSUPAXRADARMainMenu.API.DTO;
using GSUPAXRADARMainMenu.Core.Entities;

namespace GSUPAXRADARMainMenu.Infraestructure
{
    /// <summary>
    /// Controlador AuthenticationExtensions
    /// </summary>
    public static class AuthenticationExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection AddAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddConsole());
            ILogger logger = factory.CreateLogger("Program");

            var appSettingsSection = configuration.GetSection("Config");
            services.Configure<SettingsAuthenticate>(appSettingsSection);

            // configure jwt authentication
            var authenticateSettings = appSettingsSection.Get<SettingsAuthenticate>();

            var key = Encoding.ASCII.GetBytes(authenticateSettings?.Secret ?? string.Empty);
            var Issuer = authenticateSettings?.Issuer;
            var Audience = authenticateSettings?.Audience;

            logger.LogInformation("Registrando authentication {1}", "apiMainMenu");
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        // Ensure we always have an error and error description.
                        if (string.IsNullOrEmpty(context.Error))
                            context.Error = "invalid_token";
                        if (string.IsNullOrEmpty(context.ErrorDescription))
                            context.ErrorDescription = "This request requires a valid JWT access token to be provided";

                        // Add some extra context for expired tokens.
                        if (context.AuthenticateFailure != null && context.AuthenticateFailure.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            var authenticationException = context.AuthenticateFailure as SecurityTokenExpiredException;
                            context.ErrorDescription = $"Token has expired";
                        }
                        var respuestaError = new Response<object>
                        {
                            Code = context.Response.StatusCode.ToString(),
                            Message = context.ErrorDescription,
                            Folio = Guid.NewGuid().ToString(),
                            Result = null
                        };

                        return context.Response.WriteAsync(JsonConvert.SerializeObject(respuestaError));
                    },
                    OnForbidden = context =>
                    {
                        var respuestaForbiddenError = new Response<object>
                        {
                            Code = context.Response.StatusCode.ToString(),
                            Message = "You don't have permissions to access the requested resource",
                            Folio = Guid.NewGuid().ToString(),
                            Result = null
                        };
                        context.Response.StatusCode = context.Response.StatusCode;
                        context.Response.ContentType = MediaTypeNames.Application.Json;
                        context.Response.BodyWriter.WriteAsync(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(respuestaForbiddenError)));
                        return Task.CompletedTask;
                    }
                };
                x.RequireHttpsMetadata = false;
                x.SaveToken = false;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = Issuer,
                    ValidateAudience = true,
                    ValidAudience = Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            return services;
        }
    }
}