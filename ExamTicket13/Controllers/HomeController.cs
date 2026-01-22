using ExamTicket13.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamTicket13.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var picture = await _context.Pictures.Where(m => !m.IsDeleted).Include(c => c.Category).ToListAsync();

            return View(picture);

        }

    }
}
