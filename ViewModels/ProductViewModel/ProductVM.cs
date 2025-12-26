using Microsoft.EntityFrameworkCore;

namespace Furni_AppMPA101.ViewModels.ProductViewModel
{
    public class ProductVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreadetTime { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
