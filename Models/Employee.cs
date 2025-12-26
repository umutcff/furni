using System.ComponentModel.DataAnnotations;
using Furni_AppMPA101.Models.BaseModels;

namespace Furni_AppMPA101.Models
{
    public class Employee:BaseEntity
    {
        
        [Required]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [Required]
        public string Position {  get; set; }
        public string Description { get; set; }
        public string ImageName {  get; set; }
        [Required]
        public string ImageUrl { get; set; }
    }
}
