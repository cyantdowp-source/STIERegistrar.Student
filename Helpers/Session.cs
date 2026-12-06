using MongoDB.Bson;
using STIERegistrar.Models;

namespace STIERegistrar.Helpers
{

    public static class Session
    {
        public static User CurrentUser { get; private set; }

        public static Student CurrentStudent { get; set; }

        public static bool IsLoggedIn { get { return CurrentUser != null; } }
        public static string Role { get { return CurrentUser?.Role; } }
        public static string UserName { get { return CurrentUser?.FullName; } }
        public static ObjectId UserId { get { return CurrentUser?.Id ?? ObjectId.Empty; } }

        public static bool IsStudent { get { return Role == "Student"; } }
        public static bool IsRegistrar { get { return Role == "Registrar"; } }
        public static bool IsAdmin { get { return Role == "Admin"; } }
        public static bool IsRegistrarOrAdmin { get { return IsRegistrar || IsAdmin; } }

        public static void Login(User user)
        {
            CurrentUser = user;
            CurrentStudent = null;
        }

        public static void Logout()
        {
            CurrentUser = null;
            CurrentStudent = null;
        }
    }
}