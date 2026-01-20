using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Ticket9.Models;

namespace Ticket9.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

       
    }
}
