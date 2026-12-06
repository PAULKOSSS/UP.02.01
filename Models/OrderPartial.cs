using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace UP._02._01.Models
{
    public partial class Order
    {
        [NotMapped]
        public string OrderArticleDisplay
        {
            get
            {
                if (OrderProduct == null)
                {
                    return $"Заказ №{OrderID}";
                }

                if (!OrderProduct.Any())
                {
                    return $"Заказ №{OrderID}";
                }

                var items = OrderProduct.Select(op =>
                {
                    string article = op.ProductArticle ?? string.Empty;
                    int count = op.ProductCount;
                    string name = string.Empty;
                    if (op.ProductArticleNavigation != null)
                    {
                        name = op.ProductArticleNavigation.ProductName ?? string.Empty;
                    }

                    if (!string.IsNullOrEmpty(name))
                    {
                        return $"{name} ({article}) x {count}";
                    }
                    return $"{article} x {count}";
                });

                return string.Join("; ", items);
            }
        }

        [NotMapped]
        public string OrderDateDisplay
        {
            get
            {
                return OrderDate.ToString("dd.MM.yyyy");
            }
        }

        [NotMapped]
        public string DeliveryDateDisplay
        {
            get
            {
                return OrderDeliveryDate.ToString("dd.MM.yyyy");
            }
        }

        [NotMapped]
        public string StatusDisplay
        {
            get
            {
                if (Status != null)
                {
                    return Status.StatusName ?? string.Empty;
                }
                return string.Empty;
            }
        }

        [NotMapped]
        public string PickupAddressDisplay
        {
            get
            {
                if (PickupPoint != null)
                {
                    return PickupPoint.FullAddress;
                }
                return string.Empty;
            }
        }
    }
}
