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
                if (string.IsNullOrWhiteSpace(PostalCode))
                {
                    return Address ?? string.Empty;
                }

                if (string.IsNullOrWhiteSpace(Address))
                {
                    return PostalCode;
                }

                return $"{PostalCode}, {Address}";
            }
        }
    }
}
