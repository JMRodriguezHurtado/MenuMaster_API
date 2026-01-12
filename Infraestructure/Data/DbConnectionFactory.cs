using System.Data;
using System.Data.SqlClient;
using GSUPAXRADARMainMenu.Core.Interfaces;

namespace GSUPAXRADARMainMenu.Infraestructure.Data
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        /// <summary>
        /// Contructor de la clase
        /// </summary>
        public DbConnectionFactory(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new ArgumentException("La cadena de conexión no puede ser nula o vacía.", nameof(connectionString));
            }

            _connectionString = connectionString;
        }

        /// <summary>
        /// Método de creación de la conexión
        /// </summary>
        public IDbConnection CreateConnection()
        {
            try
            {
                return new SqlConnection(_connectionString);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error al crear la conexión a la base de datos.", ex);
            }
        }

    }
}