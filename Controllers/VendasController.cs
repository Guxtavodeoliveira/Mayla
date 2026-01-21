using Microsoft.AspNetCore.Mvc; 
namespace Mayla.Controllers
{
    public class VendasController : Controller
    {
        public IActionResult index()
        {
            return View();
        }
    }
}
