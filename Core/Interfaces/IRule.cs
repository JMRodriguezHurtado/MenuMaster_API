namespace GSUPAXRADARMainMenu.Core.Interfaces
{
    public interface IRule
    {
        /// <summary>
        /// Validate Definition Method
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        string Validate(string token);
    }
}