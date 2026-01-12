namespace GSUPAXRADARMainMenu.Application.DTO
{
    /// <summary>
    /// BusinessDto Data Transfer Object Class
    /// </summary>
    public class BusinessDto
    {
        /// <summary>
        /// BusinessId Property
        /// </summary>
        public int? BusinessId { get; set; }

        /// <summary>
        /// CostCenterId Property
        /// </summary>
        public int? CostCenterId { get; set; }

        /// <summary>
        /// BusinessName Property
        /// </summary>
        public string? BusinessName { get; set; }

        /// <summary>
        /// Active Property
        /// </summary>
        public bool? Active { get; set; }

        /// <summary>
        /// RegisterDate Property
        /// </summary>
        public DateTime? RegisterDate { get; set; }

        /// <summary>
        /// UpdateDate Property
        /// </summary>
        public DateTime? UpdateDate { get; set; }

        /// <summary>
        /// UpdateDate User
        /// </summary>
        public string? User { get; set; }
    }
}