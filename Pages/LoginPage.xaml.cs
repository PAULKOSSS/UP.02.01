using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.EntityFrameworkCore;
using UP._02._01.Helpers;
using UP._02._01.Models;

namespace UP._02._01.Pages
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text;
            if (login != null)
            {
                login = login.Trim();
            }
            else
            {
                login = string.Empty;
            }

            string password = TxtPassword.Password;
            if (password != null)
            {
                password = password.Trim();
            }
            else
            {
                password = string.Empty;
            }

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    User? user = context.User
                        .Include(u => u.Role)
                        .FirstOrDefault(u => u.UserLogin == login && u.UserPassword == password);

                    if (user == null)
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    SessionManager.CurrentUser = user;
                    MessageBox.Show("Добро пожаловать, " + SessionManager.FullName + " (" + SessionManager.RoleName + ")!", "Успешная авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    NavigationService nav = this.NavigationService;
                    if (nav != null)
                    {
                        nav.Navigate(new ProductsPage());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при подключении к базе данных:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            SessionManager.Clear();
            MessageBox.Show("Вход выполнен в режиме гостя.", "Гостевой режим", MessageBoxButton.OK, MessageBoxImage.Information);
            
            NavigationService nav = this.NavigationService;
            if (nav != null)
            {
                nav.Navigate(new ProductsPage());
            }
        }
    }
}
