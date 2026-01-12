namespace GSUPAXRADARMainMenu.API.DTO
{
    /// <summary>
    /// API Response
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Response<T>
    {
        /// <summary>
        /// Code Property
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// Message Property
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// Folio Property
        /// </summary>
        public string? Folio { get; set; }

        /// <summary>
        /// Result Property
        /// </summary>
        public T? Result { get; set; }

        /// <summary>
        /// Método de respuesta de un tipo especifico
        /// </summary>
        /// <param name="statusCode"></param>
        /// <param name="message"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static Response<T> Transform(int statusCode, string message, T result)
        {
            return new Response<T>
            {
                Code = statusCode.ToString(),
                Message = message,
                Folio = Guid.NewGuid().ToString(),
                Result = result
            };
        }
    }
}