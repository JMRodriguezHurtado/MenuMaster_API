using AutoMapper;
using Microsoft.Extensions.Options;
using GSUPAXRADARMainMenu.Core.Entities;
using GSUPAXRADARMainMenu.Core.Services;

namespace GSUPAXRADARMainMenu.Application.Services
{
    /// <summary>
    /// Clase para manejo de servicios
    /// </summary>
    public class DecryptService
    {
        #region Repository
        private readonly IMapper _mapper;
        private readonly SecurityKeys _securityKeys;

        public DecryptService(IMapper mapper, IOptions<SecurityKeys> optionsSecurityKeys)
        {
            _mapper = mapper;
            _securityKeys = optionsSecurityKeys.Value;
        }
        #endregion

        /// <summary>
        /// Método para la desencriptación del archivo, cadenas largas
        /// </summary>
        public string DecryptFileAES(string encryptedFile)
        {
            DecryptAES decryptAES = new DecryptAES();
            var fileDecrypt = decryptAES.Decrypt(_securityKeys?.AESKey ?? string.Empty, _securityKeys?.AESHmac ?? string.Empty, encryptedFile ?? string.Empty);

            return fileDecrypt;
        }

        /// <summary>
        /// Método para la desencriptación del usuario de la aplicación, cadenas cortas
        /// </summary>
        public string DecryptApplicationUser(string userEncrypt)
        {
            DecryptECC decryptECC = new DecryptECC();
            var applicationUserDecrypt = decryptECC.Decrypt(userEncrypt ?? string.Empty, _securityKeys?.ECCIv ?? string.Empty, _securityKeys?.ECCKey ?? string.Empty);

            return applicationUserDecrypt;
        }
    }
}