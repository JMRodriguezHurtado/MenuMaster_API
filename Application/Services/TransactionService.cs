using Microsoft.Extensions.Options;
using GSUPAXRADARMainMenu.Core.Entities;
using GSUPAXRADARMainMenu.Core.Interfaces;
using GSUPAXRADARMainMenu.Core.Services;

namespace GSUPAXRADARMainMenu.Application.Services
{
    /// <summary>
    /// TransactionService Class
    /// </summary>
    public class TransactionService
    {
        private readonly ICreateTransactionRepository _createTransactionRepository;
        private readonly SecurityKeys _securityKeys;

        /// <summary>
        /// TransactionService Constructor
        /// </summary>
        /// <param name="createTransactionRepository"></param>
        public TransactionService(ICreateTransactionRepository createTransactionRepository, IOptions<SecurityKeys> optionsSecurityKeys)
        {
            _createTransactionRepository = createTransactionRepository;
            _securityKeys = optionsSecurityKeys.Value;
        }

        /// <summary>
        /// Método que es consumida por el controlador y envia petición a la capa de infraestructura.
        /// </summary>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public async Task<string> CreateTransaction(Transaction transaction)
        {
            DecryptMetadata(transaction);
            DecryptShortData(transaction);
            var validate = transaction.ValidateCreate();
            if (string.IsNullOrEmpty(validate))
            {
                return await _createTransactionRepository.CreateTransaction(transaction);
            }
            else
            {
                return validate;
            }
        }

        private Transaction DecryptMetadata(Transaction transaction)
        {
            DecryptAES decryptAES = new DecryptAES();
            var metadataDecrypt = decryptAES.Decrypt(_securityKeys?.AESKey ?? string.Empty, _securityKeys?.AESHmac ?? string.Empty, transaction?.Metadata ?? string.Empty);
            transaction.Metadata = metadataDecrypt;
            return transaction;
        }

        private Transaction DecryptShortData(Transaction transaction)
        {
            DecryptECC decryptECC = new DecryptECC();
            var apiUserDecrypt = decryptECC.Decrypt(transaction?.ApiUser ?? string.Empty, _securityKeys?.ECCIv ?? string.Empty, _securityKeys?.ECCKey ?? string.Empty);
            transaction.ApiUser = apiUserDecrypt;
            var applicationUserDecrypt = decryptECC.Decrypt(transaction?.ApplicationUser ?? string.Empty, _securityKeys?.ECCIv ?? string.Empty, _securityKeys?.ECCKey ?? string.Empty);
            transaction.ApplicationUser = applicationUserDecrypt;
            return transaction;
        }

    }
}