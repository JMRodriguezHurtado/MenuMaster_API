using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GSUPAXRADARMainMenu.Application.Services;
using GSUPAXRADARMainMenu.API.DTO;
using GSUPAXRADARMainMenu.Application.DTO;

namespace GSUPAXRADARMainMenu.API
{
    /// <summary>
    /// GetController Class
    /// </summary>
    [Route("api/MainMenu/v1/")]
    [ApiController]
    public class GetController : Controller
    {
        private readonly QueryMainMenuService _queryMainMenuService;
        private readonly ILogger<GetController> _logger;

        /// <summary>
        /// GetController Constructor
        /// </summary>
        /// <param name="queryMainMenuService"></param>
        /// <param name="logger"></param>
        public GetController(QueryMainMenuService queryMainMenuService, ILogger<GetController> logger)
        {
            _queryMainMenuService = queryMainMenuService;
            _logger = logger;
        }


        /// <summary>
        /// Consulta el menú por rol de usuario
        /// </summary>
        /// <returns></returns>
        [HttpGet("main-menu/{ApplicationUser}")]
        [Authorize(Roles = "MEN_001")]
        public async Task<ActionResult<IEnumerable<MainMenuDto>>> GetMainMenu(string ApplicationUser)
        {
            try
            {
                _logger.LogInformation("Getting main menu.");
                var response = await _queryMainMenuService.GetMainMenu(ApplicationUser);
                var respuesta = new Response<IEnumerable<MainMenuDto>>
                {
                    Code = "200", //success
                    Message = "OK", //Mensaje OK
                    Folio = Guid.NewGuid().ToString(),
                    Result = response.Any() ? response : new List<MainMenuDto>()
                };
                
                _logger.LogInformation("Business were obtained correctly.");
                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                // log4net
                _logger.LogError(ex, "An error occurred while obtaining the information.");
                var respuestaError = new Response<object>
                {
                    Code = "404", //error
                    Message = ex.Message,
                    Folio = Guid.NewGuid().ToString(),
                    Result = new List<BusinessDto>()
                };
                return StatusCode(500, respuestaError);
            }
        }

    }
}