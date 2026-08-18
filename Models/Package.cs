using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCMS2.Models
{
    public class Package
    {
        [Key]
        public int PackageId { get; set; }

        [Required]
        public int ShipmentId { get; set; }

        [ForeignKey(nameof(ShipmentId))]
        public Shipment? Shipment { get; set; }

        // ⭐ CUSUB: xiriirka Warehouse
        public int? WarehouseId { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [Required]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Weight { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Length { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Width { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Height { get; set; }

        [Required]
        [StringLength(30)]
        public string Barcode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public decimal Volume => Length * Width * Height;
    }
}