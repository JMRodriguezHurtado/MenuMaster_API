using GSUPAXRADARMainMenu.API.DTO;
using GSUPAXRADARMainMenu.Core.Entities;

namespace GSUPAXRADARMainMenu.Core.Interfaces
{
    public interface IEventLogServiceAgent
    {
        /// <summary>
        /// CreateTransaction Definition Method
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="generateTokenRequest"></param>
        /// <returns></returns>
        Task<Response<bool>> CreateTransaction(Transaction transaction, GenerateTokenRequest generateTokenRequest);

        /// <summary>
        /// CreateErrorLog Definition Method
        /// </summary>
        /// <param name="errorLog"></param>
        /// <param name="generateTokenRequest"></param>
        /// <returns></returns>
        Task<Response<bool>> CreateErrorLog(ErrorLog errorLog, GenerateTokenRequest generateTokenRequest);

    }
}