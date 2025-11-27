using System.Diagnostics;
using Agedemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace Agedemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
		
		public IActionResult Index()
		{
			return View();
		}
		[HttpPost]
        public IActionResult Index(Agedata a)
        {
            ViewBag.res = a.getage;
            return View(a);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
