using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerRestaurantSystem.Controllers
{
    public class HomeController : Controller
    {

        [Authorize(Roles ="Admin")]
        public IActionResult Index()
        {
            return View();
        }

      
    }
}
