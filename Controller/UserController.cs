using System.Collections.Generic;
using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class UserController
    {
        public int AddUser(User u)
        {
            Users users = new Users();
            return users.AddUser(u);
        }

        public void UpdateUser(User u)
        {
            Users users = new Users();
            users.UpdateUser(u);
        }

        public void DeleteUser(int userId)
        {
            Users users = new Users();
            users.DeleteUser(userId);
        }

        public User GetUserById(int userId)
        {
            Users users = new Users();
            return users.GetUserById(userId);
        }

        public User GetUserByName(string name)
        {
            Users users = new Users();
            return users.GetUserByName(name);
        }

        public bool NameExists(string name, int excludeUserId)
        {
            Users users = new Users();
            return users.NameExists(name, excludeUserId);
        }

        public List<User> GetAllUsers()
        {
            Users users = new Users();
            return users.GetAllUsers();
        }

        public List<User> GetUsersByRole(string role)
        {
            Users users = new Users();
            return users.GetUsersByRole(role);
        }

        public void ResetPassword(int userId, string newPassword)
        {
            Users users = new Users();
            users.ResetPassword(userId, newPassword);
        }

        public bool VerifySecurityAnswer(string name, string securityAnswer)
        {
            Users users = new Users();
            return users.VerifySecurityAnswer(name, securityAnswer);
        }
    }
}
