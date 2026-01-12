namespace GSUPAXRADARMainMenu.API.DTO
{
    /// <summary>
    /// Lambda Request: object for requests
    /// </summary>
    public class LambdaRequest
    {
        /// <summary>
        /// Action: Function to be invoked
        /// </summary>
        public string Action { get; set; } = string.Empty;
        /// <summary>
        /// Token: Security Token
        /// </summary>
        public string? Token { get; set; }
        /// <summary>
        /// Parameters
        /// </summary>
        public Dictionary<string, object>? Parameters { get; set; }
    }
}
