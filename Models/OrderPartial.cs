using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace UP._02._01.Models
{
    public partial class Order
    {
        [NotMapped]
        public string OrderArticlesText
        {
            get
            {
                if (OrderProduct == null)
                {
                    return "Нет товаров";
                }
                if (OrderProduct.Count == 0)
                {
                    return "Нет товаров";
                }
                List<string> parts = new List<string>();
                foreach (OrderProduct op in OrderProduct)
                {
                    if (op != null)
                    {
                        string article = op.ProductArticle ?? string.Empty;
                        int count = op.ProductCount;
                        parts.Add(article + " (" + count + " шт.)");
                    }
                }
                if (parts.Count == 0)
                {
                    return "Нет товаров";
                }
                return string.Join(", ", parts);
            }
        }

        [NotMapped]
        public string PickupPointFullAddress
        {
            get
            {
                if (PickupPoint == null)
                {
                    return "Не указан";
                }
                string postal = PickupPoint.PostalCode ?? string.Empty;
                string addr = PickupPoint.Address ?? string.Empty;
                if (string.IsNullOrEmpty(postal))
                {
                    return addr;
                }
                return postal + ", " + addr;
            }
        }

        [NotMapped]
        public string StatusName
        {
            get
            {
                if (Status == null)
                {
                    return "Не указан";
                }
                if (string.IsNullOrEmpty(Status.StatusName))
                {
                    return "Не указан";
                }
                return Status.StatusName;
            }
        }

        [NotMapped]
        public string OrderDateText
        {
            get
            {
                return OrderDate.ToString("dd.MM.yyyy");
            }
        }

        [NotMapped]
        public string OrderDeliveryDateText
        {
            get
            {
                return OrderDeliveryDate.ToString("dd.MM.yyyy");
            }
        }
    }
}
