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

                string surname = CurrentUser.UserSurname ?? string.Empty;
                string name = CurrentUser.UserName ?? string.Empty;
                string patronymic = CurrentUser.UserPatronymic ?? string.Empty;
                string fullName = $"{surname} {name} {patronymic}".Trim();

                if (string.IsNullOrEmpty(fullName))
                {
                    return CurrentUser.UserLogin ?? "Пользователь";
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

                return false;
            }
        }

        public static bool IsClient
        {
            get
            {
                if (CurrentUser == null)
                {
                    return false;
                }

                if (CurrentUser.Role == null)
                {
                    return false;
                }

                return CurrentUser.Role.RoleName == "Авторизированный клиент";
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

                if (CurrentUser.Role == null)
                {
                    return false;
                }

                return CurrentUser.Role.RoleName == "Менеджер";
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

                if (CurrentUser.Role == null)
                {
                    return false;
                }

                return CurrentUser.Role.RoleName == "Администратор";
            }
        }
    }
}
