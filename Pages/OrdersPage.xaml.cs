using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using UP._02._01.Helpers;
using UP._02._01.Models;
using UP._02._01.Windows;

namespace UP._02._01.Pages
{
    /// <summary>Страница управления заказами.</summary>
    public partial class OrdersPage : Page
    {
        private bool _isEditWindowOpen = false;

        public OrdersPage()
        {
            InitializeComponent();
            ImgLogo.Source = ImageHelper.GetLogoImage();
            TxtUserDisplayName.Text = AppSession.DisplayName;
            SetupRoleVisibility();
            LoadOrders();
        }

        private void SetupRoleVisibility()
        {
            if (AppSession.IsAdmin)
            {
                if (BorderControlPanel != null)
                {
                    BorderControlPanel.Visibility = Visibility.Visible;
                }

                if (BtnAddOrder != null)
                {
                    BtnAddOrder.Visibility = Visibility.Visible;
                }
            }
            else
            {
                if (BorderControlPanel != null)
                {
                    BorderControlPanel.Visibility = Visibility.Collapsed;
                }

                if (BtnAddOrder != null)
                {
                    BtnAddOrder.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void LoadOrders()
        {
            if (LvOrders == null)
            {
                return;
            }

            try
            {
                using (var context = new ToyStore_KosarikovContext())
                {
                    var orders = context.Order
                        .Include(o => o.Status)
                        .Include(o => o.PickupPoint)
                        .Include(o => o.Client)
                        .Include(o => o.OrderProduct)
                            .ThenInclude(op => op.ProductArticleNavigation)
                        .ToList();

                    LvOrders.ItemsSource = orders;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService?.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка возврата в каталог: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!AppSession.IsAdmin)
            {
                return;
            }

            if (_isEditWindowOpen)
            {
                return;
            }

            try
            {
                _isEditWindowOpen = true;
                OrderEditWindow window = new OrderEditWindow(null);
                bool? result = window.ShowDialog();
                if (result == true)
                {
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна добавления заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void LvOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!AppSession.IsAdmin)
            {
                return;
            }

            if (LvOrders == null)
            {
                return;
            }

            if (LvOrders.SelectedItem is not Order selectedOrder)
            {
                return;
            }

            OpenEditWindow(selectedOrder);
        }

        private void OpenEditWindow(Order order)
        {
            if (_isEditWindowOpen)
            {
                return;
            }

            try
            {
                _isEditWindowOpen = true;
                OrderEditWindow window = new OrderEditWindow(order);
                bool? result = window.ShowDialog();
                if (result == true)
                {
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна редактирования заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AppSession.Logout();
                NavigationService?.Navigate(new LoginPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выхода из системы: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
