using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCMS2.Models
{
    public enum DeliveryStatus
    {
        Scheduled,
        OutForDelivery,
        Delivered,
        Failed
    }

    public class Delivery
    {
        public int DeliveryId { get; set; }

        [Required]
        public int ShipmentId { get; set; }

        [ForeignKey(nameof(ShipmentId))]
        public Shipment? Shipment { get; set; }

        public int? DriverId { get; set; }

        [ForeignKey(nameof(DriverId))]
        public Driver? Driver { get; set; }

        public int? VehicleId { get; set; }

        [ForeignKey(nameof(VehicleId))]
        public Vehicle? Vehicle { get; set; }

        public int? RouteId { get; set; }

        [ForeignKey(nameof(RouteId))]
        public OCMS2.Models.Route? Route { get; set; }

        [Required]
        public DateTime ScheduledDate { get; set; }

        public DateTime? DeliveredDate { get; set; }

        [StringLength(100)]
        public string? ReceiverName { get; set; }

        [StringLength(10)]
        public string? OTP { get; set; }

        public bool SignatureConfirmed { get; set; } = false;

        [StringLength(300)]
        public string? DeliveryNotes { get; set; }

        public DeliveryStatus Status { get; set; } = DeliveryStatus.Scheduled;
    }
}