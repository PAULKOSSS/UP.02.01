using System.ComponentModel.DataAnnotations.Schema;

namespace UP._02._01.Models
{
    public partial class PickupPoint
    {
        [NotMapped]
        public string FullAddress
        {
            get
            {
                string postal = PostalCode ?? string.Empty;
                string addr = Address ?? string.Empty;
                if (!string.IsNullOrEmpty(postal))
                {
                    if (!string.IsNullOrEmpty(addr))
                    {
                        return $"{postal}, {addr}";
                    }
                    return postal;
                }
                if (!string.IsNullOrEmpty(addr))
                {
                    return addr;
                }
                return $"Пункт №{PointID}";
            }
        }
    }
}
