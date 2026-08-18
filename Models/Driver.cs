using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCMS2.Models
{
    public enum DriverStatus
    {
        Available,
        OnDelivery,
        OffDuty
    }

    public class Driver
    {
        public int DriverId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime LicenseExpiryDate { get; set; }

        public DriverStatus Status { get; set; } = DriverStatus.Available;

        public int? VehicleId { get; set; }

        [ForeignKey(nameof(VehicleId))]
        public Vehicle? Vehicle { get; set; }
    }
}