using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace PMS.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult ErrorPage404()
        {
            return View();

        }
    }
}