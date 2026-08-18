using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCMS2.Models
{
    public enum RouteStatus
    {
        Active,
        Inactive
    }

    public class Route
    {
        public int RouteId { get; set; }

        [Required]
        [StringLength(150)]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Destination { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal DistanceKm { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal EstimatedTimeHours { get; set; }

        public RouteStatus Status { get; set; } = RouteStatus.Active;
    }
}