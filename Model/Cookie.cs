using System;

namespace VeterinarianManagement.Model
{
    public static class Cookie
    {
        private static int userId = -1;
        private static string role = string.Empty;

        public static int UserId
        {
            set { userId = value; }
            get { return userId; }
        }

        public static string Role
        {
            set { role = value; }
            get { return role; }
        }

        public static void ClearCookie()
        {
            userId = -1;
            role = string.Empty;
        }
    }
}
