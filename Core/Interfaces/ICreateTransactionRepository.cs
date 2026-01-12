using GSUPAXRADARMainMenu.Core.Entities;

namespace GSUPAXRADARMainMenu.Core.Interfaces
{
    /// <summary>
    /// ICreateTransactionRepository Contract
    /// </summary>
    public interface ICreateTransactionRepository
    {
        /// <summary>
        /// CreateTransaction Definition Method
        /// </summary>
        /// <param name="transaction"></param>
        /// <returns></returns>
        Task<string> CreateTransaction(Transaction transaction);
    }
}