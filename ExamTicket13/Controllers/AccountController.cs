using ExamTicket13.ViewModels.AccountVMs;
using Microsoft.AspNetCore.Mvc;

namespace ExamTicket13.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegisterVM registerVM)
        {
            return View();
        }
    }
}
