using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;
using System.Windows.Media;
using UP._02._01.Helpers;

namespace UP._02._01.Models
{
    public partial class Product
    {
        [NotMapped]
        public string DisplayProductUnit
        {
            get
            {
                if (ProductUnit == null)
                {
                    return "шт.";
                }
                return ProductUnit;
            }
        }

        [NotMapped]
        public string DisplayProductDescription
        {
            get
            {
                if (ProductDescription == null)
                {
                    return string.Empty;
                }
                return ProductDescription;
            }
        }

        [NotMapped]
        public string CategoryName
        {
            get
            {
                if (Category == null)
                {
                    return "Без категории";
                }
                if (Category.CategoryName == null)
                {
                    return "Без категории";
                }
                return Category.CategoryName;
            }
        }

        [NotMapped]
        public string ManufacturerName
        {
            get
            {
                if (Manufacturer == null)
                {
                    return "Не указан";
                }
                if (Manufacturer.ManufacturerName == null)
                {
                    return "Не указан";
                }
                return Manufacturer.ManufacturerName;
            }
        }

        [NotMapped]
        public string SupplierName
        {
            get
            {
                if (Supplier == null)
                {
                    return "Не указан";
                }
                if (Supplier.SupplierName == null)
                {
                    return "Не указан";
                }
                return Supplier.SupplierName;
            }
        }

        [NotMapped]
        public ImageSource PhotoImage
        {
            get
            {
                return ImageHelper.LoadProductImage(ProductPhoto);
            }
        }

        [NotMapped]
        public bool HasDiscount
        {
            get
            {
                if (ProductDiscountCurrent > 0)
                {
                    return true;
                }
                return false;
            }
        }

        [NotMapped]
        public Visibility HasDiscountVisibility
        {
            get
            {
                if (ProductDiscountCurrent > 0)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        [NotMapped]
        public decimal FinalCost
        {
            get
            {
                if (ProductDiscountCurrent <= 0)
                {
                    return ProductCost;
                }
                decimal discountMultiplier = (decimal)(100 - ProductDiscountCurrent) / 100m;
                return Math.Round(ProductCost * discountMultiplier, 2);
            }
        }

        [NotMapped]
        public string DisplayBaseCost
        {
            get
            {
                return ProductCost.ToString("N2") + " руб.";
            }
        }

        [NotMapped]
        public string DisplayFinalCost
        {
            get
            {
                return FinalCost.ToString("N2") + " руб.";
            }
        }

        [NotMapped]
        public string DisplayDiscount
        {
            get
            {
                return ProductDiscountCurrent.ToString() + "%";
            }
        }

        [NotMapped]
        public Brush CardBackground
        {
            get
            {
                if (ProductQuantityInStock == 0)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#808080"));
                }
                if (ProductDiscountCurrent > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#483D8B"));
                }
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
            }
        }

        [NotMapped]
        public Brush InnerContentBackground
        {
            get
            {
                if (ProductQuantityInStock == 0)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0E0E0"));
                }
                if (ProductDiscountCurrent > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#483D8B"));
                }
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
            }
        }

        [NotMapped]
        public Brush TextColor
        {
            get
            {
                if (ProductQuantityInStock == 0 || ProductDiscountCurrent > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
                }
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
            }
        }

        [NotMapped]
        public Brush DescriptionColor
        {
            get
            {
                if (ProductQuantityInStock == 0 || ProductDiscountCurrent > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0E0E0"));
                }
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#555555"));
            }
        }

        [NotMapped]
        public Brush BaseCostColor
        {
            get
            {
                if (ProductQuantityInStock == 0 || ProductDiscountCurrent > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF6B6B"));
                }
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF0000"));
            }
        }

        [NotMapped]
        public Brush FinalCostColor
        {
            get
            {
                if (ProductQuantityInStock == 0 || ProductDiscountCurrent > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFD700"));
                }
                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#000000"));
            }
        }
    }
}
