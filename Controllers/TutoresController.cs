using System.Diagnostics;
using Mayla.Models;
using Microsoft.AspNetCore.Mvc;

namespace Mayla.Controllers
{
    public class TutoresController : Controller
    {
        public IActionResult index()
        {
            return View();
        }    
  
        public IActionResult Create()
        {
            return View();
        }

    }

}
