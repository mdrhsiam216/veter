using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace VeterinarianManagement.Model
{
    public class Pets
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void Add(Pet p)
        {
            SqlCommand cmd = sda.GetQuery(
                "INSERT INTO Pets (Name, PetType, Breed, Age, Gender, OwnerId) VALUES (@name, @petType, @breed, @age, @gender, @ownerId);");
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@petType", (object)p.PetType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@breed", (object)p.Breed ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@age", p.Age);
            cmd.Parameters.AddWithValue("@gender", (object)p.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ownerId", p.OwnerId);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Update(Pet p)
        {
            SqlCommand cmd = sda.GetQuery(
                "UPDATE Pets SET Name=@name, PetType=@petType, Breed=@breed, Age=@age, Gender=@gender, OwnerId=@ownerId WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.AddWithValue("@petType", (object)p.PetType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@breed", (object)p.Breed ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@age", p.Age);
            cmd.Parameters.AddWithValue("@gender", (object)p.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ownerId", p.OwnerId);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void Delete(int id)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Pets WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public Pet GetById(int id)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Pets WHERE Id=@id;");
            cmd.Parameters.AddWithValue("@id", id);
            cmd.CommandType = CommandType.Text;
            List<Pet> list = GetData(cmd);
            return list.Count > 0 ? list[0] : null;
        }

        public List<Pet> GetByOwnerId(int ownerId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Pets WHERE OwnerId=@ownerId;");
            cmd.Parameters.AddWithValue("@ownerId", ownerId);
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Pet> GetAll()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Pets;");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Pet> SearchByNameOrId(string keyword)
        {
            SqlCommand cmd = sda.GetQuery(
                "SELECT * FROM Pets WHERE Name LIKE @keyword OR CAST(Id AS NVARCHAR(20)) LIKE @keyword;");
            cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        private List<Pet> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Pet> list = new List<Pet>();

            using (reader)
            {
                while (reader.Read())
                {
                    Pet p = new Pet();
                    p.Id = reader.GetInt32(0);
                    p.Name = reader.IsDBNull(1) ? "" : reader.GetString(1);
                    p.PetType = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    p.Breed = reader.IsDBNull(3) ? "" : reader.GetString(3);
                    p.Age = reader.IsDBNull(4) ? 0 : reader.GetInt32(4);
                    p.Gender = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    p.OwnerId = reader.GetInt32(6);
                    list.Add(p);
                }
                reader.Close();
            }
            cmd.Connection.Close();
            return list;
        }
    }
}