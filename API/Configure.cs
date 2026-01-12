using GSUPAXRADARMainMenu.Infraestructure;

namespace GSUPAXRADARMainMenu.API
{
    /// <summary>
    /// Configure Class
    /// </summary>
    public class Configure
    {
        /// <summary>
        /// Main
        /// </summary>
        /// <param name="args"></param>
        public static void Main(string[] args)
        {
            // Crea un host para Lambda similar a un ASP.NET Core
            var host = CreateHostBuilder(args).Build();

            // Ejecutar Lambda (esto es lo que invoca la función)
            host.Run();
        }

        /// <summary>
        /// Método para configurar los servicios (similar a ConfigureServices)
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    // Utilizar la clase InjectionFactory para registrar los servicios
                    InjectionFactory.RegisterServices(services, context.Configuration);
                });
    }
}