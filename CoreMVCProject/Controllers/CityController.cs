using Microsoft.AspNetCore.Mvc;
using CoreMVCProject.Models;
namespace CoreMVCProject.Controllers
{
    public class CityController : Controller
    {
        public IActionResult Index()
        {
            List<City> cities = new List<City>();
            cities.Add(new City() { CityId = 1, CityName = "Pune" });
            cities.Add(new City() { CityId = 2, CityName = "Mumbai" });
            cities.Add(new City() { CityId = 3, CityName = "Delhi" });
            cities.Add(new City() { CityId = 4, CityName = "Nashik" });
            cities.Add(new City() { CityId = 5, CityName = "Patana" });
            cities.Add(new City() { CityId = 6, CityName = "Banglore" });
            cities.Add(new City() { CityId = 7, CityName = "Solapur" });
            return View(cities);
        }
    }
}
