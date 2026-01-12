using GSUPAXRADARMainMenu.Application.DTO;
using GSUPAXRADARMainMenu.Application.Services;
using GSUPAXRADARMainMenu.Core.Entities;
using GSUPAXRADARMainMenu.Core.Interfaces;
using GSUPAXRADARMainMenu.Core.Services;
using GSUPAXRADARMainMenu.Infraestructure.Data;
using GSUPAXRADARMainMenu.Infraestructure.Services;

namespace GSUPAXRADARMainMenu.Infraestructure
{
    /// <summary>
    /// InjectionFactory Class
    /// </summary>
    public static class InjectionFactory
    {
        /// <summary>
        /// Registro de inyección de dependencias
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <exception cref="ArgumentException"></exception>
        public static void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            try
            {
                #region Fabrica de conexiones
                var connectionStringEncrypt = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
                var appSettingsSecurityKeys = configuration.GetSection("SecurityKeys");
                services.Configure<SecurityKeys>(appSettingsSecurityKeys);
                var securityKeys = appSettingsSecurityKeys.Get<SecurityKeys>();

                var connectionString = Encryption.Decodificar(connectionStringEncrypt);
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new ArgumentException("La cadena de conexión no puede ser nula o vacía.", nameof(connectionString));
                }

                services.AddSingleton<IDbConnectionFactory>(new DbConnectionFactory(connectionString));
                services.AddScoped<IQueryMainMenuRepository>(provider => new QueryMainMenuRepository(provider.GetRequiredService<IDbConnectionFactory>()));
                //services.AddScoped<ICreateMainMenuRepository>(provider => new CreateMainMenuRepository(provider.GetRequiredService<IDbConnectionFactory>(), provider.GetRequiredService<ILogger<CreateMainMenuRepository>>()));
                services.AddTransient<DecryptService>();
                services.AddTransient<QueryMainMenuService>();
                services.AddTransient<GetMainMenuService>();

                // Registro de todas las estrategias

                // AutoMapper
                services.AddAutoMapper(cfg =>
                {
                    // Agrega más configuraciones de mapeo si es necesario
                    cfg.CreateMap<Business, BusinessDto>();
                    cfg.CreateMap<MainMenu, MainMenuDto>();

                });
                #endregion
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error al conectar con la base de datos.", nameof(ex.Message));
            }
        }
    }
}