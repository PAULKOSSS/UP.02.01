using System;
using UP._02._01.Models;

namespace UP._02._01.Helpers
{
    public static class SessionManager
    {
        public static User? CurrentUser { get; set; }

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

        public static string RoleName
        {
            get
            {
                if (CurrentUser == null)
                {
                    return "Гость";
                }
                if (CurrentUser.Role == null)
                {
                    return "Клиент";
                }
                return CurrentUser.Role.RoleName;
            }
        }

        public static string FullName
        {
            get
            {
                if (CurrentUser == null)
                {
                    return "Гость";
                }
                string surname = CurrentUser.UserSurname;
                if (surname == null)
                {
                    surname = string.Empty;
                }
                string name = CurrentUser.UserName;
                if (name == null)
                {
                    name = string.Empty;
                }
                string patronymic = CurrentUser.UserPatronymic;
                if (patronymic == null)
                {
                    patronymic = string.Empty;
                }
                string fullName = surname + " " + name + " " + patronymic;
                return fullName.Trim();
            }
        }

        public static bool IsManagerOrAdmin
        {
            get
            {
                string r = RoleName;
                if (r == "Менеджер")
                {
                    return true;
                }
                if (r == "Manager")
                {
                    return true;
                }
                if (r == "Администратор")
                {
                    return true;
                }
                if (r == "Admin")
                {
                    return true;
                }
                return false;
            }
        }

        public static bool IsAdmin
        {
            get
            {
                string r = RoleName;
                if (r == "Администратор")
                {
                    return true;
                }
                if (r == "Admin")
                {
                    return true;
                }
                return false;
            }
        }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}
