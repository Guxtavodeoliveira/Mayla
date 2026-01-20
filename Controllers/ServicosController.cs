using Microsoft.AspNetCore.Mvc;

namespace Mayla.Controllers
{
    public class ServicosController : Controller
    {
        public IActionResult index()
        {
            return View();
        }
    }
}
