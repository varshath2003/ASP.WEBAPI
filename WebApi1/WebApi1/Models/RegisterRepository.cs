using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Webapi1.Models
{
    public interface IRegisterRepository
    {
        Task<IEnumerable<Register>> GetAllRegistersAsync();
    }

    public class RegisterRepository : IRegisterRepository
    {
        private readonly string _constr;

        public RegisterRepository(IConfiguration configuration)
        {
            _constr = configuration.GetConnectionString("getconn");
            if (string.IsNullOrEmpty(_constr))
            {
                throw new System.Exception("Connection string 'getconn' not found in appsettings.json");
            }
        }

        private IDbConnection GetConnection() => new SqlConnection(_constr);

        public async Task<IEnumerable<Register>> GetAllRegistersAsync()
        {
            using (var connection = GetConnection())
            {
                var query = "SELECT * FROM Register"; // ✅ ensure table exists
                return await connection.QueryAsync<Register>(query);
            }
        }
    }
}
