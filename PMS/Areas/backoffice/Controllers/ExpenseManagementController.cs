using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace PMS.Areas.backoffice.Controllers
{
    public class ExpenseManagementController : Controller
    {
        public IActionResult VendorList()
        {
            ViewBag.lstVendorBusinessDomainTerm = clsCommon.GetVendorBusinessDomainTermItems();
            ViewBag.lstVendorStatus = clsCommon.GetVendorStatusListItems();
            return View();
        }

        public IActionResult GereralBillList()
        {
            return View();
        }

        public IActionResult PurchaseorderList()
        {
            return View();
        }

    }
}