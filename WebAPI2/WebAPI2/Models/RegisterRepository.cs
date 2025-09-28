using System.Data;
using Microsoft.Data.SqlClient;
using WEBAPI2.Models;
namespace WEBAPI2.Models
{
    public class RegisterRepository
    {
        string Constr;
        public RegisterRepository(IConfiguration configuration)
        {
            Constr = configuration.GetConnectionString("getconn");
        }
        public void AddRecord(Register obj)
        {
            SqlConnection con = new SqlConnection(Constr);
            SqlCommand com = new SqlCommand("sp_add", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Eid", obj.Eid);
            com.Parameters.AddWithValue("@EName",obj.Ename);
            com.Parameters.AddWithValue("@Email",obj.Email);
            com.Parameters.AddWithValue("@City",obj.city);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }
    }
}
