using System.Data;
using Dapper;
using GSUPAXRADARMainMenu.Application.DTO;
using GSUPAXRADARMainMenu.Core.Entities;
using GSUPAXRADARMainMenu.Core.Interfaces;

namespace GSUPAXRADARMainMenu.Infraestructure.Data
{
    /// <summary>
    /// Implementación de los métodos de accesso a base de datos
    /// </summary>
    public class QueryMainMenuRepository : IQueryMainMenuRepository
    {
        #region Conexion
        private readonly IDbConnectionFactory _connectionFactory;

        /// <summary>
        /// Contructor de la clase
        /// </summary>
        /// <param name="connectionFactory"></param>
        public QueryMainMenuRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        private IDbConnection Connection => _connectionFactory.CreateConnection();
        #endregion

        /// <summary>
        /// Método que consulta la información de negocios en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Business>> GetBusiness()
        {
            var query = "CATALOGOS.ADMSEL_NEGOCIOS_V2";
            using var connection = Connection;
            return await connection.QueryAsync<Business>(query);
        }

        /// <summary>
        /// Método que consulta la información del menu para un usuario en la base de datos y devuelve la respuesta a la capa de aplicación
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<MainMenu>> GetMainMenu(string ApplicationUser)
        {
            var query = "MENU.SISSEL_MENU_USUARIO";
            var parameters = new DynamicParameters();
            parameters.Add("@usuario", ApplicationUser, dbType: DbType.String);

            using var connection = Connection;
            return await connection.QueryAsync<MainMenu>(query, parameters);
        }
    }
}