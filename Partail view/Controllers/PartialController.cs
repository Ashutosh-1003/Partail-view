using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Partail_view.Models;
using System.Data;

namespace Partail_view.Controllers
{


    public class PartialController : Controller
    {

        [OutputCache(Duration = 120)]
        public IActionResult Index()
        {

            throw new Exception("Something went wrong!");

            return View();
        }

        public IActionResult actionResult()
        {
            return View();
        }
    }
}

     