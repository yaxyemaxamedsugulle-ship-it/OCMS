using System.ComponentModel.DataAnnotations;
using OCMS2.Models;

namespace OCMS2.ViewModels
{
    public class VehicleViewModel
    {
        public int VehicleId { get; set; }

        [Required(ErrorMessage = "Lambarka gaariga waa waajib")]
        [StringLength(20)]
        [Display(Name = "Plate Number")]
        public string PlateNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Vehicle Type")]
        public VehicleType Type { get; set; }

        [Display(Name = "Status")]
        public VehicleStatus Status { get; set; } = VehicleStatus.Available;

        [Display(Name = "Last Maintenance Date")]
        [DataType(DataType.Date)]
        public DateTime? LastMaintenanceDate { get; set; }
    }
}