using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;
using UP._02._01.Helpers;

namespace UP._02._01.Models
{
    public partial class Product
    {
        [NotMapped]
        public ImageSource? ProductImage
        {
            get
            {
                return ImageHelper.LoadImage(ProductPhoto);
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
        public decimal DiscountedPrice
        {
            get
            {
                if (ProductDiscountCurrent <= 0)
                {
                    return ProductCost;
                }

                decimal discountAmount = ProductCost * ProductDiscountCurrent / 100m;
                return Math.Round(ProductCost - discountAmount, 2);
            }
        }

        [NotMapped]
        public string FormattedCost
        {
            get
            {
                return $"{ProductCost:N2} руб.";
            }
        }

        [NotMapped]
        public string FormattedDiscountedPrice
        {
            get
            {
                return $"{DiscountedPrice:N2} руб.";
            }
        }

        [NotMapped]
        public string DiscountText
        {
            get
            {
                if (ProductDiscountCurrent <= 0)
                {
                    return string.Empty;
                }

                return $"{ProductDiscountCurrent}%";
            }
        }

        [NotMapped]
        public Brush RowBackground
        {
            get
            {
                if (ProductQuantityInStock == 0)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ADD8E6"));
                }

                if (ProductDiscountCurrent > 12)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F4A460"));
                }

                return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF"));
            }
        }
    }
}
