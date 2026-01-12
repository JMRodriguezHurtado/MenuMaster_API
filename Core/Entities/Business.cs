namespace GSUPAXRADARMainMenu.Core.Entities
{
    /// <summary>
    /// Business Entity Class
    /// </summary>
    public class Business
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
        /// BusinessDescription Property
        /// </summary>
        public string? BusinessDescription { get; set; }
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
        /// User Property
        /// </summary>
        public string? User { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate()
        {
            if (CostCenterId == null || CostCenterId <= 0)
            {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
            }
            if (string.IsNullOrEmpty(BusinessName) || BusinessName?.Length >= 60)
            {
                return "El valor del campo BusinessName tiene que ser diferente de null o vacío y con una longitud maxima de 60 caracteres.";
            }
            if (string.IsNullOrEmpty(BusinessDescription) && BusinessDescription?.Length >= 500)
            {
                return "El valor del campo BusinessDescription tiene que ser diferente de null o vacío y con una longitud maxima de 500 caracteres.";
            }
            if (Active == null)
            {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            if (string.IsNullOrEmpty(User) || User?.Length >= 20)
            {
                return "El valor del campo User tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateUpdate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateUpdate()
        {
            if (BusinessId == null || BusinessId <= 0)
            {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
            }
            if (CostCenterId == null || CostCenterId <= 0)
            {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
            }
            if (string.IsNullOrEmpty(BusinessName) || BusinessName?.Length >= 60)
            {
                return "El valor del campo BusinessName tiene que ser diferente de null o vacío y con una longitud maxima de 60 caracteres.";
            }
            if (string.IsNullOrEmpty(BusinessDescription) || BusinessDescription?.Length >= 500)
            {
                return "El valor del campo BusinessDescription tiene que ser diferente de null o vacío y con una longitud maxima de 500 caracteres.";
            }
            if (string.IsNullOrEmpty(User) || User?.Length >= 20)
            {
                return "El valor del campo User tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            return string.Empty;
        }

        /// <summary>
        /// ValidateDelete Method
        /// </summary>
        /// <returns></returns>
        public string ValidateDelete()
        {
            if (BusinessId == null || BusinessId <= 0)
            {
                return "El valor del campo BusinessId tiene que ser diferente de null y mayor a cero.";
            }

            if (Active == null)
            {
                return "El valor del campo Active tiene que ser diferente de null.";
            }
            return string.Empty;
        }
    }
}