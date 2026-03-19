using Microsoft.AspNetCore.Mvc;

namespace ProjetoLjG.Controllers
{
    public class LojaGameController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
