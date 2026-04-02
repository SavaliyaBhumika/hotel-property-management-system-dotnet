using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Helpers;
using DBconnection.Model;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PMS.Controllers;

namespace PMS.Areas.housekeeping.Controllers
{
    public class HousekeepingController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private ProjectTermController _projectTermController;
        private DepartmentController _departmentController;
        private RoleController _roleController;
        private AddressController _addressController;
        private DocumentController _documentController;
        private UserController _userController;
        private IOptions<AppSettingsModel> _appSetting;

        public HousekeepingController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, ProjectTermController projectTermController, DepartmentController departmentController, RoleController roleController, AddressController addressController, DocumentController documentController, UserController userController, IOptions<AppSettingsModel> appSetting)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _projectTermController = projectTermController;
            _departmentController = departmentController;
            _roleController = roleController;
            _addressController = addressController;
            _documentController = documentController;
            _userController = userController;
            _appSetting = appSetting;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult List()
        {
            return View();
        }
        public IActionResult HousekeepingList()
        {
            return View();
        }

    } 
}