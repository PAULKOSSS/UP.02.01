using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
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
            LoadUserData();
            LoadOrders();
        }

        private void LoadUserData()
        {
            if (TxtUserInfo != null)
            {
                TxtUserInfo.Text = SessionManager.FullName + " (" + SessionManager.RoleName + ")";
            }
            if (BorderManagement != null)
            {
                if (SessionManager.IsAdmin)
                {
                    BorderManagement.Visibility = Visibility.Visible;
                }
                else
                {
                    BorderManagement.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void LoadOrders()
        {
            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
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
                    if (TxtCountStatus != null)
                    {
                        TxtCountStatus.Text = "Всего заказов: " + orders.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке заказов из базы данных:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = this.NavigationService;
            if (nav != null)
            {
                nav.Navigate(new ProductsPage());
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionManager.Clear();
            MessageBox.Show("Выход из системы выполнен.", "Выход", MessageBoxButton.OK, MessageBoxImage.Information);
            
            NavigationService nav = this.NavigationService;
            if (nav != null)
            {
                nav.Navigate(new LoginPage());
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                return;
            }

            if (_isEditWindowOpen)
            {
                return;
            }

            _isEditWindowOpen = true;
            try
            {
                OrderEditWindow editWindow = new OrderEditWindow();
                editWindow.Owner = Window.GetWindow(this);
                if (editWindow.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void BtnEditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                return;
            }

            if (_isEditWindowOpen)
            {
                return;
            }

            if (!(LvOrders.SelectedItem is Order selectedOrder))
            {
                MessageBox.Show("Выберите заказ для редактирования.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _isEditWindowOpen = true;
            try
            {
                OrderEditWindow editWindow = new OrderEditWindow(selectedOrder.OrderID);
                editWindow.Owner = Window.GetWindow(this);
                if (editWindow.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void LvOrders_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                return;
            }

            if (LvOrders.SelectedItem is Order selectedOrder)
            {
                BtnEditOrder_Click(sender, e);
            }
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                return;
            }

            if (!(LvOrders.SelectedItem is Order selectedOrder))
            {
                MessageBox.Show("Выберите заказ для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                MessageBoxResult confirmResult = MessageBox.Show("Вы действительно хотите удалить заказ №" + selectedOrder.OrderID + "?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirmResult != MessageBoxResult.Yes)
                {
                    return;
                }

                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    Order? order = context.Order
                        .Include(o => o.OrderProduct)
                        .FirstOrDefault(o => o.OrderID == selectedOrder.OrderID);

                    if (order != null)
                    {
                        if (order.OrderProduct != null)
                        {
                            context.OrderProduct.RemoveRange(order.OrderProduct);
                        }
                        context.Order.Remove(order);
                        context.SaveChanges();

                        MessageBox.Show("Заказ успешно удален.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadOrders();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении заказа:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
