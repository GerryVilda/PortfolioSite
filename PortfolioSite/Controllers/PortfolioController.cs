using Microsoft.AspNetCore.Mvc;

namespace PortfolioSite.Controllers
{
    public class PortfolioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string name, string email, string message)
        {
            TempData["ContactMessage"] = "Thank you for reaching out!";
            return RedirectToAction("Index");
        }
    }
}
