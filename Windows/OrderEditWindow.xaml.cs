using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using UP._02._01.Helpers;
using UP._02._01.Models;

namespace UP._02._01.Windows
{
    /// <summary>Окно добавления и редактирования заказа.</summary>
    public partial class OrderEditWindow : Window
    {
        private Order? _order;
        private bool _isEditMode = false;
        private ObservableCollection<OrderProduct> _orderProducts = new ObservableCollection<OrderProduct>();

        public OrderEditWindow(Order? order)
        {
            InitializeComponent();
            Icon = ImageHelper.LoadWindowIcon();

            _order = order;
            _isEditMode = (_order != null);

            LoadReferenceData();

            if (_isEditMode)
            {
                if (TxtTitle != null)
                {
                    TxtTitle.Text = $"Редактирование заказа №{_order?.OrderID}";
                }
                if (PanelOrderId != null)
                {
                    PanelOrderId.Visibility = Visibility.Visible;
                }
                if (TxtOrderId != null)
                {
                    TxtOrderId.Text = _order?.OrderID.ToString();
                }
                if (BtnDelete != null)
                {
                    BtnDelete.Visibility = Visibility.Visible;
                }

                LoadOrderData();
            }
            else
            {
                if (TxtTitle != null)
                {
                    TxtTitle.Text = "Добавление нового заказа";
                }
                if (PanelOrderId != null)
                {
                    PanelOrderId.Visibility = Visibility.Collapsed;
                }
                if (BtnDelete != null)
                {
                    BtnDelete.Visibility = Visibility.Collapsed;
                }

                InitializeNewOrderDefaults();
            }

            if (LvOrderItems != null)
            {
                LvOrderItems.ItemsSource = _orderProducts;
            }
        }

