namespace Furni_AppMPA101.Models.BaseModels
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreadetTime { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
