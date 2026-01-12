using System.IdentityModel.Tokens.Jwt;
using GSUPAXRADARMainMenu.Core.Interfaces;

namespace GSUPAXRADARMainMenu.Core.Services
{
    /// <summary>
    /// RoleValidationRule Class
    /// </summary>
    public class RoleValidationRule : IRule
    {
        private readonly string[] _requiredRoles;

        /// <summary>
        /// RoleValidationRule Constructor
        /// </summary>
        /// <param name="requiredRoles"></param>
        public RoleValidationRule(string[] requiredRoles)
        {
            _requiredRoles = requiredRoles;
        }

        /// <summary>
        /// Método de validación de token para rol valido
        /// </summary>
        /// <param name="token"></param>
        /// <exception cref="Exception"></exception>
        public string Validate(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var roles = jwtToken.Claims.Where(c => c.Type == "role").Select(c => c.Value).ToArray();

            if (!_requiredRoles.All(role => roles.Contains(role)))
            {
                return "Required roles are missing in the token";
            }

            return string.Empty;
        }
    }
}