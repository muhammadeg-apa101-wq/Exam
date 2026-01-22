namespace ExamTicket13.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }

        public ICollection<Picture> Pictures { get; set; }
    }
}
