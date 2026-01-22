using ExamTicket13.Data;
using ExamTicket13.ViewModels.CategoryVMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamTicket13.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();

            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryVM createCategoryVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            var category = new ExamTicket13.Models.Category
            {
                Name = createCategoryVM.Name
            };
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            var detailCategoryVM = new DetailCategoryVM
            {
                Id = category.Id,
                Name = category.Name
            };
            return View(detailCategoryVM);
        }

        public async Task<IActionResult> Edit(int id) 
        {

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            var editCategoryVM = new EditCategoryVM
            {
                Id = category.Id,
                Name = category.Name
            };
            return View(editCategoryVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditCategoryVM request)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            category.Name = request.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Info(int id) 
        {

            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            var infoCategoryVM = new InfoCategoryVM
            {
                Id = category.Id,
                Name = category.Name
            };
            return View(infoCategoryVM);

        }


    }
}
