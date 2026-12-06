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
        private Order? _order;
        private List<OrderProduct> _orderProducts = new List<OrderProduct>();
        private List<Product> _allProducts = new List<Product>();

        public OrderEditWindow(Order? order)
        {
            InitializeComponent();
            this.Icon = ImageHelper.LoadWindowIcon();
            _order = order;

            LoadComboBoxes();

            if (_order == null)
            {
                Title = "Добавление заказа";
                if (PanelOrderID != null)
                {
                    PanelOrderID.Visibility = Visibility.Collapsed;
                }
                if (BtnDeleteOrder != null)
                {
                    BtnDeleteOrder.Visibility = Visibility.Collapsed;
                }

                if (DpOrderDate != null)
                {
                    DpOrderDate.SelectedDate = DateTime.Today;
                }
                if (DpDeliveryDate != null)
                {
                    DpDeliveryDate.SelectedDate = DateTime.Today.AddDays(3);
                }

                SuggestNewOrderValues();
            }
            else
            {
                Title = "Редактирование заказа";
                if (PanelOrderID != null)
                {
                    PanelOrderID.Visibility = Visibility.Visible;
                }
                if (TxtOrderID != null)
                {
                    TxtOrderID.Text = _order.OrderID.ToString();
                }
                if (BtnDeleteOrder != null)
                {
                    BtnDeleteOrder.Visibility = Visibility.Visible;
                }

                LoadOrderData();
            }

            RefreshItemsList();
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    if (CbStatus != null)
                    {
                        CbStatus.ItemsSource = context.OrderStatus.ToList();
                        CbStatus.SelectedIndex = 0;
                    }

                    if (CbPickupPoint != null)
                    {
                        CbPickupPoint.ItemsSource = context.PickupPoint.ToList();
                        CbPickupPoint.SelectedIndex = 0;
                    }

                    if (CbClient != null)
                    {
                        CbClient.ItemsSource = context.User.Include(u => u.Role).ToList();
                        if (CbClient.Items.Count > 0)
                        {
                            CbClient.SelectedIndex = 0;
                        }
                    }

                    _allProducts = context.Product.ToList();
                    if (CbProduct != null)
                    {
                        CbProduct.ItemsSource = _allProducts;
                        if (_allProducts.Count > 0)
                        {
                            CbProduct.SelectedIndex = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки справочников: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void SuggestNewOrderValues()
        {
            try
            {
                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    int maxId = 1;
                    if (context.Order.Any())
                    {
                        maxId = context.Order.Max(o => o.OrderID) + 1;
                    }

                    int maxCode = 101;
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
                MessageBox.Show(
                    $"Ошибка генерации данных заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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

            if (CbClient != null)
            {
                CbClient.SelectedValue = _order.ClientID;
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
                _orderProducts = _order.OrderProduct.ToList();
            }
        }

        private void RefreshItemsList()
        {
            if (LvOrderItems == null)
            {
                return;
            }

            LvOrderItems.ItemsSource = null;
            LvOrderItems.ItemsSource = _orderProducts;
        }

        private void BtnAddProductItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CbProduct == null || CbProduct.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Выберите товар для добавления в заказ.",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (TxtProductCount == null)
                {
                    return;
                }

                if (!int.TryParse(TxtProductCount.Text.Trim(), out int count) || count <= 0)
                {
                    MessageBox.Show(
                        "Введите корректное количество товара (целое положительное число).",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (CbProduct.SelectedItem is Product selectedProduct)
                {
                    string article = selectedProduct.ProductArticle;
                    var existing = _orderProducts.FirstOrDefault(op => op.ProductArticle == article);
                    if (existing != null)
                    {
                        existing.ProductCount += count;
                    }
                    else
                    {
                        OrderProduct newOp = new OrderProduct();
                        newOp.ProductArticle = article;
                        newOp.ProductCount = count;
                        newOp.ProductArticleNavigation = selectedProduct;
                        _orderProducts.Add(newOp);
                    }

                    RefreshItemsList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка добавления товара в заказ: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button)
                {
                    if (button.Tag is string article)
                    {
                        var item = _orderProducts.FirstOrDefault(op => op.ProductArticle == article);
                        if (item != null)
                        {
                            _orderProducts.Remove(item);
                            RefreshItemsList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка удаления товара из заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CbStatus == null || CbStatus.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Выберите статус заказа.",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (CbPickupPoint == null || CbPickupPoint.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Выберите пункт выдачи.",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (DpOrderDate == null || !DpOrderDate.SelectedDate.HasValue)
                {
                    MessageBox.Show(
                        "Укажите дату заказа.",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (DpDeliveryDate == null || !DpDeliveryDate.SelectedDate.HasValue)
                {
                    MessageBox.Show(
                        "Укажите дату доставки.",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                DateOnly orderDate = DateOnly.FromDateTime(DpOrderDate.SelectedDate.Value);
                DateOnly deliveryDate = DateOnly.FromDateTime(DpDeliveryDate.SelectedDate.Value);

                if (deliveryDate < orderDate)
                {
                    MessageBox.Show(
                        "Дата доставки не может быть раньше даты заказа.",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (TxtReceiveCode == null || !int.TryParse(TxtReceiveCode.Text.Trim(), out int receiveCode))
                {
                    MessageBox.Show(
                        "Введите корректный числовой код получения заказа.",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (!_orderProducts.Any())
                {
                    MessageBox.Show(
                        "Заказ должен содержать хотя бы один товар.",
                        "Предупреждение",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                int statusId = (int)CbStatus.SelectedValue;
                int pickupId = (int)CbPickupPoint.SelectedValue;
                int? clientId = null;
                if (CbClient != null && CbClient.SelectedValue != null)
                {
                    clientId = (int)CbClient.SelectedValue;
                }

                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    if (_order == null)
                    {
                        int newId = 1;
                        if (context.Order.Any())
                        {
                            newId = context.Order.Max(o => o.OrderID) + 1;
                        }

                        Order newOrder = new Order();
                        newOrder.OrderID = newId;
                        newOrder.OrderDate = orderDate;
                        newOrder.OrderDeliveryDate = deliveryDate;
                        newOrder.PickupPointID = pickupId;
                        newOrder.ClientID = clientId;
                        newOrder.OrderReceiveCode = receiveCode;
                        newOrder.StatusID = statusId;

                        context.Order.Add(newOrder);

                        foreach (var op in _orderProducts)
                        {
                            OrderProduct newOp = new OrderProduct();
                            newOp.OrderID = newId;
                            newOp.ProductArticle = op.ProductArticle;
                            newOp.ProductCount = op.ProductCount;
                            context.OrderProduct.Add(newOp);
                        }

                        context.SaveChanges();
                    }
                    else
                    {
                        var dbOrder = context.Order
                            .Include(o => o.OrderProduct)
                            .FirstOrDefault(o => o.OrderID == _order.OrderID);

                        if (dbOrder != null)
                        {
                            dbOrder.OrderDate = orderDate;
                            dbOrder.OrderDeliveryDate = deliveryDate;
                            dbOrder.PickupPointID = pickupId;
                            dbOrder.ClientID = clientId;
                            dbOrder.OrderReceiveCode = receiveCode;
                            dbOrder.StatusID = statusId;

                            context.OrderProduct.RemoveRange(dbOrder.OrderProduct);

                            foreach (var op in _orderProducts)
                            {
                                OrderProduct newOp = new OrderProduct();
                                newOp.OrderID = dbOrder.OrderID;
                                newOp.ProductArticle = op.ProductArticle;
                                newOp.ProductCount = op.ProductCount;
                                context.OrderProduct.Add(newOp);
                            }

                            context.SaveChanges();
                        }
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка сохранения заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_order == null)
                {
                    return;
                }

                MessageBoxResult confirmResult = MessageBox.Show(
                    "Вы действительно хотите удалить этот заказ?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (confirmResult != MessageBoxResult.Yes)
                {
                    return;
                }

                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    var dbOrder = context.Order
                        .Include(o => o.OrderProduct)
                        .FirstOrDefault(o => o.OrderID == _order.OrderID);

                    if (dbOrder != null)
                    {
                        context.OrderProduct.RemoveRange(dbOrder.OrderProduct);
                        context.Order.Remove(dbOrder);
                        context.SaveChanges();
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка удаления заказа: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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
                MessageBox.Show(
                    $"Ошибка закрытия окна: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
