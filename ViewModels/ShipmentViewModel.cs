
using System.ComponentModel.DataAnnotations;
using OCMS2.Models;

namespace OCMS2.ViewModels
{
    public class ShipmentViewModel
    {
        public int ShipmentId { get; set; }

        public string TrackingNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Fadlan dooro customer")]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Fadlan dooro category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Origin waa lagama maarmaan")]
        [StringLength(150)]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Destination waa lagama maarmaan")]
        [StringLength(150)]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "Miisaanka waa lagama maarmaan")]
        [Range(0.01, 100000, ErrorMessage = "Miisaanku waa in uu ka weyn yahay 0")]
        [Display(Name = "Weight (kg)")]
        public decimal Weight { get; set; }

        public ShipmentStatus Status { get; set; } = ShipmentStatus.Pending;

        [Display(Name = "Estimated Delivery Date")]
        [DataType(DataType.Date)]
        public DateTime? EstimatedDeliveryDate { get; set; }

        // Dropdown-yada Create/Edit forms-ka
        public List<Customer>? CustomerList { get; set; }
        public List<Category>? CategoryList { get; set; }
    }
}