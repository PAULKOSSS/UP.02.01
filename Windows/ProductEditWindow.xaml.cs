using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using UP._02._01.Helpers;
using UP._02._01.Models;

namespace UP._02._01.Windows
{
    /// <summary>
    /// Interaction logic for ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private Product? _product;
        private string? _selectedPhotoPath;
        private string? _oldPhotoFileName;

        public ProductEditWindow(Product? product = null)
        {
            InitializeComponent();
            Icon = ImageHelper.LoadWindowIcon();
            _product = product;
            LoadCombos();

            if (_product == null)
            {
                Title = "Добавление товара";
                if (PanelArticle != null)
                {
                    PanelArticle.Visibility = Visibility.Collapsed;
                }
                if (BtnDelete != null)
                {
                    BtnDelete.Visibility = Visibility.Collapsed;
                }
                _oldPhotoFileName = string.Empty;
                if (ImgProductPhoto != null)
                {
                    ImgProductPhoto.Source = ImageHelper.LoadImage(null);
                }
            }
            else
            {
                Title = "Редактирование товара";
                if (PanelArticle != null)
                {
                    PanelArticle.Visibility = Visibility.Visible;
                }
                if (BtnDelete != null)
                {
                    BtnDelete.Visibility = Visibility.Visible;
                }
                FillFields();
            }
        }

