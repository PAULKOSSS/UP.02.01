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
    /// Interaction logic for ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private bool _isEditWindowOpen = false;

        public ProductsPage()
        {
            InitializeComponent();
            ImgTopLogo.Source = ImageHelper.LoadLogo();
            TxtUserDisplayName.Text = AppSession.DisplayName;

            if (AppSession.IsManager)
            {
                if (PanelControl != null)
                {
                    PanelControl.Visibility = Visibility.Visible;
                }
                if (BtnOrders != null)
                {
                    BtnOrders.Visibility = Visibility.Visible;
                }
            }
            else
            {
                if (AppSession.IsAdmin)
                {
                    if (PanelControl != null)
                    {
                        PanelControl.Visibility = Visibility.Visible;
                    }
                    if (BtnOrders != null)
                    {
                        BtnOrders.Visibility = Visibility.Visible;
                    }
                    if (BtnAddProduct != null)
                    {
                        BtnAddProduct.Visibility = Visibility.Visible;
                    }
                }
                else
                {
                    if (PanelControl != null)
                    {
                        PanelControl.Visibility = Visibility.Collapsed;
                    }
                    if (BtnOrders != null)
                    {
                        BtnOrders.Visibility = Visibility.Collapsed;
                    }
                }
            }

            LoadManufacturers();
            ApplyFilterAndSort();
        }

        private void LoadManufacturers()
        {
            try
            {
                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    List<Manufacturer> list = context.Manufacturer.OrderBy(m => m.ManufacturerName).ToList();
                    Manufacturer allItem = new Manufacturer();
                    allItem.ManufacturerID = 0;
                    allItem.ManufacturerName = "Все производители";
                    list.Insert(0, allItem);

                    if (CbManufacturer != null)
                    {
                        CbManufacturer.ItemsSource = list;
                        CbManufacturer.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка загрузки производителей: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ApplyFilterAndSort()
        {
            try
            {
                if (LvProducts == null)
                {
                    return;
                }

                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    List<Product> products = context.Product
                        .Include(p => p.Category)
                        .Include(p => p.Manufacturer)
                        .Include(p => p.Supplier)
                        .ToList();

                    int totalCount = products.Count;

                    if (TxtSearch != null)
                    {
                        string query = TxtSearch.Text.Trim().ToLower();
                        if (!string.IsNullOrEmpty(query))
                        {
                            products = products.Where(p =>
                                (p.ProductName != null && p.ProductName.ToLower().Contains(query)) ||
                                (p.ProductDescription != null && p.ProductDescription.ToLower().Contains(query)) ||
                                (p.Category != null && p.Category.CategoryName != null && p.Category.CategoryName.ToLower().Contains(query)) ||
                                (p.Manufacturer != null && p.Manufacturer.ManufacturerName != null && p.Manufacturer.ManufacturerName.ToLower().Contains(query)) ||
                                (p.Supplier != null && p.Supplier.SupplierName != null && p.Supplier.SupplierName.ToLower().Contains(query)) ||
                                (p.ProductUnit != null && p.ProductUnit.ToLower().Contains(query))
                            ).ToList();
                        }
                    }

                    if (CbManufacturer != null)
                    {
                        if (CbManufacturer.SelectedItem is Manufacturer selectedManufacturer)
                        {
                            if (selectedManufacturer.ManufacturerID > 0)
                            {
                                products = products.Where(p => p.ManufacturerID == selectedManufacturer.ManufacturerID).ToList();
                            }
                        }
                    }

                    if (CbSort != null)
                    {
                        if (CbSort.SelectedItem is ComboBoxItem selectedSortItem)
                        {
                            string sortText = selectedSortItem.Content?.ToString() ?? string.Empty;
                            if (sortText == "Склад: по возрастанию")
                            {
                                products = products.OrderBy(p => p.ProductQuantityInStock).ToList();
                            }
                            else
                            {
                                if (sortText == "Склад: по убыванию")
                                {
                                    products = products.OrderByDescending(p => p.ProductQuantityInStock).ToList();
                                }
                                else
                                {
                                    if (sortText == "Цена: по возрастанию")
                                    {
                                        products = products.OrderBy(p => p.ProductCost).ToList();
                                    }
                                    else
                                    {
                                        if (sortText == "Цена: по убыванию")
                                        {
                                            products = products.OrderByDescending(p => p.ProductCost).ToList();
                                        }
                                        else
                                        {
                                            if (sortText == "Скидка: по возрастанию")
                                            {
                                                products = products.OrderBy(p => p.ProductDiscountCurrent).ToList();
                                            }
                                            else
                                            {
                                                if (sortText == "Скидка: по убыванию")
                                                {
                                                    products = products.OrderByDescending(p => p.ProductDiscountCurrent).ToList();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    LvProducts.ItemsSource = products;

                    if (TxtCounter != null)
                    {
                        TxtCounter.Text = $"Показано: {products.Count} из {totalCount}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка фильтрации данных: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (LvProducts == null)
            {
                return;
            }

            ApplyFilterAndSort();
        }

        private void CbManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LvProducts == null)
            {
                return;
            }

            ApplyFilterAndSort();
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LvProducts == null)
            {
                return;
            }

            ApplyFilterAndSort();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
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
                ProductEditWindow editWindow = new ProductEditWindow(null);
                bool? result = editWindow.ShowDialog();
                if (result == true)
                {
                    ApplyFilterAndSort();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка открытия окна добавления: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void LvProducts_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                if (LvProducts == null)
                {
                    return;
                }

                if (!AppSession.IsAdmin)
                {
                    return;
                }

                if (LvProducts.SelectedItem is Product selectedProduct)
                {
                    if (_isEditWindowOpen)
                    {
                        return;
                    }

                    _isEditWindowOpen = true;
                    ProductEditWindow editWindow = new ProductEditWindow(selectedProduct);
                    bool? result = editWindow.ShowDialog();
                    if (result == true)
                    {
                        ApplyFilterAndSort();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка открытия окна редактирования: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                NavigationService.Navigate(new OrdersPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка перехода к заказам: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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
