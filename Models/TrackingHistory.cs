using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCMS2.Models
{
    public class TrackingHistory
    {
        public int TrackingHistoryId { get; set; }

        [Required]
        public int ShipmentId { get; set; }

        [Required]
        public ShipmentStatus Status { get; set; }

        [StringLength(150)]
        public string? Location { get; set; }

        [StringLength(250)]
        public string? Remarks { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? UpdatedBy { get; set; }

        [ForeignKey("ShipmentId")]
        public Shipment? Shipment { get; set; }
    }
}