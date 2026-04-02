using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace PMS.Areas.backoffice.Controllers
{
    public class TicketingSystemController : Controller
    {
        public IActionResult List()
        {
            ViewBag.lstStatus = clsCommon.GetTicketStatusSelectListItems();
            return View();
        }
    }
}