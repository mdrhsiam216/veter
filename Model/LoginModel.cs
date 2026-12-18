using System;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class LoginModel
    {
        public static bool login(string name, string password)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password))
                return false;

            SqlDbDataAccess sda = new SqlDbDataAccess();
            SqlCommand cmd = sda.GetQuery("SELECT Id, Role FROM Users WHERE Name=@name AND Password=@password");
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@password", password);
            cmd.CommandType = CommandType.Text;

            try
            {
                cmd.Connection.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string role = reader.GetString(1).ToLower();

                        if (role == "admin" || role == "veterinarian" || role == "receptionist" || role == "petowner")
                        {
                            Cookie.UserId = id;
                            Cookie.Role = role;
                            return true;
                        }
                    }
                }
            }
            finally
            {
                if (cmd.Connection.State == ConnectionState.Open)
                    cmd.Connection.Close();
            }

            return false;
        }

        public static bool logout()
        {
            Cookie.UserId = -1;
            Cookie.Role = string.Empty;
            return true;
        }

        public static string GetUserName(int userId)
        {
            SqlDbDataAccess sda = new SqlDbDataAccess();
            SqlCommand cmd = sda.GetQuery("SELECT Name FROM Users WHERE Id=@id");
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            object nameObj = cmd.ExecuteScalar();
            cmd.Connection.Close();
            return nameObj == null ? string.Empty : nameObj.ToString();
        }
    }
}