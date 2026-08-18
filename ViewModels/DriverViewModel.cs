using System.ComponentModel.DataAnnotations;
using OCMS2.Models;

namespace OCMS2.ViewModels
{
    public class DriverViewModel
    {
        public int DriverId { get; set; }

        [Required(ErrorMessage = "Magaca waa waajib")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [Display(Name = "License Number")]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "License Expiry")]
        public DateTime LicenseExpiryDate { get; set; }

        [Display(Name = "Status")]
        public DriverStatus Status { get; set; } = DriverStatus.Available;

        [Display(Name = "Assigned Vehicle")]
        public int? VehicleId { get; set; }
    }
}