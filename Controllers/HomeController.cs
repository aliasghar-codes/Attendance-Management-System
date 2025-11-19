using AMS.Data;
using AMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AMS.Controllers
{
    public class HomeController : Controller
    {

        public IActionResult Index()
        {
            if (Request.Cookies.ContainsKey("UserSession"))
            {
                ViewData["IsLoggedIn"] = true;
                return View();
            }
            else
            {
                ViewData["IsLoggedIn"] = false;
                return View();
            }
            
        }

        [Route("signup")]
        public IActionResult Signup()
        {
            return View();
        }

        [Route("login")]
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
