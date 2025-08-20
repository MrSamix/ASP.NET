using System.Diagnostics;
using _01_Intro.Models;
using Microsoft.AspNetCore.Mvc;

namespace _01_Intro.Controllers
{
    public class ArtistController : Controller
    {
        private readonly ILogger<ArtistController> _logger;

        public ArtistController(ILogger<ArtistController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Biography()
        {
            return View();
        }

        public IActionResult Living()
        {
            return View();
        }

        public IActionResult Pictures()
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
