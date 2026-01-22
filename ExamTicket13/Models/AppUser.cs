using Microsoft.AspNetCore.Identity;

namespace ExamTicket13.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
