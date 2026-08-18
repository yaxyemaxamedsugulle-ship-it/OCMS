using System.ComponentModel.DataAnnotations;

namespace OCMS2.ViewModels
{
    public class CategoryViewModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Magaca category-ga waa lagama maarmaan")]
        [StringLength(100, ErrorMessage = "Magacu waa inuusan ka badnaan 100 xaraf")]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Sharraxaadu waa inuusan ka badnaan 250 xaraf")]
        public string? Description { get; set; }
    }
}