namespace GSUPAXRADARMainMenu.Core.Entities
{
    /// <summary>
    /// Transaction Class Entity
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// TransactionId Property
        /// </summary>
        public int TransactionId { get; set; }

        /// <summary>
        /// OperationId Property
        /// </summary>
        public int OperationId { get; set; }

        /// <summary>
        /// Metadata Property
        /// </summary>
        public string? Metadata { get; set; }

        /// <summary>
        /// Observation Property
        /// </summary>
        public string? Observation { get; set; }

        /// <summary>
        /// ApiUser Property
        /// </summary>
        public string? ApiUser { get; set; }

        /// <summary>
        /// ApplicationUser Property
        /// </summary>
        public string? ApplicationUser { get; set; }

        /// <summary>
        /// Ip Property
        /// </summary>
        public string? Ip { get; set; }

        /// <summary>
        /// ValidateCreate Method
        /// </summary>
        /// <returns></returns>
        public string ValidateCreate()
        {
            if (OperationId <= 0)
            {
                return "El valor del campo OperationId tiene que ser diferente de null y mayor a cero.";
            }
            if (string.IsNullOrEmpty(Metadata))
            {
                return "El valor del campo Metadata tiene que ser diferente de null o vacío";
            }
            if (string.IsNullOrEmpty(ApiUser) || ApiUser?.Length >= 20)
            {
                return "El valor del campo ApiUser tiene que ser diferente de null o vacío y con una longitud maxima de 20 caracteres.";
            }
            if (string.IsNullOrEmpty(Ip) || Ip?.Length >= 200)
            {
                return "El valor del campo Ip tiene que ser diferente de null o vacío y con una longitud maxima de 200 caracteres.";
            }
            return string.Empty;
        }

    }
}