using MainMenu.Application.DTO;
using MainMenu.Core.Entities;

namespace MainMenu.Core.Interfaces
{
    /// <summary>
    /// IQueryMainMenuRepository Contract
    /// </summary>
    public interface IQueryMainMenuRepository
    {
        /// <summary>
        /// GetBusiness Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Business>> GetBusiness();

        /// <summary>
        /// GetBusiness Definition Method
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<MainMenu>> GetMainMenu(string applicationUser);

    }
}