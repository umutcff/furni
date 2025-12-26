using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Furni_AppMPA101.Models.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace Furni_AppMPA101.Models
{
    public class Product:BaseEntity
    {
       
        [MinLength(3)]
        [MaxLength(32)]
        public string Name { get; set; }
        [Precision(10,2)]
        public decimal Price {  get; set; }
        public string ImageName {  get; set; }
        [Required]
        public string ImageUrl {  get; set; }
    }
}
