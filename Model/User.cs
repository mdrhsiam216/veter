using System;

namespace VeterinarianManagement.Model
{
    public abstract class User
    {
        private int userId;
        private string name;
        private string email;
        private string phone;
        private string password;
        private string securityAnswer;
        private string role;

        public User()
        {
        }

        public User(int userId, string name, string email, string phone, string password, string securityAnswer, string role)
        {
            UserId = userId;
            Name = name;
            Email = email;
            Phone = phone;
            Password = password;
            SecurityAnswer = securityAnswer;
            Role = role;
        }

        public int UserId
        {
            get { return userId; }
            set { userId = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public string SecurityAnswer
        {
            get { return securityAnswer; }
            set { securityAnswer = value; }
        }

        public string Role
        {
            get { return role; }
            set { role = value; }
        }

        public abstract string GetDashboardTitle();

        public virtual void ShowDashboard()
        {
            // Views will open the correct form later
        }
    }
}