namespace GSUPAXRADARMainMenu.Core.Entities
{
    /// <summary>
    /// ErrorLog Class Entity
    /// </summary>
    public class ErrorLog
    {
        /// <summary>
        /// ErrorLogId Property
        /// </summary>
        public int ErrorLogId { get; set; }

        /// <summary>
        /// ServiceApiId Property
        /// </summary>
        public int ServiceApiId { get; set; }

        /// <summary>
        /// Metadata Property
        /// </summary>
        public string? Metadata { get; set; }

        /// <summary>
        /// Message Property
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// ApiUser Property
        /// </summary>
        public string? ApiUser { get; set; }

        /// <summary>
        /// ApplicationUser Property
        /// </summary>
        public string? ApplicationUser { get; set; }
    }
}