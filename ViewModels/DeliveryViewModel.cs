using System.ComponentModel.DataAnnotations;
using OCMS2.Models;

namespace OCMS2.ViewModels
{
    public class DeliveryViewModel
    {
        public int DeliveryId { get; set; }

        [Required(ErrorMessage = "Shipment waa waajib")]
        [Display(Name = "Shipment")]
        public int ShipmentId { get; set; }

        [Display(Name = "Driver")]
        public int? DriverId { get; set; }

        [Display(Name = "Vehicle")]
        public int? VehicleId { get; set; }

        [Display(Name = "Route")]
        public int? RouteId { get; set; }

        [Required]
        [Display(Name = "Scheduled Date")]
        [DataType(DataType.Date)]
        public DateTime ScheduledDate { get; set; } = DateTime.Now;

        [Display(Name = "Delivered Date")]
        [DataType(DataType.Date)]
        public DateTime? DeliveredDate { get; set; }

        [StringLength(100)]
        [Display(Name = "Receiver Name")]
        public string? ReceiverName { get; set; }

        [StringLength(10)]
        [Display(Name = "OTP")]
        public string? OTP { get; set; }

        [Display(Name = "Signature Confirmed")]
        public bool SignatureConfirmed { get; set; }

        [StringLength(300)]
        [Display(Name = "Notes")]
        public string? DeliveryNotes { get; set; }

        [Display(Name = "Status")]
        public DeliveryStatus Status { get; set; } = DeliveryStatus.Scheduled;
    }
}