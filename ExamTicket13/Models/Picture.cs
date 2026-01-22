using System.ComponentModel.DataAnnotations;

namespace ExamTicket13.Models
{
    public class Picture : BaseEntity
    {
        public string ImageUrl { get; set; }

        [StringLength(100, MinimumLength = 2)]
        public string Title { get; set; }

        [StringLength(100, MinimumLength = 2)]
        public string Description { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
