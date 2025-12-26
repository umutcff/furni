using System.ComponentModel.DataAnnotations;
using Furni_AppMPA101.Models.BaseModels;

namespace Furni_AppMPA101.Models
{
    public class Blog:BaseEntity
    {
      
        [Required]
        public string Tittle { get; set; }
        [MaxLength(64)]
        [MinLength(3)]
        public string Text { get; set; }
        [Required]
        public int EmployeeId {  get; set; }
        public Employee? Employee { get; set; }
        public DateTime PostedDate {  get; set; }
        public string ImageName {  get; set; }
        [Required]
        public string ImageUrl { get; set; }
    }
}
