namespace GSUPAXRADARMainMenu.Core.Services
{
    /// <summary>
    /// Clase para encriptación
    /// </summary>
    public static class Encryption
    {
        /// <summary>
        /// Método para encriptar una cadena
        /// </summary>
        public static string Codificar(string cadena)
        {
            string resultado = string.Empty;
            byte[] codificada = System.Text.Encoding.Unicode.GetBytes(cadena);
            resultado = Convert.ToBase64String(codificada);
            return resultado;
        }

        /// <summary>
        /// Método para desencriptar una cadena
        /// </summary>
        public static string Decodificar(this string cadena)
        {
            string result = string.Empty;
            byte[] decodificada = Convert.FromBase64String(cadena);
            result = System.Text.Encoding.Unicode.GetString(decodificada);
            return result;
        }

    }
}