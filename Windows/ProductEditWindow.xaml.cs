using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using UP._02._01.Helpers;
using UP._02._01.Models;

namespace UP._02._01.Windows
{
    /// <summary>Окно добавления и редактирования товара.</summary>
    public partial class ProductEditWindow : Window
    {
        private Product? _product;
        private bool _isEditMode;
        private string? _tempPhotoPath;
        private string? _originalPhotoFileName;

        public ProductEditWindow(Product? product)
        {
            InitializeComponent();
            Icon = ImageHelper.LoadWindowIcon();
            _product = product;
            _isEditMode = (_product != null);

            LoadComboBoxes();

            if (_isEditMode)
            {
                Title = "Редактирование товара";
                if (PanelArticle != null)
                {
                    PanelArticle.Visibility = Visibility.Visible;
                }
                if (TxtArticle != null)
                {
                    TxtArticle.Text = _product?.ProductArticle;
                }
                if (BtnDelete != null)
                {
                    BtnDelete.Visibility = Visibility.Visible;
                }
                LoadProductData();
            }
            else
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
                if (ImgProductPhoto != null)
                {
                    ImgProductPhoto.Source = ImageHelper.GetProductImage(null);
                }
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (var context = new ToyStore_KosarikovContext())
                {
                    if (CbCategory != null)
                    {
                        CbCategory.ItemsSource = context.ProductCategory.ToList();
                    }
                    if (CbSupplier != null)
                    {
                        CbSupplier.ItemsSource = context.Supplier.ToList();
                    }
                    if (CbManufacturer != null)
                    {
                        CbManufacturer.ItemsSource = context.Manufacturer.ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProductData()
        {
            if (_product == null)
            {
                return;
            }

            if (TxtName != null)
            {
                TxtName.Text = _product.ProductName;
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
            if (TxtDescription != null)
            {
                TxtDescription.Text = _product.ProductDescription;
            }

            if (CbCategory != null)
            {
                CbCategory.SelectedValue = _product.CategoryID;
            }
            if (CbSupplier != null)
            {
                CbSupplier.SelectedValue = _product.SupplierID;
            }
            if (CbManufacturer != null)
            {
                CbManufacturer.SelectedValue = _product.ManufacturerID;
            }

            _originalPhotoFileName = _product.ProductPhoto;
            if (ImgProductPhoto != null)
            {
                ImgProductPhoto.Source = ImageHelper.GetProductImage(_originalPhotoFileName);
            }
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                bool? result = openFileDialog.ShowDialog();
                if (result == true)
                {
                    _tempPhotoPath = openFileDialog.FileName;
                    if (ImgProductPhoto != null)
                    {
                        ImgProductPhoto.Source = ImageHelper.GetProductImage(_tempPhotoPath);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выбора файла: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Наименование товара не может быть пустым.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CbCategory == null || CbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Выберите категорию товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CbSupplier == null || CbSupplier.SelectedValue == null)
                {
                    MessageBox.Show("Выберите поставщика товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Manufacturer resolution (editable ComboBox)
                string manufacturerText = string.Empty;
                if (CbManufacturer != null)
                {
                    if (CbManufacturer.Text != null)
                    {
                        manufacturerText = CbManufacturer.Text.Trim();
                    }
                }

                if (string.IsNullOrWhiteSpace(manufacturerText))
                {
                    MessageBox.Show("Укажите производителя товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Cost validation
                string costText = string.Empty;
                if (TxtCost != null)
                {
                    costText = TxtCost.Text.Trim();
                }

                if (!decimal.TryParse(costText, out decimal cost) || cost < 0)
                {
                    MessageBox.Show("Укажите корректную цену (число >= 0).", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Unit
                string unit = string.Empty;
                if (TxtUnit != null)
                {
                    unit = TxtUnit.Text.Trim();
                }

                if (string.IsNullOrWhiteSpace(unit))
                {
                    MessageBox.Show("Укажите единицу измерения товара.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Quantity
                string qtyText = string.Empty;
                if (TxtQuantity != null)
                {
                    qtyText = TxtQuantity.Text.Trim();
                }

                if (!int.TryParse(qtyText, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Укажите корректное количество на складе (целое число >= 0).", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Discount
                string discountText = string.Empty;
                if (TxtDiscount != null)
                {
                    discountText = TxtDiscount.Text.Trim();
                }

                if (!byte.TryParse(discountText, out byte discount) || discount > 100)
                {
                    MessageBox.Show("Укажите корректную действующую скидку (целое число от 0 до 100).", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string description = string.Empty;
                if (TxtDescription != null)
                {
                    description = TxtDescription.Text.Trim();
                }

                int categoryId = (int)CbCategory.SelectedValue;
                int supplierId = (int)CbSupplier.SelectedValue;

                using (var context = new ToyStore_KosarikovContext())
                {
                    // Find or create manufacturer
                    int manufacturerId = 0;
                    var existingManufacturer = context.Manufacturer
                        .FirstOrDefault(m => m.ManufacturerName.ToLower() == manufacturerText.ToLower());

                    if (existingManufacturer != null)
                    {
                        manufacturerId = existingManufacturer.ManufacturerID;
                    }
                    else
                    {
                        Manufacturer newManufacturer = new Manufacturer
                        {
                            ManufacturerName = manufacturerText
                        };
                        context.Manufacturer.Add(newManufacturer);
                        context.SaveChanges();
                        manufacturerId = newManufacturer.ManufacturerID;
                    }

                    string? newPhotoFileName = _originalPhotoFileName;

                    if (!string.IsNullOrWhiteSpace(_tempPhotoPath))
                    {
                        string? savedPhoto = ImageHelper.SaveResizedProductImage(_tempPhotoPath);
                        if (!string.IsNullOrWhiteSpace(savedPhoto))
                        {
                            newPhotoFileName = savedPhoto;
                            if (_isEditMode && !string.IsNullOrWhiteSpace(_originalPhotoFileName))
                            {
                                ImageHelper.DeleteProductImage(_originalPhotoFileName);
                            }
                        }
                    }

                    if (_isEditMode && _product != null)
                    {
                        var dbProduct = context.Product.FirstOrDefault(p => p.ProductArticle == _product.ProductArticle);
                        if (dbProduct != null)
                        {
                            dbProduct.ProductName = name;
                            dbProduct.CategoryID = categoryId;
                            dbProduct.SupplierID = supplierId;
                            dbProduct.ManufacturerID = manufacturerId;
                            dbProduct.ProductCost = cost;
                            dbProduct.ProductUnit = unit;
                            dbProduct.ProductQuantityInStock = quantity;
                            dbProduct.ProductDiscountCurrent = discount;
                            dbProduct.ProductDescription = description;
                            dbProduct.ProductPhoto = newPhotoFileName;
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        // Generate new Article (Max + 1)
                        int maxId = 0;
                        foreach (var p in context.Product)
                        {
                            if (int.TryParse(p.ProductArticle, out int idVal))
                            {
                                if (idVal > maxId)
                                {
                                    maxId = idVal;
                                }
                            }
                        }

                        string newArticle = (maxId + 1).ToString();

                        Product newProduct = new Product
                        {
                            ProductArticle = newArticle,
                            ProductName = name,
                            CategoryID = categoryId,
                            SupplierID = supplierId,
                            ManufacturerID = manufacturerId,
                            ProductCost = cost,
                            ProductUnit = unit,
                            ProductQuantityInStock = quantity,
                            ProductDiscountCurrent = discount,
                            ProductDescription = description,
                            ProductPhoto = newPhotoFileName
                        };
                        context.Product.Add(newProduct);
                        context.SaveChanges();
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEditMode || _product == null)
            {
                return;
            }

            try
            {
                using (var context = new ToyStore_KosarikovContext())
                {
                    bool inOrders = context.OrderProduct.Any(op => op.ProductArticle == _product.ProductArticle);
                    if (inOrders)
                    {
                        MessageBox.Show("Нельзя удалить товар, который присутствует в заказах.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    MessageBoxResult answer = MessageBox.Show("Вы действительно хотите удалить этот товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (answer != MessageBoxResult.Yes)
                    {
                        return;
                    }

                    var dbProduct = context.Product.FirstOrDefault(p => p.ProductArticle == _product.ProductArticle);
                    if (dbProduct != null)
                    {
                        string? photo = dbProduct.ProductPhoto;
                        context.Product.Remove(dbProduct);
                        context.SaveChanges();
                        ImageHelper.DeleteProductImage(photo);
                    }

                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogResult = false;
                Close();
            }
            catch (Exception)
            {
                // Ignore
            }
        }
    }
}
