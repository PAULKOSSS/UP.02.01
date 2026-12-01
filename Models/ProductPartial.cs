using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;
using UP._02._01.Helpers;

namespace UP._02._01.Models
{
    public partial class Product
    {
        [NotMapped]
        public ImageSource ProductImage => ImageHelper.GetProductImage(ProductPhoto);

        [NotMapped]
        public bool HasDiscount => ProductDiscountCurrent > 0;

        [NotMapped]
        public decimal DiscountedPrice
        {
            get
            {
                if (HasDiscount)
                {
                    return Math.Round(ProductCost * (100 - ProductDiscountCurrent) / 100m, 2);
                }

                return ProductCost;
            }
        }

        [NotMapped]
        public string OriginalPriceText => $"{ProductCost:N2} руб.";

        [NotMapped]
        public string CurrentPriceText => $"{DiscountedPrice:N2} руб.";

        [NotMapped]
        public string DiscountText => HasDiscount ? $"{ProductDiscountCurrent}%" : string.Empty;

        [NotMapped]
        public Brush RowBackground
        {
            get
            {
                if (ProductQuantityInStock == 0)
                {
                    return new SolidColorBrush(Color.FromRgb(173, 216, 230)); // #ADD8E6
                }

                if (ProductDiscountCurrent > 17)
                {
                    return new SolidColorBrush(Color.FromRgb(255, 222, 173)); // #FFDEAD
                }

                return new SolidColorBrush(Colors.White);
            }
        }
    }
}
