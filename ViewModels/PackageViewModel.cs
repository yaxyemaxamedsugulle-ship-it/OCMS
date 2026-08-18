using System.ComponentModel.DataAnnotations;
using OCMS2.Models;

namespace OCMS2.ViewModels
{
    public class PackageViewModel
    {
        public int PackageId { get; set; }

        [Required(ErrorMessage = "Fadlan dooro shipment")]
        [Display(Name = "Shipment")]
        public int ShipmentId { get; set; }

        [Required(ErrorMessage = "Description waa lagama maarmaan")]
        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Weight waa lagama maarmaan")]
        [Range(0.01, 100000, ErrorMessage = "Weight-ku waa in uu ka weyn yahay 0")]
        [Display(Name = "Weight (kg)")]
        public decimal Weight { get; set; }

        [Required]
        [Range(0.01, 10000, ErrorMessage = "Length-ku waa in uu ka weyn yahay 0")]
        [Display(Name = "Length (cm)")]
        public decimal Length { get; set; }

        [Required]
        [Range(0.01, 10000, ErrorMessage = "Width-ku waa in uu ka weyn yahay 0")]
        [Display(Name = "Width (cm)")]
        public decimal Width { get; set; }

        [Required]
        [Range(0.01, 10000, ErrorMessage = "Height-ku waa in uu ka weyn yahay 0")]
        [Display(Name = "Height (cm)")]
        public decimal Height { get; set; }

        public string? Barcode { get; set; }

        // Dropdown-ka Create/Edit form
        public List<Shipment>? ShipmentList { get; set; }
    }
}