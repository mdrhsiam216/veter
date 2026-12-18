using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class Users
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public int AddUser(User u)
        {
            if (NameExists(u.Name, 0))
                throw new InvalidOperationException("A user with this name already exists.");

            SqlCommand cmd = sda.GetQuery(
                @"INSERT INTO Users (Name, Password, SecurityAnswer, Email, Phone, Role)
                  VALUES (@name, @password, @securityAnswer, @email, @phone, @role);
                  SELECT CAST(SCOPE_IDENTITY() AS INT);");
            cmd.Parameters.AddWithValue("@name", u.Name);
            cmd.Parameters.AddWithValue("@password", u.Password ?? string.Empty);
            cmd.Parameters.AddWithValue("@securityAnswer", (object)u.SecurityAnswer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object)u.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@phone", (object)u.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@role", NormalizeRole(u.Role));
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            object result = cmd.ExecuteScalar();
            cmd.Connection.Close();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public void UpdateUser(User u)
        {
            if (NameExists(u.Name, u.UserId))
                throw new InvalidOperationException("A user with this name already exists.");

            User existing = GetUserById(u.UserId);
            if (existing == null)
                throw new InvalidOperationException("User not found.");

            string passwordToStore = string.IsNullOrEmpty(u.Password) ? existing.Password : u.Password;
            string answerToStore = string.IsNullOrWhiteSpace(u.SecurityAnswer)
                ? existing.SecurityAnswer
                : u.SecurityAnswer;

            SqlCommand cmd = sda.GetQuery(
                @"UPDATE Users SET Name=@name, Password=@password, SecurityAnswer=@securityAnswer,
                  Email=@email, Phone=@phone, Role=@role WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", u.UserId);
            cmd.Parameters.AddWithValue("@name", u.Name);
            cmd.Parameters.AddWithValue("@password", passwordToStore ?? string.Empty);
            cmd.Parameters.AddWithValue("@securityAnswer", (object)answerToStore ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object)u.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@phone", (object)u.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@role", NormalizeRole(u.Role));
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteUser(int userId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Users WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public User GetUserById(int userId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Users WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.CommandType = CommandType.Text;
            List<User> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public User GetUserByName(string name)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Users WHERE Name=@name;");
            cmd.Parameters.AddWithValue("@name", name ?? string.Empty);
            cmd.CommandType = CommandType.Text;
            List<User> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public List<User> GetAllUsers()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Users;");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<User> GetUsersByRole(string role)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Users WHERE LOWER(Role)=LOWER(@role);");
            cmd.Parameters.AddWithValue("@role", NormalizeRole(role));
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public void ResetPassword(int userId, string newPassword)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Users SET Password=@password WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@password", newPassword ?? string.Empty);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public bool VerifySecurityAnswer(string name, string securityAnswer)
        {
            User user = GetUserByName(name);
            if (user == null)
                return false;
            return string.Equals(
                (user.SecurityAnswer ?? string.Empty).Trim(),
                (securityAnswer ?? string.Empty).Trim(),
                StringComparison.OrdinalIgnoreCase);
        }

        public bool NameExists(string name, int excludeUserId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT COUNT(*) FROM Users WHERE LOWER(Name)=LOWER(@name) AND Id<>@id;");
            cmd.Parameters.AddWithValue("@name", name ?? string.Empty);
            cmd.Parameters.AddWithValue("@id", excludeUserId);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            cmd.Connection.Close();
            return count > 0;
        }

        private List<User> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<User> userList = new List<User>();

            using (reader)
            {
                while (reader.Read())
                {
                    string role = reader.IsDBNull(6) ? "" : reader.GetString(6);
                    User u = CreateUserByRole(role);
                    u.UserId = reader.GetInt32(0);
                    u.Name = reader.IsDBNull(1) ? "" : reader.GetString(1);
                    u.Password = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    u.SecurityAnswer = reader.IsDBNull(3) ? "" : reader.GetString(3);
                    u.Email = reader.IsDBNull(4) ? "" : reader.GetString(4);
                    u.Phone = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    u.Role = role;
                    userList.Add(u);
                }
                reader.Close();
            }
            cmd.Connection.Close();
            return userList;
        }

        public static string NormalizeRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return "PetOwner";
            switch (role.Trim().ToLowerInvariant().Replace(" ", ""))
            {
                case "admin": return "Admin";
                case "veterinarian": return "Veterinarian";
                case "receptionist": return "Receptionist";
                case "petowner": return "PetOwner";
                default: return role.Trim();
            }
        }

        private static User CreateUserByRole(string role)
        {
            switch (NormalizeRole(role))
            {
                case "Admin": return new Admin();
                case "Veterinarian": return new Veterinarian();
                case "Receptionist": return new Receptionist();
                default: return new PetOwner();
            }
        }
    }
}