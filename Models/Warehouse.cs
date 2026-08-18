using System.ComponentModel.DataAnnotations;

namespace OCMS2.Models
{
    public class Warehouse
    {
        public int WarehouseId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Capacity waa in ay ka weyn tahay 0")]
        public int Capacity { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active";
    }
}