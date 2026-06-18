using Microsoft.AspNetCore.Mvc;

namespace LumitecAPI.Controllers
{
    public class ListaNegraController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
