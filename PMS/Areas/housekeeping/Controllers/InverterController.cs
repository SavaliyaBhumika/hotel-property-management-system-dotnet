using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace PMS.Areas.housekeeping.Controllers
{
    public class InverterController : Controller
    {
        public IActionResult hkproomitemList()
        {
            return View();
        }
    }
}