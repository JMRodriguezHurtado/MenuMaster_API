using GSUPAXRADARMainMenu.API.DTO;
using GSUPAXRADARMainMenu.Core.Entities;

namespace GSUPAXRADARMainMenu.Core.Interfaces
{
    public interface ISecurityServiceAgent
    {
        /// <summary>
        /// Generación de token
        /// </summary>
        /// <param name="generateTokenRequest"></param>
        /// <returns></returns>
        Task<Response<string>> GenerateToken(GenerateTokenRequest generateTokenRequest);
    }
}