using VeterinarianManagement.Model;

namespace VeterinarianManagement.Controller
{
    public class LoginController
    {
        public bool Login(string name, string password)
        {
            return LoginModel.login(name, password);
        }

        public bool Logout()
        {
            return LoginModel.logout();
        }

        public string GetUserName(int userId)
        {
            return LoginModel.GetUserName(userId);
        }
    }
}