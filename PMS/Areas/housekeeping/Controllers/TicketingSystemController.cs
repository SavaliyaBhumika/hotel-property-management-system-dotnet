using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace PMS.Areas.housekeeping.Controllers
{
    public class TicketingSystemController : Controller
    {
        public IActionResult TicketList()
        {
            ViewBag.lstStatus = clsCommon.GetTicketStatusSelectListItems();
            return View();
        }
    }
}