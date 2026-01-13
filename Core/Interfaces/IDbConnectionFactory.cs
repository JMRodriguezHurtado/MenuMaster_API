using System.Data;

namespace MainMenu.Core.Interfaces
{
    public interface IDbConnectionFactory
    {
        /// <summary>
        /// Método de creación de la conexión
        /// </summary>
        IDbConnection CreateConnection();
    }
}