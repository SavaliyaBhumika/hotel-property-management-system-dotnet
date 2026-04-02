using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace PMS.Areas.backoffice.Controllers
{
    public class AccountDashboardController : Controller
    {
        public IActionResult AccountDashboard()
        {
            return View();
        }
    }
}