        private void LoadReferenceData()
        {
            try
            {
                using (var context = new ToyStore_KosarikovContext())
                {
                    if (CbStatus != null)
                    {
                        CbStatus.ItemsSource = context.OrderStatus.ToList();
                        CbStatus.DisplayMemberPath = "StatusName";
                        CbStatus.SelectedValuePath = "StatusID";
                    }

                    if (CbPickupPoint != null)
                    {
                        CbPickupPoint.ItemsSource = context.PickupPoint.ToList();
                        CbPickupPoint.DisplayMemberPath = "FullAddress";
                        CbPickupPoint.SelectedValuePath = "PointID";
                    }

                    if (CbClient != null)
                    {
                        var users = context.User
                            .Include(u => u.Role)
                            .ToList();
                        CbClient.ItemsSource = users;
                        CbClient.DisplayMemberPath = "UserLogin";
                        CbClient.SelectedValuePath = "UserID";
                    }

                    if (CbProduct != null)
                    {
                        CbProduct.ItemsSource = context.Product.ToList();
                        CbProduct.DisplayMemberPath = "ProductName";
                        CbProduct.SelectedValuePath = "ProductArticle";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOrderData()
        {
            if (_order == null)
            {
                return;
            }

            if (CbStatus != null)
            {
                CbStatus.SelectedValue = _order.StatusID;
            }

            if (CbPickupPoint != null)
            {
                CbPickupPoint.SelectedValue = _order.PickupPointID;
            }

            if (CbClient != null && _order.ClientID.HasValue)
            {
                CbClient.SelectedValue = _order.ClientID.Value;
            }

            if (DpOrderDate != null)
            {
                DpOrderDate.SelectedDate = _order.OrderDate.ToDateTime(TimeOnly.MinValue);
            }

            if (DpDeliveryDate != null)
            {
                DpDeliveryDate.SelectedDate = _order.OrderDeliveryDate.ToDateTime(TimeOnly.MinValue);
            }

            if (TxtReceiveCode != null)
            {
                TxtReceiveCode.Text = _order.OrderReceiveCode.ToString();
            }

            if (_order.OrderProduct != null)
            {
                _orderProducts.Clear();
                foreach (var op in _order.OrderProduct)
                {
                    _orderProducts.Add(op);
                }
            }
        }

        private void InitializeNewOrderDefaults()
        {
            if (DpOrderDate != null)
            {
                DpOrderDate.SelectedDate = DateTime.Now;
            }

            if (DpDeliveryDate != null)
            {
                DpDeliveryDate.SelectedDate = DateTime.Now.AddDays(3);
            }

            try
            {
                using (var context = new ToyStore_KosarikovContext())
                {
                    int maxCode = 100;
                    if (context.Order.Any())
                    {
                        maxCode = context.Order.Max(o => o.OrderReceiveCode) + 1;
                    }

                    if (TxtReceiveCode != null)
                    {
                        TxtReceiveCode.Text = maxCode.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации кода получения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddProductItem_Click(object sender, RoutedEventArgs e)
        {
            if (CbProduct == null || CbProduct.SelectedItem is not Product selectedProduct)
            {
                MessageBox.Show("Выберите товар для добавления в заказ.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TxtProductCount == null || !int.TryParse(TxtProductCount.Text.Trim(), out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное положительное число для количества товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var existing = _orderProducts.FirstOrDefault(op => op.ProductArticle == selectedProduct.ProductArticle);
            if (existing != null)
            {
                existing.ProductCount += count;
                LvOrderItems?.Items.Refresh();
            }
            else
            {
                var newOp = new OrderProduct
                {
                    ProductArticle = selectedProduct.ProductArticle,
                    ProductArticleNavigation = selectedProduct,
                    ProductCount = count
                };
                _orderProducts.Add(newOp);
            }

            TxtProductCount.Text = string.Empty;
            CbProduct.SelectedIndex = -1;
        }

        private void BtnRemoveProductItem_Click(object sender, RoutedEventArgs e)
        {
            if (LvOrderItems == null)
            {
                return;
            }

            if (LvOrderItems.SelectedItem is not OrderProduct selectedItem)
            {
                MessageBox.Show("Выберите позицию заказа для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _orderProducts.Remove(selectedItem);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CbStatus == null || CbStatus.SelectedValue == null)
                {
                    MessageBox.Show("Выберите статус заказа.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CbPickupPoint == null || CbPickupPoint.SelectedValue == null)
                {
                    MessageBox.Show("Выберите пункт выдачи.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (DpOrderDate == null || !DpOrderDate.SelectedDate.HasValue)
                {
                    MessageBox.Show("Укажите дату заказа.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (DpDeliveryDate == null || !DpDeliveryDate.SelectedDate.HasValue)
                {
                    MessageBox.Show("Укажите дату доставки.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateOnly orderDate = DateOnly.FromDateTime(DpOrderDate.SelectedDate.Value);
                DateOnly deliveryDate = DateOnly.FromDateTime(DpDeliveryDate.SelectedDate.Value);

                if (deliveryDate < orderDate)
                {
                    MessageBox.Show("Дата доставки не может быть раньше даты заказа (OrderDeliveryDate >= OrderDate).", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (TxtReceiveCode == null || !int.TryParse(TxtReceiveCode.Text.Trim(), out int receiveCode))
                {
                    MessageBox.Show("Введите корректный числовой код получения заказа.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int statusId = (int)CbStatus.SelectedValue;
                int pickupPointId = (int)CbPickupPoint.SelectedValue;
                int? clientId = null;
                if (CbClient != null && CbClient.SelectedValue is int cId)
                {
                    clientId = cId;
                }

                using (var context = new ToyStore_KosarikovContext())
                {
                    if (_isEditMode && _order != null)
                    {
                        var dbOrder = context.Order
                            .Include(o => o.OrderProduct)
                            .FirstOrDefault(o => o.OrderID == _order.OrderID);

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

                        // Update OrderProducts
                        context.OrderProduct.RemoveRange(dbOrder.OrderProduct);
                        foreach (var op in _orderProducts)
                        {
                            var newOp = new OrderProduct
                            {
                                OrderID = dbOrder.OrderID,
                                ProductArticle = op.ProductArticle,
                                ProductCount = op.ProductCount
                            };
                            context.OrderProduct.Add(newOp);
                        }

                        context.SaveChanges();
                    }
                    else
                    {
                        int newOrderId = 1;
                        if (context.Order.Any())
                        {
                            newOrderId = context.Order.Max(o => o.OrderID) + 1;
                        }

                        var newOrder = new Order
                        {
                            OrderID = newOrderId,
                            StatusID = statusId,
                            PickupPointID = pickupPointId,
                            ClientID = clientId,
                            OrderDate = orderDate,
                            OrderDeliveryDate = deliveryDate,
                            OrderReceiveCode = receiveCode
                        };

                        context.Order.Add(newOrder);

                        foreach (var op in _orderProducts)
                        {
                            var newOp = new OrderProduct
                            {
                                OrderID = newOrderId,
                                ProductArticle = op.ProductArticle,
                                ProductCount = op.ProductCount
                            };
                            context.OrderProduct.Add(newOp);
                        }

                        context.SaveChanges();
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEditMode || _order == null)
            {
                return;
            }

            MessageBoxResult confirmation = MessageBox.Show(
                $"Вы действительно хотите удалить заказ №{_order.OrderID}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (var context = new ToyStore_KosarikovContext())
                {
                    var dbOrder = context.Order
                        .Include(o => o.OrderProduct)
                        .FirstOrDefault(o => o.OrderID == _order.OrderID);

                    if (dbOrder != null)
                    {
                        if (dbOrder.OrderProduct.Any())
                        {
                            context.OrderProduct.RemoveRange(dbOrder.OrderProduct);
                        }

                        context.Order.Remove(dbOrder);
                        context.SaveChanges();
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogResult = false;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка закрытия окна: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
