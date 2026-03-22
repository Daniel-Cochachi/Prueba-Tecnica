using Microsoft.AspNetCore.Mvc;

namespace practica.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Perfil");
            }
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
