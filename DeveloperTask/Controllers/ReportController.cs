using Microsoft.AspNetCore.Mvc;

namespace DeveloperTask.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
