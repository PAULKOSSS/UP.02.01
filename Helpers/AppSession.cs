using System;
using UP._02._01.Models;

namespace UP._02._01.Helpers
{
    public static class AppSession
    {
        public static User? CurrentUser { get; set; }

        public static string DisplayName
        {
            get
            {
                if (CurrentUser == null)
                {
                    return "Гость";
                }

                string fullName = $"{CurrentUser.UserSurname} {CurrentUser.UserName} {CurrentUser.UserPatronymic}".Trim();
                if (string.IsNullOrWhiteSpace(fullName))
                {
                    return CurrentUser.UserLogin;
                }

                return fullName;
            }
        }

        public static bool IsGuest
        {
            get
            {
                if (CurrentUser == null)
                {
                    return true;
                }

                if (CurrentUser.Role?.RoleName == "Гость")
                {
                    return true;
                }

                return false;
            }
        }

        public static bool IsAuthorizedClient
        {
            get
            {
                if (CurrentUser == null)
                {
                    return false;
                }

                return CurrentUser.Role?.RoleName == "Авторизированный клиент";
            }
        }

        public static bool IsManager
        {
            get
            {
                if (CurrentUser == null)
                {
                    return false;
                }

                return CurrentUser.Role?.RoleName == "Менеджер";
            }
        }

        public static bool IsAdmin
        {
            get
            {
                if (CurrentUser == null)
                {
                    return false;
                }

                return CurrentUser.Role?.RoleName == "Администратор";
            }
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
