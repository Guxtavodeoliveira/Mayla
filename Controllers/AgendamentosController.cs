using Microsoft.AspNetCore.Mvc;

namespace Mayla.Controllers
{
    public class AgendamentosController : Controller
    {
        public IActionResult index()
        {
            return View();
        }
    }
}
