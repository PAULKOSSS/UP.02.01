using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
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
        private string? _productArticle;
        private Product? _currentProduct;
        private string? _selectedSourcePhotoPath;
        private string? _currentPhotoName;

        public ProductEditWindow(string? productArticle = null)
        {
            InitializeComponent();
            _productArticle = productArticle;
            LoadComboBoxes();
            InitMode();
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    CmbCategory.ItemsSource = context.ProductCategory.OrderBy(c => c.CategoryName).ToList();
                    CmbCategory.DisplayMemberPath = "CategoryName";
                    CmbCategory.SelectedValuePath = "CategoryID";

                    CmbManufacturer.ItemsSource = context.Manufacturer.OrderBy(m => m.ManufacturerName).ToList();
                    CmbManufacturer.DisplayMemberPath = "ManufacturerName";
                    CmbManufacturer.SelectedValuePath = "ManufacturerID";

                    CmbSupplier.ItemsSource = context.Supplier.OrderBy(s => s.SupplierName).ToList();
                    CmbSupplier.DisplayMemberPath = "SupplierName";
                    CmbSupplier.SelectedValuePath = "SupplierID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке справочников из базы данных:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitMode()
        {
            try
            {
                if (string.IsNullOrEmpty(_productArticle))
                {
                    Title = "Добавление товара — ООО «ВелосипедДрайв»";
                    if (TxtWindowTitle != null)
                    {
                        TxtWindowTitle.Text = "Добавление нового товара";
                    }
                    StackPanelArticle.Visibility = Visibility.Collapsed;
                    BtnDelete.Visibility = Visibility.Collapsed;
                    
                    _currentProduct = new Product();
                    _currentProduct.ProductUnit = "шт.";
                    _currentProduct.ProductQuantityInStock = 0;
                    _currentProduct.ProductDiscountCurrent = 0;
                    _currentProduct.ProductCost = 0m;
                    _currentProduct.ProductPhoto = "picture.png";

                    TxtUnit.Text = "шт.";
                    TxtQuantityInStock.Text = "0";
                    TxtDiscount.Text = "0";
                    TxtCost.Text = "0";
                    ImgPhoto.Source = ImageHelper.LoadProductImage("picture.png");
                }
                else
                {
                    Title = "Редактирование товара — ООО «ВелосипедДрайв»";
                    if (TxtWindowTitle != null)
                    {
                        TxtWindowTitle.Text = "Редактирование товара";
                    }
                    StackPanelArticle.Visibility = Visibility.Visible;
                    BtnDelete.Visibility = Visibility.Visible;

                    using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                    {
                        _currentProduct = context.Product
                            .Include(p => p.Category)
                            .Include(p => p.Manufacturer)
                            .Include(p => p.Supplier)
                            .FirstOrDefault(p => p.ProductArticle == _productArticle);
                    }

                    if (_currentProduct == null)
                    {
                        MessageBox.Show("Товар не найден в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        Close();
                        return;
                    }

                    TxtArticle.Text = _currentProduct.ProductArticle;
                    TxtProductName.Text = _currentProduct.ProductName;
                    TxtDescription.Text = _currentProduct.ProductDescription;
                    TxtCost.Text = _currentProduct.ProductCost.ToString("F2");
                    TxtUnit.Text = _currentProduct.ProductUnit;
                    TxtQuantityInStock.Text = _currentProduct.ProductQuantityInStock.ToString();
                    TxtDiscount.Text = _currentProduct.ProductDiscountCurrent.ToString();

                    if (_currentProduct.CategoryID > 0)
                    {
                        CmbCategory.SelectedValue = _currentProduct.CategoryID;
                    }
                    if (_currentProduct.ManufacturerID > 0)
                    {
                        CmbManufacturer.SelectedValue = _currentProduct.ManufacturerID;
                        if (CmbManufacturer.SelectedItem == null && _currentProduct.Manufacturer != null)
                        {
                            CmbManufacturer.Text = _currentProduct.Manufacturer.ManufacturerName;
                        }
                    }
                    if (_currentProduct.SupplierID > 0)
                    {
                        CmbSupplier.SelectedValue = _currentProduct.SupplierID;
                    }

                    _currentPhotoName = _currentProduct.ProductPhoto;
                    ImgPhoto.Source = ImageHelper.LoadProductImage(_currentPhotoName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при инициализации формы товара:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (openFileDialog.ShowDialog() == true)
                {
                    _selectedSourcePhotoPath = openFileDialog.FileName;
                    BitmapImage tempBitmap = new BitmapImage();
                    tempBitmap.BeginInit();
                    tempBitmap.CacheOption = BitmapCacheOption.OnLoad;
                    tempBitmap.UriSource = new Uri(_selectedSourcePhotoPath, UriKind.Absolute);
                    tempBitmap.EndInit();
                    tempBitmap.Freeze();
                    ImgPhoto.Source = tempBitmap;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выборе изображения:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_currentProduct == null)
            {
                return;
            }

            string productName = TxtProductName.Text;
            if (productName != null)
            {
                productName = productName.Trim();
            }
            else
            {
                productName = string.Empty;
            }

            if (string.IsNullOrEmpty(productName))
            {
                MessageBox.Show("Введите наименование товара!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию товара!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string manufacturerText = CmbManufacturer.Text;
            if (manufacturerText != null)
            {
                manufacturerText = manufacturerText.Trim();
            }
            else
            {
                manufacturerText = string.Empty;
            }

            if (string.IsNullOrEmpty(manufacturerText) && CmbManufacturer.SelectedItem == null)
            {
                MessageBox.Show("Укажите или выберите производителя товара!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CmbSupplier.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика товара!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string costText = TxtCost.Text;
            if (costText != null)
            {
                costText = costText.Trim().Replace('.', ',');
            }
            else
            {
                costText = string.Empty;
            }

            if (!decimal.TryParse(costText, out decimal cost) || cost < 0)
            {
                MessageBox.Show("Некорректная цена! Введите число больше или равное 0.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string unitText = TxtUnit.Text;
            if (unitText != null)
            {
                unitText = unitText.Trim();
            }
            else
            {
                unitText = "шт.";
            }

            if (string.IsNullOrEmpty(unitText))
            {
                unitText = "шт.";
            }

            string qtyText = TxtQuantityInStock.Text;
            if (qtyText != null)
            {
                qtyText = qtyText.Trim();
            }
            else
            {
                qtyText = "0";
            }

            if (!int.TryParse(qtyText, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Некорректное количество на складе! Введите целое число `>= 0`.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string discText = TxtDiscount.Text;
            if (discText != null)
            {
                discText = discText.Trim();
            }
            else
            {
                discText = "0";
            }

            if (!byte.TryParse(discText, out byte discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Некорректная скидка! Введите целое число от 0 до 100.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    Manufacturer? manufacturer = null;
                    if (CmbManufacturer.SelectedItem is Manufacturer selectedMan)
                    {
                        manufacturer = context.Manufacturer.Find(selectedMan.ManufacturerID);
                    }
                    if (manufacturer == null && !string.IsNullOrEmpty(manufacturerText))
                    {
                        manufacturer = context.Manufacturer.FirstOrDefault(m => m.ManufacturerName.ToLower() == manufacturerText.ToLower());
                        if (manufacturer == null)
                        {
                            manufacturer = new Manufacturer { ManufacturerName = manufacturerText };
                            context.Manufacturer.Add(manufacturer);
                            context.SaveChanges();
                        }
                    }

                    if (manufacturer == null)
                    {
                        MessageBox.Show("Не удалось определить производителя.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    ProductCategory? category = CmbCategory.SelectedItem as ProductCategory;
                    Supplier? supplier = CmbSupplier.SelectedItem as Supplier;

                    if (category == null || supplier == null)
                    {
                        MessageBox.Show("Выберите категорию и поставщика из списка.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string? newSavedPhotoName = null;
                    if (!string.IsNullOrEmpty(_selectedSourcePhotoPath))
                    {
                        newSavedPhotoName = ImageHelper.SaveProductImage(_selectedSourcePhotoPath);
                    }

                    if (string.IsNullOrEmpty(_productArticle))
                    {
                        string generatedArticle = GenerateNewArticle(context);
                        Product newProduct = new Product
                        {
                            ProductArticle = generatedArticle,
                            ProductName = productName,
                            ProductDescription = TxtDescription.Text?.Trim(),
                            CategoryID = category.CategoryID,
                            ManufacturerID = manufacturer.ManufacturerID,
                            SupplierID = supplier.SupplierID,
                            ProductCost = cost,
                            ProductUnit = unitText,
                            ProductQuantityInStock = quantity,
                            ProductDiscountCurrent = discount,
                            ProductPhoto = string.IsNullOrEmpty(newSavedPhotoName) ? "picture.png" : newSavedPhotoName
                        };

                        context.Product.Add(newProduct);
                        context.SaveChanges();
                        MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        Product? dbProduct = context.Product.Find(_productArticle);
                        if (dbProduct == null)
                        {
                            MessageBox.Show("Товар не найден в базе данных для обновления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        string? oldPhoto = dbProduct.ProductPhoto;

                        dbProduct.ProductName = productName;
                        dbProduct.ProductDescription = TxtDescription.Text?.Trim();
                        dbProduct.CategoryID = category.CategoryID;
                        dbProduct.ManufacturerID = manufacturer.ManufacturerID;
                        dbProduct.SupplierID = supplier.SupplierID;
                        dbProduct.ProductCost = cost;
                        dbProduct.ProductUnit = unitText;
                        dbProduct.ProductQuantityInStock = quantity;
                        dbProduct.ProductDiscountCurrent = discount;

                        if (!string.IsNullOrEmpty(newSavedPhotoName))
                        {
                            dbProduct.ProductPhoto = newSavedPhotoName;
                        }

                        context.SaveChanges();

                        if (!string.IsNullOrEmpty(newSavedPhotoName) && !string.IsNullOrEmpty(oldPhoto) && oldPhoto != newSavedPhotoName)
                        {
                            bool isOldPhotoUsed = context.Product.Any(p => p.ProductPhoto == oldPhoto);
                            if (!isOldPhotoUsed)
                            {
                                ImageHelper.DeleteProductImage(oldPhoto);
                            }
                        }

                        MessageBox.Show("Изменения успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении товара в базу данных:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GenerateNewArticle(BikeDrive_KosarikovContext context)
        {
            try
            {
                var articles = context.Product.Select(p => p.ProductArticle).ToList();
                int maxNum = 0;
                foreach (var art in articles)
                {
                    if (string.IsNullOrWhiteSpace(art))
                    {
                        continue;
                    }
                    string digits = new string(art.Where(char.IsDigit).ToArray());
                    if (int.TryParse(digits, out int num))
                    {
                        if (num > maxNum)
                        {
                            maxNum = num;
                        }
                    }
                }
                int nextNum = maxNum + 1;
                return "BD" + nextNum.ToString("D4");
            }
            catch (Exception)
            {
                return "BD" + new Random().Next(1000, 9999).ToString();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_productArticle))
            {
                return;
            }

            try
            {
                using (BikeDrive_KosarikovContext context = new BikeDrive_KosarikovContext())
                {
                    bool isUsed = context.OrderProduct.Any(op => op.ProductArticle == _productArticle);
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

                    Product? prod = context.Product.Find(_productArticle);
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
                        DialogResult = true;
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении товара:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
