using System.ComponentModel.DataAnnotations;

namespace OCMS2.ViewModels
{
    public class TrackingHistoryViewModel
    {
        public int TrackingHistoryId { get; set; }

        [Required(ErrorMessage = "Fadlan dooro Shipment")]
        public int ShipmentId { get; set; }

        [Required(ErrorMessage = "Fadlan dooro Status")]
        public ShipmentStatus Status { get; set; }
       
        [StringLength(150)]
        public string? Location { get; set; }

        [StringLength(250)]
        public string? Remarks { get; set; }

        // Loo isticmaalo dropdown-ka Create form-ka
        public List<OCMS2.Models.Shipment>? ShipmentList { get; set; }
    }
}