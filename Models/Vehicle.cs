using System.ComponentModel.DataAnnotations;

namespace OCMS2.Models
{
    public enum VehicleType
    {
        Truck,
        Van,
        Ship,
        Airplane
    }

    public enum VehicleStatus
    {
        Available,
        InUse,
        Maintenance
    }

    public class Vehicle
    {
        public int VehicleId { get; set; }

        [Required]
        [StringLength(20)]
        public string PlateNumber { get; set; } = string.Empty;

        [Required]
        public VehicleType Type { get; set; }

        public VehicleStatus Status { get; set; } = VehicleStatus.Available;

        public DateTime? LastMaintenanceDate { get; set; }
    }
}