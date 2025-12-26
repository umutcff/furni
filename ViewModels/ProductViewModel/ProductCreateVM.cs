using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Furni_AppMPA101.ViewModels.ProductViewModel
{
    public class ProductCreateVM
    {
       
        [MinLength(3)]
        [MaxLength(32)]
        public string Name { get; set; }
        [Precision(10,2)]
        public decimal Price { get; set; }
        public IFormFile Image { get; set; }
    }
}
