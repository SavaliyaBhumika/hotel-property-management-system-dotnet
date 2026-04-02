using System.Collections.Generic;
using System.Linq;
using DBconnection.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PMS.Controllers;

namespace PMS.Areas.frontdesk.Controllers
{
    public class CheckOutController : Controller
    {
        private ProjectTermController _projectTermController;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CheckOutController(ProjectTermController projectTermController, IHttpContextAccessor httpContextAccessor)
        {
            _projectTermController = projectTermController;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult List()
        {
            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP", "").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            return View();
        }
    }
}