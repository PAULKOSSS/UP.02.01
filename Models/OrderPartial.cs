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
                if (OrderProduct == null || OrderProduct.Count == 0)
                {
                    return $"Заказ №{OrderID}";
                }

                var items = OrderProduct.Select(op => $"{op.ProductArticleNavigation?.ProductName ?? op.ProductArticle} ({op.ProductCount} шт.)");
                return string.Join(", ", items);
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
                if (Status == null)
                {
                    return string.Empty;
                }

                return Status.StatusName;
            }
        }

        [NotMapped]
        public string PickupAddressDisplay
        {
            get
            {
                if (PickupPoint == null)
                {
                    return string.Empty;
                }

                return PickupPoint.FullAddress;
            }
        }
    }
}
