using MainMenu.API.DTO;
using MainMenu.Core.Entities;

namespace MainMenu.Core.Interfaces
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