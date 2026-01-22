using ExamTicket13.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamTicket13.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PictureController : Controller
    {
        private readonly AppDbContext _context;
        public PictureController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var picture = await _context.Pictures.Where(m => !m.IsDeleted).Include(c => c.Category).ToListAsync();

            return View(picture);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExamTicket13.Models.Picture picture)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            await _context.Pictures.AddAsync(picture);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



    }

}

