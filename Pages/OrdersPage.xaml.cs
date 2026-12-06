using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using UP._02._01.Helpers;
using UP._02._01.Models;
using UP._02._01.Windows;

namespace UP._02._01.Pages
{
    /// <summary>
    /// Interaction logic for OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private bool _isEditWindowOpen = false;

        public OrdersPage()
        {
            InitializeComponent();
            ImgTopLogo.Source = ImageHelper.LoadLogo();
            TxtUserDisplayName.Text = AppSession.DisplayName;

            if (AppSession.IsAdmin)
            {
                if (PanelAction != null)
                {
                    PanelAction.Visibility = Visibility.Visible;
                }
            }
            else
            {
                if (PanelAction != null)
                {
                    PanelAction.Visibility = Visibility.Collapsed;
                }
            }

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    List<Order> orders = context.Order
                        .Include(o => o.Status)
                        .Include(o => o.PickupPoint)
                        .Include(o => o.Client)
                        .Include(o => o.OrderProduct)
                        .ThenInclude(op => op.ProductArticleNavigation)
                        .OrderByDescending(o => o.OrderID)
                        .ToList();

                    if (LvOrders != null)
                    {
                        LvOrders.ItemsSource = orders;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки заказов: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка возврата в каталог: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!AppSession.IsAdmin)
                {
                    return;
                }

                if (_isEditWindowOpen)
                {
                    return;
                }

                _isEditWindowOpen = true;
                OrderEditWindow editWindow = new OrderEditWindow(null);
                bool? result = editWindow.ShowDialog();
                if (result == true)
                {
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка открытия окна добавления заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void LvOrders_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                if (LvOrders == null)
                {
                    return;
                }

                if (!AppSession.IsAdmin)
                {
                    return;
                }

                if (LvOrders.SelectedItem is Order selectedOrder)
                {
                    if (_isEditWindowOpen)
                    {
                        return;
                    }

                    _isEditWindowOpen = true;
                    OrderEditWindow editWindow = new OrderEditWindow(selectedOrder);
                    bool? result = editWindow.ShowDialog();
                    if (result == true)
                    {
                        LoadOrders();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка открытия окна редактирования заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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
                AppSession.CurrentUser = null;
                NavigationService.Navigate(new LoginPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при выходе: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
