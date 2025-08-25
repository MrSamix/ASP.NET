using _02_MVC.Helper;
using _02_MVC.Models;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;

namespace _02_MVC.Controllers
{
    public class CarController : Controller
    {
        public static List<Car> Cars;
        public CarController()
        {
            if (Cars == null)
            {
                Cars = Seeder.GetCars();
            }
        }
        public IActionResult Index()
        {
            return View(Cars);
        }
        public IActionResult Details(int id)
        {
            Car car = Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }
        public IActionResult Delete(int id)
        {
            Car car = Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }
            if (Cars.Remove(car))
            {
                return RedirectToAction("Index");
            }
            else
            {
                return BadRequest();
            }
        }
    }
}
