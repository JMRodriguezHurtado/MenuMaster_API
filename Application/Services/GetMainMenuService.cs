using GSUPAXRADARMainMenu.API.DTO;
using GSUPAXRADARMainMenu.Application.DTO;

namespace GSUPAXRADARMainMenu.Application.Services
{
    /// <summary>
    /// GetMainMenuService Class
    /// </summary>
    public class GetMainMenuService
    {
        private readonly QueryMainMenuService _queryMainMenuService;
        private readonly ILogger<GetMainMenuService> _logger;

        /// <summary>
        /// GetController Constructor
        /// </summary>
        /// <param name="queryMainMenuService"></param>
        /// <param name="logger"></param>
        public GetMainMenuService(QueryMainMenuService queryMainMenuService, ILogger<GetMainMenuService> logger)
        {
            _logger = logger;
            _queryMainMenuService = queryMainMenuService;
        }

        /// <summary>
        /// Consulta el menú por rol de usuario
        /// </summary>
        /// <param name="applicationUser"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<Response<IEnumerable<MainMenuDto>>> GetMainMenu(string applicationUser, string token)
        {
            try
            {
                var validator = new TokenJwtValidator(token, ["MEN_001"]);
                string validacion = validator.Validate();
                if (string.IsNullOrEmpty(validacion))
                {
                    _logger.LogInformation("Getting main menu.");
                    var response = await _queryMainMenuService.GetMainMenu(applicationUser);

                    _logger.LogInformation("Business were obtained correctly.");
                    return Response<IEnumerable<MainMenuDto>>.Transform(StatusCodes.Status200OK, "OK", response.Any() ? response : []);
                }
                else
                {
                    _logger.LogWarning(validacion);
                    return Response<IEnumerable<MainMenuDto>>.Transform(StatusCodes.Status401Unauthorized, validacion, []);
                }
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                return Response<IEnumerable<MainMenuDto>>.Transform(StatusCodes.Status500InternalServerError, ex.Message, []);
            }
        }

    }
}