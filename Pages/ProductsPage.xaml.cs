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
    /// Interaction logic for ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private List<Product> _allProducts = new List<Product>();
        private bool _isEditWindowOpen = false;

        public ProductsPage()
        {
            InitializeComponent();
            LoadUserData();
            LoadProducts();
        }

        private void LoadUserData()
        {
            if (TxtUserInfo != null)
            {
                TxtUserInfo.Text = SessionManager.FullName + " (" + SessionManager.RoleName + ")";
            }
            if (BorderManagement != null)
            {
                if (SessionManager.IsManagerOrAdmin)
                {
                    BorderManagement.Visibility = Visibility.Visible;
                }
                else
                {
                    BorderManagement.Visibility = Visibility.Collapsed;
                }
            }
            if (BtnAddProduct != null && BtnEditProduct != null && BtnDeleteProduct != null)
            {
                if (SessionManager.IsAdmin)
                {
                    BtnAddProduct.Visibility = Visibility.Visible;
                    BtnEditProduct.Visibility = Visibility.Visible;
                    BtnDeleteProduct.Visibility = Visibility.Visible;
                }
                else
                {
                    BtnAddProduct.Visibility = Visibility.Collapsed;
                    BtnEditProduct.Visibility = Visibility.Collapsed;
                    BtnDeleteProduct.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    _allProducts = context.Product
                        .Include(p => p.Category)
                        .Include(p => p.Manufacturer)
                        .Include(p => p.Supplier)
                        .ToList();

                    ApplyFiltersAndSorting();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке товаров из базы данных:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (LvProducts == null)
            {
                return;
            }
            ApplyFiltersAndSorting();
        }

        private void Filter_Changed(object sender, TextChangedEventArgs e)
        {
            if (LvProducts == null)
            {
                return;
            }
            ApplyFiltersAndSorting();
        }

        private void ApplyFiltersAndSorting()
        {
            if (LvProducts == null)
            {
                return;
            }

            if (_allProducts == null)
            {
                return;
            }

            IEnumerable<Product> query = _allProducts;

            // Search filter
            string searchText = string.Empty;
            if (TxtSearch != null)
            {
                if (TxtSearch.Text != null)
                {
                    searchText = TxtSearch.Text.Trim().ToLower();
                }
            }

            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(p =>
                    (p.ProductName != null && p.ProductName.ToLower().Contains(searchText)) ||
                    (p.ProductDescription != null && p.ProductDescription.ToLower().Contains(searchText)) ||
                    (p.ManufacturerName != null && p.ManufacturerName.ToLower().Contains(searchText)) ||
                    (p.SupplierName != null && p.SupplierName.ToLower().Contains(searchText)) ||
                    (p.CategoryName != null && p.CategoryName.ToLower().Contains(searchText)) ||
                    (p.ProductArticle != null && p.ProductArticle.ToLower().Contains(searchText))
                );
            }

            // Discount range filter
            if (CmbDiscountFilter != null)
            {
                if (CmbDiscountFilter.SelectedItem is ComboBoxItem discountItem)
                {
                    string discountFilterText = string.Empty;
                    if (discountItem.Content != null)
                    {
                        discountFilterText = discountItem.Content.ToString() ?? string.Empty;
                    }

                    if (discountFilterText == "0-11,99%")
                    {
                        query = query.Where(p => p.ProductDiscountCurrent >= 0 && p.ProductDiscountCurrent < 12);
                    }
                    else if (discountFilterText == "12-18,99%")
                    {
                        query = query.Where(p => p.ProductDiscountCurrent >= 12 && p.ProductDiscountCurrent < 19);
                    }
                    else if (discountFilterText == "19% и более")
                    {
                        query = query.Where(p => p.ProductDiscountCurrent >= 19);
                    }
                }
            }

            // Sorting
            if (CmbSort != null)
            {
                if (CmbSort.SelectedItem is ComboBoxItem sortItem)
                {
                    string sortText = string.Empty;
                    if (sortItem.Content != null)
                    {
                        sortText = sortItem.Content.ToString() ?? string.Empty;
                    }

                    if (sortText == "Цена (возрастание)")
                    {
                        query = query.OrderBy(p => p.FinalCost);
                    }
                    else if (sortText == "Цена (убывание)")
                    {
                        query = query.OrderByDescending(p => p.FinalCost);
                    }
                    else if (sortText == "Количество (возрастание)")
                    {
                        query = query.OrderBy(p => p.ProductQuantityInStock);
                    }
                    else if (sortText == "Количество (убывание)")
                    {
                        query = query.OrderByDescending(p => p.ProductQuantityInStock);
                    }
                    else if (sortText == "Скидка (возрастание)")
                    {
                        query = query.OrderBy(p => p.ProductDiscountCurrent);
                    }
                    else if (sortText == "Скидка (убывание)")
                    {
                        query = query.OrderByDescending(p => p.ProductDiscountCurrent);
                    }
                }
            }

            List<Product> filteredList = query.ToList();
            LvProducts.ItemsSource = filteredList;
            if (TxtCountStatus != null)
            {
                TxtCountStatus.Text = "Найдено товаров: " + filteredList.Count + " из " + _allProducts.Count;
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

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_isEditWindowOpen)
            {
                return;
            }

            _isEditWindowOpen = true;
            try
            {
                ProductEditWindow editWindow = new ProductEditWindow();
                editWindow.Owner = Window.GetWindow(this);
                if (editWindow.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_isEditWindowOpen)
            {
                return;
            }

            if (!(LvProducts.SelectedItem is Product selectedProduct))
            {
                MessageBox.Show("Выберите товар для редактирования.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _isEditWindowOpen = true;
            try
            {
                ProductEditWindow editWindow = new ProductEditWindow(selectedProduct.ProductArticle);
                editWindow.Owner = Window.GetWindow(this);
                if (editWindow.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
            finally
            {
                _isEditWindowOpen = false;
            }
        }

        private void LvProducts_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                return;
            }

            if (LvProducts.SelectedItem is Product selectedProduct)
            {
                BtnEditProduct_Click(sender, e);
            }
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nav = this.NavigationService;
            if (nav != null)
            {
                nav.Navigate(new OrdersPage());
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (!(LvProducts.SelectedItem is Product selectedProduct))
            {
                MessageBox.Show("Выберите товар для удаления.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    bool isUsed = context.OrderProduct.Any(op => op.ProductArticle == selectedProduct.ProductArticle);
                    if (isUsed)
                    {
                        MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах клиентов!", "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    MessageBoxResult confirmResult = MessageBox.Show("Вы действительно хотите удалить этот товар?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (confirmResult != MessageBoxResult.Yes)
                    {
                        return;
                    }

                    Product? prod = context.Product.Find(selectedProduct.ProductArticle);
                    if (prod != null)
                    {
                        string? photo = prod.ProductPhoto;
                        context.Product.Remove(prod);
                        context.SaveChanges();

                        if (!string.IsNullOrEmpty(photo))
                        {
                            bool photoUsedByOthers = context.Product.Any(p => p.ProductPhoto == photo);
                            if (!photoUsedByOthers)
                            {
                                ImageHelper.DeleteProductImage(photo);
                            }
                        }

                        MessageBox.Show("Товар успешно удален.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadProducts();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении товара:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
