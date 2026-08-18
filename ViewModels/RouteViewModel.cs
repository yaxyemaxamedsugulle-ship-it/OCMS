using System.ComponentModel.DataAnnotations;
using OCMS2.Models;

namespace OCMS2.ViewModels
{
    public class RouteViewModel
    {
        public int RouteId { get; set; }

        [Required(ErrorMessage = "Origin waa waajib")]
        [StringLength(150)]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination waa waajib")]
        [StringLength(150)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        [Range(0.1, 100000, ErrorMessage = "Distance waa inuu ka weyn yahay 0")]
        [Display(Name = "Distance (km)")]
        public decimal DistanceKm { get; set; }

        [Required]
        [Range(0.1, 1000, ErrorMessage = "Estimated Time waa inuu ka weyn yahay 0")]
        [Display(Name = "Estimated Time (hours)")]
        public decimal EstimatedTimeHours { get; set; }

        [Display(Name = "Status")]
        public RouteStatus Status { get; set; } = RouteStatus.Active;
    }
}