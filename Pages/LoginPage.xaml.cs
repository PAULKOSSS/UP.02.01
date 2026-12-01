using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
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
            ImgLogo.Source = ImageHelper.LoadLogo();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = TxtLogin.Text.Trim();
                string password = TxtPassword.Password.Trim();

                if (string.IsNullOrEmpty(login))
                {
                    MessageBox.Show(
                        "Введите логин!",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show(
                        "Введите пароль!",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    User? user = context.User
                        .Include(u => u.Role)
                        .FirstOrDefault(u => u.UserLogin == login && u.UserPassword == password);

                    if (user == null)
                    {
                        MessageBox.Show(
                            "Неверный логин или пароль!",
                            "Ошибка авторизации",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    AppSession.CurrentUser = user;
                }

                MessageBox.Show(
                    $"Добро пожаловать, {AppSession.DisplayName}!",
                    "Авторизация успешна",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при авторизации: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AppSession.CurrentUser = null;

                MessageBox.Show(
                    "Вход выполнен в гостевом режиме.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
