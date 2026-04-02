using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PMS.Helper;

namespace PMS.Controllers
{
    public class ControlINumberController : BaseController
    {
        public IActionResult Controlnumber(string CompanyID, string PropertyID)
        {
            return View();
        }

        
    }
}