        private void LoadCombos()
        {
            try
            {
                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    if (CbCategory != null)
                    {
                        CbCategory.ItemsSource = context.ProductCategory.OrderBy(c => c.CategoryName).ToList();
                    }
                    if (CbManufacturer != null)
                    {
                        CbManufacturer.ItemsSource = context.Manufacturer.OrderBy(m => m.ManufacturerName).ToList();
                    }
                    if (CbSupplier != null)
                    {
                        CbSupplier.ItemsSource = context.Supplier.OrderBy(s => s.SupplierName).ToList();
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

        private void FillFields()
        {
            if (_product == null)
            {
                return;
            }

            if (TxtArticle != null)
            {
                TxtArticle.Text = _product.ProductArticle;
            }
            if (TxtName != null)
            {
                TxtName.Text = _product.ProductName;
            }
            if (TxtDescription != null)
            {
                TxtDescription.Text = _product.ProductDescription;
            }
            if (CbCategory != null)
            {
                CbCategory.SelectedValue = _product.CategoryID;
            }
            if (CbManufacturer != null)
            {
                CbManufacturer.SelectedValue = _product.ManufacturerID;
            }
            if (CbSupplier != null)
            {
                CbSupplier.SelectedValue = _product.SupplierID;
                if (_product.Supplier != null)
                {
                    CbSupplier.Text = _product.Supplier.SupplierName;
                }
            }
            if (TxtCost != null)
            {
                TxtCost.Text = _product.ProductCost.ToString("F2");
            }
            if (TxtUnit != null)
            {
                TxtUnit.Text = _product.ProductUnit;
            }
            if (TxtQuantity != null)
            {
                TxtQuantity.Text = _product.ProductQuantityInStock.ToString();
            }
            if (TxtDiscount != null)
            {
                TxtDiscount.Text = _product.ProductDiscountCurrent.ToString();
            }

            _oldPhotoFileName = _product.ProductPhoto;
            if (ImgProductPhoto != null)
            {
                ImgProductPhoto.Source = ImageHelper.LoadImage(_product.ProductPhoto);
            }
        }

        private void BtnChoosePhoto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog dlg = new OpenFileDialog();
                dlg.Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog() == true)
                {
                    _selectedPhotoPath = dlg.FileName;
                    if (ImgProductPhoto != null)
                    {
                        ImgProductPhoto.Source = ImageHelper.LoadImage(_selectedPhotoPath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка выбора изображения: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = string.Empty;
                if (TxtName != null)
                {
                    name = TxtName.Text.Trim();
                }

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введите наименование товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CbCategory == null)
                {
                    return;
                }

                if (CbCategory.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CbManufacturer == null)
                {
                    return;
                }

                if (CbManufacturer.SelectedItem == null)
                {
                    MessageBox.Show("Выберите производителя товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string supplierText = string.Empty;
                if (CbSupplier != null)
                {
                    supplierText = CbSupplier.Text.Trim();
                }

                if (string.IsNullOrEmpty(supplierText))
                {
                    MessageBox.Show("Укажите поставщика товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string costText = string.Empty;
                if (TxtCost != null)
                {
                    costText = TxtCost.Text.Trim();
                }

                if (!decimal.TryParse(costText, out decimal cost))
                {
                    MessageBox.Show("Некорректная цена товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cost < 0)
                {
                    MessageBox.Show("Цена товара должна быть >= 0.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string unit = string.Empty;
                if (TxtUnit != null)
                {
                    unit = TxtUnit.Text.Trim();
                }

                if (string.IsNullOrEmpty(unit))
                {
                    MessageBox.Show("Введите единицу измерения товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string quantityText = string.Empty;
                if (TxtQuantity != null)
                {
                    quantityText = TxtQuantity.Text.Trim();
                }

                if (!int.TryParse(quantityText, out int quantity))
                {
                    MessageBox.Show("Некорректное количество на складе.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (quantity < 0)
                {
                    MessageBox.Show("Количество на складе должно быть >= 0.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string discountText = string.Empty;
                if (TxtDiscount != null)
                {
                    discountText = TxtDiscount.Text.Trim();
                }

                if (!byte.TryParse(discountText, out byte discount))
                {
                    MessageBox.Show("Некорректная скидка.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (discount > 100)
                {
                    MessageBox.Show("Скидка должна быть от 0 до 100.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string description = string.Empty;
                if (TxtDescription != null)
                {
                    description = TxtDescription.Text.Trim();
                }

                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    int supplierId = 0;
                    var existingSupplier = context.Supplier.FirstOrDefault(s => s.SupplierName.ToLower() == supplierText.ToLower());
                    if (existingSupplier != null)
                    {
                        supplierId = existingSupplier.SupplierID;
                    }
                    else
                    {
                        Supplier newSupplier = new Supplier();
                        newSupplier.SupplierName = supplierText;
                        context.Supplier.Add(newSupplier);
                        context.SaveChanges();
                        supplierId = newSupplier.SupplierID;
                    }

                    int categoryId = (int)CbCategory.SelectedValue;
                    int manufacturerId = (int)CbManufacturer.SelectedValue;

                    string photoFileName = _oldPhotoFileName ?? string.Empty;
                    if (!string.IsNullOrEmpty(_selectedPhotoPath))
                    {
                        string savedPhoto = ImageHelper.SaveResizedProductImage(_selectedPhotoPath);
                        if (!string.IsNullOrEmpty(savedPhoto))
                        {
                            photoFileName = savedPhoto;
                            if (!string.IsNullOrEmpty(_oldPhotoFileName))
                            {
                                if (_oldPhotoFileName != savedPhoto)
                                {
                                    ImageHelper.DeleteProductImage(_oldPhotoFileName);
                                }
                            }
                        }
                    }

                    if (_product == null)
                    {
                        string newArticle = "1";
                        var articles = context.Product.Select(p => p.ProductArticle).ToList();
                        int maxNum = 0;
                        foreach (var art in articles)
                        {
                            if (int.TryParse(art, out int num))
                            {
                                if (num > maxNum)
                                {
                                    maxNum = num;
                                }
                            }
                        }
                        newArticle = (maxNum + 1).ToString();

                        Product prod = new Product();
                        prod.ProductArticle = newArticle;
                        prod.ProductName = name;
                        prod.ProductDescription = description;
                        prod.CategoryID = categoryId;
                        prod.ManufacturerID = manufacturerId;
                        prod.SupplierID = supplierId;
                        prod.ProductCost = cost;
                        prod.ProductUnit = unit;
                        prod.ProductQuantityInStock = quantity;
                        prod.ProductDiscountCurrent = discount;
                        prod.ProductPhoto = photoFileName;

                        context.Product.Add(prod);
                        context.SaveChanges();
                    }
                    else
                    {
                        var dbProd = context.Product.FirstOrDefault(p => p.ProductArticle == _product.ProductArticle);
                        if (dbProd != null)
                        {
                            dbProd.ProductName = name;
                            dbProd.ProductDescription = description;
                            dbProd.CategoryID = categoryId;
                            dbProd.ManufacturerID = manufacturerId;
                            dbProd.SupplierID = supplierId;
                            dbProd.ProductCost = cost;
                            dbProd.ProductUnit = unit;
                            dbProd.ProductQuantityInStock = quantity;
                            dbProd.ProductDiscountCurrent = discount;
                            dbProd.ProductPhoto = photoFileName;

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
                    $"Ошибка сохранения товара: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_product == null)
                {
                    return;
                }

                using (var context = new BuildingMaterials_KosarikovContext())
                {
                    bool inOrders = context.OrderProduct.Any(op => op.ProductArticle == _product.ProductArticle);
                    if (inOrders)
                    {
                        MessageBox.Show(
                            "Невозможно удалить товар, так как он присутствует в заказах.",
                            "Предупреждение",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    MessageBoxResult result = MessageBox.Show(
                        "Вы действительно хотите удалить этот товар?",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        var dbProd = context.Product.FirstOrDefault(p => p.ProductArticle == _product.ProductArticle);
                        if (dbProd != null)
                        {
                            context.Product.Remove(dbProd);
                            context.SaveChanges();

                            if (!string.IsNullOrEmpty(dbProd.ProductPhoto))
                            {
                                ImageHelper.DeleteProductImage(dbProd.ProductPhoto);
                            }
                        }

                        DialogResult = true;
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка удаления товара: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Close();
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
