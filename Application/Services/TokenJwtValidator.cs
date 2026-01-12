using GSUPAXRADARMainMenu.Core.Interfaces;
using GSUPAXRADARMainMenu.Core.Services;

namespace GSUPAXRADARMainMenu.Application.Services
{
    /// <summary>
    /// TokenJwtValidator Class
    /// </summary>
    public class TokenJwtValidator
    {
        private readonly string _token;
        private readonly List<IRule> _rulesValidators;

        /// <summary>
        /// TokenJwtValidator Constructor
        /// </summary>
        /// <param name="token"></param>
        /// <param name="roles"></param>
        public TokenJwtValidator(string token, string[] roles)
        {
            _token = token;
            _rulesValidators = new()
        {
            new TokenValidationRule(),
            new ExpirationValidateRule(),
            new RoleValidationRule(roles)
        };
        }

        /// <summary>
        /// Método que aplica las validaciones al token
        /// </summary>
        /// <returns></returns>
        public string Validate()
        {
            string error = string.Empty;
            foreach (var rule in _rulesValidators)
            {
                error = rule.Validate(_token);
                if (!string.IsNullOrEmpty(error))
                {
                    break;
                }
            }
            return error;
        }
    }
}