using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace PMS.Areas.frontdesk.Controllers
{
    public class RoomcomparisonController : Controller
    {
        public IActionResult roomcomparison()
        {
            return View();
        }
    }
}