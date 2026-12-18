using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class SqlDbDataAccess
    {
        private const string connectionString = @"Data Source=.\SQLEXPRESS; Initial Catalog=veterinary; Trusted_Connection=True";

        public SqlCommand GetQuery(string query)
        {
            var connection = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query);
            cmd.Connection = connection;
            return cmd;
        }
    }
}