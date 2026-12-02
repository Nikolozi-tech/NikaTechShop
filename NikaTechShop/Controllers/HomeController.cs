using Microsoft.AspNetCore.Mvc;
using NikaTechShop.Models;
using System.Diagnostics;

namespace NikaTechShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() // This method handles the request for the home page and returns the corresponding view.
        {
            return View();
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
