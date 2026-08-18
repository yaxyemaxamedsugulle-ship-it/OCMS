using System.ComponentModel.DataAnnotations;

namespace OCMS2.ViewModels
{
    public class WarehouseViewModel
    {
        public int WarehouseId { get; set; }

        [Required(ErrorMessage = "Magaca bakhaarka waa waajib")]
        [StringLength(150)]
        [Display(Name = "Warehouse Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Goobta waa waajib")]
        [StringLength(250)]
        [Display(Name = "Location")]
        public string Location { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Capacity waa in ay ka weyn tahay 0")]
        [Display(Name = "Capacity (packages)")]
        public int Capacity { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; } = "Active";

        // Ma database-ka ka socoto — waxaan si live ah u xisaabinaynaa Service-ka
        public int CurrentPackageCount { get; set; }
    }
}