using System;
using System.Collections.Generic;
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
    /// <summary>Страница каталога товаров.</summary>
    public partial class ProductsPage : Page
    {
        private bool _isEditWindowOpen = false;

        public ProductsPage()
        {
            InitializeComponent();
            ImgLogo.Source = ImageHelper.GetLogoImage();
            TxtUserDisplayName.Text = AppSession.DisplayName;
            SetupRoleVisibility();
            LoadSuppliers();
            LoadProducts();
        }

        private void SetupRoleVisibility()
        {
            if (AppSession.IsManager || AppSession.IsAdmin)
            {
                if (BorderControlPanel != null)
                {
                    BorderControlPanel.Visibility = Visibility.Visible;
                }
                if (BtnOrders != null)
                {
                    BtnOrders.Visibility = Visibility.Visible;
                }
            }
            else
            {
                if (BorderControlPanel != null)
                {
                    BorderControlPanel.Visibility = Visibility.Collapsed;
                }
                if (BtnOrders != null)
                {
                    BtnOrders.Visibility = Visibility.Collapsed;
                }
            }

            if (AppSession.IsAdmin)
            {
                if (BtnAddProduct != null)
                {
                    BtnAddProduct.Visibility = Visibility.Visible;
                }
                if (BtnEditProduct != null)
                {
                    BtnEditProduct.Visibility = Visibility.Visible;
                }
            }
            else
            {
                if (BtnAddProduct != null)
                {
                    BtnAddProduct.Visibility = Visibility.Collapsed;
                }
                if (BtnEditProduct != null)
                {
                    BtnEditProduct.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void LoadSuppliers()
        {
            if (CbSupplier == null)
            {
                return;
            }

            try
            {
                using (var context = new ToyStore_KosarikovContext())
                {
                    var suppliers = context.Supplier.ToList();
                    suppliers.Insert(0, new Supplier { SupplierID = 0, SupplierName = "Все поставщики" });
                    CbSupplier.ItemsSource = suppliers;
                    CbSupplier.DisplayMemberPath = "SupplierName";
                    CbSupplier.SelectedValuePath = "SupplierID";
                    CbSupplier.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке поставщиков: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts()
        {
            if (LvProducts == null)
            {
                return;
            }

            try
            {
                using (var context = new ToyStore_KosarikovContext())
                {
                    var query = context.Product
                        .Include(p => p.Category)
                        .Include(p => p.Manufacturer)
                        .Include(p => p.Supplier)
                        .AsQueryable();

                    int totalCount = context.Product.Count();

                    // Search
                    string searchText = string.Empty;
                    if (TxtSearch != null)
                    {
                        searchText = TxtSearch.Text.Trim().ToLower();
                    }

                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        query = query.Where(p =>
                            (p.ProductName != null && p.ProductName.ToLower().Contains(searchText)) ||
                            (p.ProductDescription != null && p.ProductDescription.ToLower().Contains(searchText)) ||
                            (p.Category != null && p.Category.CategoryName != null && p.Category.CategoryName.ToLower().Contains(searchText)) ||
                            (p.Manufacturer != null && p.Manufacturer.ManufacturerName != null && p.Manufacturer.ManufacturerName.ToLower().Contains(searchText)) ||
                            (p.Supplier != null && p.Supplier.SupplierName != null && p.Supplier.SupplierName.ToLower().Contains(searchText)) ||
                            (p.ProductUnit != null && p.ProductUnit.ToLower().Contains(searchText))
                        );
                    }

                    // Filter by Supplier
                    if (CbSupplier != null && CbSupplier.SelectedValue is int supplierId && supplierId > 0)
                    {
                        query = query.Where(p => p.SupplierID == supplierId);
                    }

                    // Sort
                    if (CbSort != null && CbSort.SelectedItem is ComboBoxItem selectedSortItem)
                    {
                        string sortText = selectedSortItem.Content?.ToString() ?? string.Empty;
                        if (sortText == "Склад: по возрастанию")
                        {
                            query = query.OrderBy(p => p.ProductQuantityInStock);
                        }
                        else if (sortText == "Склад: по убыванию")
                        {
                            query = query.OrderByDescending(p => p.ProductQuantityInStock);
                        }
                        else if (sortText == "Цена: по возрастанию")
                        {
                            query = query.OrderBy(p => p.ProductCost);
                        }
                        else if (sortText == "Цена: по убыванию")
                        {
                            query = query.OrderByDescending(p => p.ProductCost);
                        }
                    }

                    var products = query.ToList();
                    LvProducts.ItemsSource = products;

                    if (TxtProductCount != null)
                    {
                        TxtProductCount.Text = $"Показано: {products.Count} из {totalCount}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке каталога товаров: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (LvProducts == null)
            {
                return;
            }
            if (TxtSearch == null)
            {
                return;
            }
            LoadProducts();
        }

        private void CbSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LvProducts == null)
            {
                return;
            }
            if (CbSupplier == null)
            {
                return;
            }
            LoadProducts();
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LvProducts == null)
            {
                return;
            }
            if (CbSort == null)
            {
                return;
            }
            LoadProducts();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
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
                ProductEditWindow window = new ProductEditWindow(null);
                bool? result = window.ShowDialog();
                if (result == true)
                {
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна добавления товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (!AppSession.IsAdmin)
            {
                return;
            }

            if (LvProducts == null)
            {
                return;
            }

            if (LvProducts.SelectedItem is not Product selectedProduct)
            {
                MessageBox.Show("Выберите товар для редактирования.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OpenEditWindow(selectedProduct);
        }

        private void LvProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!AppSession.IsAdmin)
            {
                return;
            }

            if (LvProducts == null)
            {
                return;
            }

            if (LvProducts.SelectedItem is not Product selectedProduct)
            {
                return;
            }

            OpenEditWindow(selectedProduct);
        }

        private void OpenEditWindow(Product product)
        {
            if (_isEditWindowOpen)
            {
                return;
            }

            try
            {
                _isEditWindowOpen = true;
                ProductEditWindow window = new ProductEditWindow(product);
                bool? result = window.ShowDialog();
                if (result == true)
                {
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна редактирования товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
                NavigationService?.Navigate(new OrdersPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перехода к заказам: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
