using NLog.Extensions.Logging;
using GSUPAXRADARMainMenu.Infraestructure;

var factory = new LoggerFactory();
ILogger _logger = factory.CreateLogger("Program");

var builder = WebApplication.CreateBuilder(args);

#region Configuracion adicional
builder.Services.AddAntiforgery(o => o.SuppressXFrameOptionsHeader = true);
// Utilizar la clase InjectionFactory para registrar los servicios
InjectionFactory.RegisterServices(builder.Services, builder.Configuration);
_logger.LogInformation("Adding authentication configuration");
builder.Services.AddAuthentication(builder.Configuration);
_logger.LogInformation("Adding versioning configuration");
builder.Services.AddVersioning();
_logger.LogInformation("Adding swagger configuration");
builder.Services.AddSwagger();
builder.Logging.ClearProviders();
builder.Logging.AddNLog("nlog.config");
// Configura los servicios de CORS
_logger.LogInformation("Adding policies configuration");
builder.Services.AddCors(options => {
    options.AddPolicy("MyCorsPolicy", policy => {
        // Dominios permitidos (local, RADAR)
        _logger.LogInformation("Adding origins AllowAnyHeader, AllowAnyMethod, AllowCredentials");
        policy.WithOrigins("http://localhost:3000", "http://10.199.128.22", "https://10.199.128.22")
              .AllowAnyHeader()
              .AllowAnyMethod()
              // Permite el envío de credenciales (cookies, encabezados de autorización, etc.)
              .AllowCredentials();
    });
});
#endregion

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAntiforgery(options => options.HeaderName = "XSRF-TOKEN");

var app = builder.Build();

//app.Use(async (context, next) =>
//{
//    context.Response.Headers.Append("Content-Security-Policy", "default-src 'self';");
//    await next();
//});


// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//app.UseSwaggerUI(config =>
//{
//    config.ConfigObject.AdditionalItems["syntaxHighlight"] = new Dictionary<string, object>
//    {
//        ["activated"] = false
//    };
//});
//}

app.UseCors("MyCorsPolicy");

app.UseHttpsRedirection();

_logger.LogInformation("Adding use authorization configuration");
app.UseAuthorization();

app.MapControllers();

app.Run();