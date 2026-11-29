using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using UP._02._01.Helpers;
using UP._02._01.Models;

namespace UP._02._01.Windows
{
    /// <summary>
    /// Interaction logic for OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private int? _orderId;
        private Order? _currentOrder;
        private List<OrderProduct> _orderItems = new List<OrderProduct>();
        private List<Product> _allProducts = new List<Product>();

        public OrderEditWindow(int? orderId = null)
        {
            InitializeComponent();
            _orderId = orderId;
            LoadComboBoxes();
            InitMode();
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    CmbStatus.ItemsSource = context.OrderStatus.OrderBy(s => s.StatusName).ToList();
                    CmbStatus.DisplayMemberPath = "StatusName";
                    CmbStatus.SelectedValuePath = "StatusID";

                    CmbPickupPoint.ItemsSource = context.PickupPoint.OrderBy(p => p.Address).ToList();
                    CmbPickupPoint.DisplayMemberPath = "FullAddress";
                    CmbPickupPoint.SelectedValuePath = "PointID";

                    CmbClient.ItemsSource = context.User
                        .Include(u => u.Role)
                        .Where(u => u.Role != null && (u.Role.RoleName == "Клиент" || u.Role.RoleName == "Client"))
                        .OrderBy(u => u.UserSurname)
                        .ToList();
                    CmbClient.DisplayMemberPath = "UserSurname";

                    _allProducts = context.Product.OrderBy(p => p.ProductName).ToList();
                    CmbProduct.ItemsSource = _allProducts;
                    CmbProduct.DisplayMemberPath = "ProductName";
                    CmbProduct.SelectedValuePath = "ProductArticle";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке справочников:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitMode()
        {
            try
            {
                if (_orderId == null)
                {
                    Title = "Добавление заказа — ООО «ВелосипедДрайв»";
                    if (TxtWindowTitle != null)
                    {
                        TxtWindowTitle.Text = "Добавление нового заказа";
                    }
                    if (StackPanelOrderId != null)
                    {
                        StackPanelOrderId.Visibility = Visibility.Collapsed;
                    }
                    if (BtnDelete != null)
                    {
                        BtnDelete.Visibility = Visibility.Collapsed;
                    }

                    _currentOrder = new Order();
                    _currentOrder.OrderDate = DateOnly.FromDateTime(DateTime.Now);
                    _currentOrder.OrderDeliveryDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3));

                    DpOrderDate.SelectedDate = DateTime.Now;
                    DpDeliveryDate.SelectedDate = DateTime.Now.AddDays(3);

                    try
                    {
                        using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                        {
                            int maxReceiveCode = 900;
                            if (context.Order.Any())
                            {
                                maxReceiveCode = context.Order.Max(o => o.OrderReceiveCode);
                            }
                            TxtReceiveCode.Text = (maxReceiveCode + 1).ToString();
                        }
                    }
                    catch (Exception)
                    {
                        TxtReceiveCode.Text = "901";
                    }

                    _orderItems = new List<OrderProduct>();
                }
                else
                {
                    Title = "Редактирование заказа — ООО «ВелосипедДрайв»";
                    if (TxtWindowTitle != null)
                    {
                        TxtWindowTitle.Text = "Редактирование заказа №" + _orderId.Value;
                    }
                    if (StackPanelOrderId != null)
                    {
                        StackPanelOrderId.Visibility = Visibility.Visible;
                    }
                    if (BtnDelete != null)
                    {
                        BtnDelete.Visibility = Visibility.Visible;
                    }

                    using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                    {
                        _currentOrder = context.Order
                            .Include(o => o.OrderProduct)
                                .ThenInclude(op => op.ProductArticleNavigation)
                            .FirstOrDefault(o => o.OrderID == _orderId.Value);
                    }

                    if (_currentOrder == null)
                    {
                        MessageBox.Show("Заказ не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        Close();
                        return;
                    }

                    TxtOrderId.Text = _currentOrder.OrderID.ToString();
                    CmbStatus.SelectedValue = _currentOrder.StatusID;
                    CmbPickupPoint.SelectedValue = _currentOrder.PickupPointID;
                    CmbClient.SelectedValue = _currentOrder.ClientID;

                    DpOrderDate.SelectedDate = _currentOrder.OrderDate.ToDateTime(TimeOnly.MinValue);
                    DpDeliveryDate.SelectedDate = _currentOrder.OrderDeliveryDate.ToDateTime(TimeOnly.MinValue);
                    TxtReceiveCode.Text = _currentOrder.OrderReceiveCode.ToString();

                    _orderItems = new List<OrderProduct>();
                    if (_currentOrder.OrderProduct != null)
                    {
                        foreach (var op in _currentOrder.OrderProduct)
                        {
                            _orderItems.Add(new OrderProduct
                            {
                                OrderID = op.OrderID,
                                ProductArticle = op.ProductArticle,
                                ProductCount = op.ProductCount,
                                ProductArticleNavigation = op.ProductArticleNavigation
                            });
                        }
                    }
                }

                if (LvOrderItems != null)
                {
                    LvOrderItems.ItemsSource = _orderItems;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при инициализации окна заказа:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddPosition_Click(object sender, RoutedEventArgs e)
        {
            if (!(CmbProduct.SelectedItem is Product selectedProduct))
            {
                MessageBox.Show("Выберите товар для добавления в заказ.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string countText = TxtProductCount.Text;
            if (countText != null)
            {
                countText = countText.Trim();
            }
            else
            {
                countText = "1";
            }

            if (!int.TryParse(countText, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество товара (целое число > 0).", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderProduct? existing = _orderItems.FirstOrDefault(op => op.ProductArticle == selectedProduct.ProductArticle);
            if (existing != null)
            {
                existing.ProductCount += count;
            }
            else
            {
                _orderItems.Add(new OrderProduct
                {
                    ProductArticle = selectedProduct.ProductArticle,
                    ProductCount = count,
                    ProductArticleNavigation = selectedProduct
                });
            }

            LvOrderItems.ItemsSource = null;
            LvOrderItems.ItemsSource = _orderItems;
            TxtProductCount.Text = "1";
        }

        private void BtnRemovePosition_Click(object sender, RoutedEventArgs e)
        {
            if (!(LvOrderItems.SelectedItem is OrderProduct selectedItem))
            {
                MessageBox.Show("Выберите позицию в списке для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _orderItems.Remove(selectedItem);
            LvOrderItems.ItemsSource = null;
            LvOrderItems.ItemsSource = _orderItems;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CmbStatus.SelectedValue == null)
            {
                MessageBox.Show("Выберите статус заказа!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbPickupPoint.SelectedValue == null)
            {
                MessageBox.Show("Выберите пункт выдачи заказа!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_orderItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в состав заказа!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DpOrderDate.SelectedDate == null || DpDeliveryDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату заказа и дату доставки!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime orderDateDt = DpOrderDate.SelectedDate.Value;
            DateTime deliveryDateDt = DpDeliveryDate.SelectedDate.Value;

            DateOnly orderDate = DateOnly.FromDateTime(orderDateDt);
            DateOnly deliveryDate = DateOnly.FromDateTime(deliveryDateDt);

            if (deliveryDate < orderDate)
            {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string receiveCodeText = TxtReceiveCode.Text;
            if (receiveCodeText != null)
            {
                receiveCodeText = receiveCodeText.Trim();
            }
            else
            {
                receiveCodeText = string.Empty;
            }

            if (!int.TryParse(receiveCodeText, out int receiveCode) || receiveCode <= 0)
            {
                MessageBox.Show("Введите корректный числовой код получения (целое число > 0).", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    int statusId = (int)CmbStatus.SelectedValue;
                    int pickupPointId = (int)CmbPickupPoint.SelectedValue;
                    int? clientId = null;
                    if (CmbClient.SelectedValue is int cId)
                    {
                        clientId = cId;
                    }

                    if (_orderId == null)
                    {
                        int newOrderId = 1;
                        if (context.Order.Any())
                        {
                            newOrderId = context.Order.Max(o => o.OrderID) + 1;
                        }

                        Order newOrder = new Order
                        {
                            OrderID = newOrderId,
                            OrderDate = orderDate,
                            OrderDeliveryDate = deliveryDate,
                            PickupPointID = pickupPointId,
                            ClientID = clientId,
                            OrderReceiveCode = receiveCode,
                            StatusID = statusId
                        };

                        context.Order.Add(newOrder);

                        foreach (var item in _orderItems)
                        {
                            context.OrderProduct.Add(new OrderProduct
                            {
                                OrderID = newOrderId,
                                ProductArticle = item.ProductArticle,
                                ProductCount = item.ProductCount
                            });
                        }

                        context.SaveChanges();
                        MessageBox.Show("Заказ успешно создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        Order? dbOrder = context.Order
                            .Include(o => o.OrderProduct)
                            .FirstOrDefault(o => o.OrderID == _orderId.Value);

                        if (dbOrder == null)
                        {
                            MessageBox.Show("Заказ не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        dbOrder.StatusID = statusId;
                        dbOrder.PickupPointID = pickupPointId;
                        dbOrder.ClientID = clientId;
                        dbOrder.OrderDate = orderDate;
                        dbOrder.OrderDeliveryDate = deliveryDate;
                        dbOrder.OrderReceiveCode = receiveCode;

                        if (dbOrder.OrderProduct != null)
                        {
                            context.OrderProduct.RemoveRange(dbOrder.OrderProduct);
                        }

                        foreach (var item in _orderItems)
                        {
                            context.OrderProduct.Add(new OrderProduct
                            {
                                OrderID = dbOrder.OrderID,
                                ProductArticle = item.ProductArticle,
                                ProductCount = item.ProductCount
                            });
                        }

                        context.SaveChanges();
                        MessageBox.Show("Изменения заказа успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении заказа:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_orderId == null)
            {
                return;
            }

            try
            {
                MessageBoxResult confirmResult = MessageBox.Show("Вы действительно хотите удалить заказ №" + _orderId.Value + "?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirmResult != MessageBoxResult.Yes)
                {
                    return;
                }

                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    Order? order = context.Order
                        .Include(o => o.OrderProduct)
                        .FirstOrDefault(o => o.OrderID == _orderId.Value);

                    if (order != null)
                    {
                        if (order.OrderProduct != null)
                        {
                            context.OrderProduct.RemoveRange(order.OrderProduct);
                        }
                        context.Order.Remove(order);
                        context.SaveChanges();

                        MessageBox.Show("Заказ успешно удален.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении заказа:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
