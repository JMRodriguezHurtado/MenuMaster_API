using System.IdentityModel.Tokens.Jwt;
using GSUPAXRADARMainMenu.Core.Interfaces;

namespace GSUPAXRADARMainMenu.Core.Services;

/// <summary>
/// TokenValidationRule Class
/// </summary>
public class TokenValidationRule : IRule
{
    /// <summary>
    /// Método de validación de token valido
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    public string Validate(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return "Token is empty";
        }

        var handler = new JwtSecurityTokenHandler();
        try
        {
            handler.ReadJwtToken(token);
        }
        catch (Exception)
        {
            return "Invalid token format";
        }

        return string.Empty;
    }
}