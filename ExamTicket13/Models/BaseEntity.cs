using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ExamTicket13.Models
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
    }
}
