namespace GSUPAXRADARMainMenu.Core.Entities
{
    /// <summary>
    /// GenerateTokenRequest Class Entity
    /// </summary>
    public class GenerateTokenRequest
    {
        /// <summary>
        /// User Property
        /// </summary>
        public string? User { get; set; }

        /// <summary>
        /// ApplicationUser Property
        /// </summary>
        public string? ApplicationUser { get; set; }

        /// <summary>
        /// Password Property
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Ip Property
        /// </summary>
        public string? Ip { get; set; }

        /// <summary>
        /// BrowserId Property
        /// </summary>
        public int? BrowserId { get; set; }
    }
}