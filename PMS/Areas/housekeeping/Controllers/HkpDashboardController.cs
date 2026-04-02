using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace PMS.Areas.housekeeping.Controllers
{
    public class HkpDashboardController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;

        public HkpDashboardController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
           
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public PartialViewResult ResrvationRoomList()
        {
            return PartialView("_ResrvationRoomList");
        }

        public IActionResult hkpsectionsList()
        {
            return View();
        }

        public IActionResult hkpsections(string companyID, string propertyID, string HKPSectionID, bool isNew,string sectionManegerId = null)
        {
            hkpsectionsViewModel inputModel = new hkpsectionsViewModel();
            SearchhkpsectionsVM input = new SearchhkpsectionsVM();
            var response = new hkpsectionsdynamicViewModel();
            var responsedata = new List<dynamic>();


            var apiresult = new ApiResult();
            apiresult.Data = new hkpsectionsViewModel();

            if (!isNew)
            {
                input.CompanyID = companyID;
                input.PropertyID = propertyID;
                input.HKPSectionID = HKPSectionID;
                input.PageNum = 1;
                input.PageSize = 900;

                var Getdata = clsCommon.GetEnumDescription(Enums.hkpsectionsAPIRequest.GethkpsectionsGetbyid);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(Getdata, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    var Response = JsonConvert.DeserializeObject<hkpsections>(apiresult.Data.ToString());
                    inputModel.hkpsectionsmodel = Response;
                    inputModel.SectionManagerList = response.SectionManagerList;
                    inputModel.HKPSectionHouseKeeperList = response.HKPSectionHouseKeeperList;
                }
            }
            #region SectionManager for hkpsections

            hkpsectionsDropdownVM model = new hkpsectionsDropdownVM();
            //model.CompanyID = _httpContextAccessor.HttpContext.Session.getCompanyID();
            //model.PropertyID = _httpContextAccessor.HttpContext.Session.getPropertyId();
            model.SectionManagerID = (String.IsNullOrEmpty(inputModel.hkpsectionsmodel.SectionManagerID))? null : inputModel.hkpsectionsmodel.SectionManagerID;
            model.HKPSectionID = (String.IsNullOrEmpty(inputModel.hkpsectionsmodel.HKPSectionID)) ? null : inputModel.hkpsectionsmodel.HKPSectionID;

            var hkpsectionsresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.hkpsectionsAPIRequest.GethkpsectionsDropdown),
                JsonConvert.SerializeObject(model, Formatting.Indented),
                clsCommon.GetEnumDescription(Enums.MethodType.Post));
            //var SectionManagerData = new List<hkpsectionsResultVM>();

            if (hkpsectionsresult.Success)
            {
                response = JsonConvert.DeserializeObject<hkpsectionsdynamicViewModel>(hkpsectionsresult.Data.ToString());
                inputModel.SectionManagerList = response.SectionManagerList;

                inputModel.HKPSectionHouseKeeperList = response.HKPSectionHouseKeeperList;


                var categories = inputModel.SectionManagerList.Select(c => new
                {
                    UserID = c.userID,
                    userName= c.DisplayName,
                }).ToList();
                
                var filteredResult = from s in inputModel.HKPSectionHouseKeeperList
                                     where s.IsSelected == 1
                                     select s.userID;

                ViewBag.SelectIDs = string.Join(",", inputModel.HKPSectionHouseKeeperList.Where(c => c.IsSelected == 1).Select(c => c.userID));

            }
            else
            {
                hkpsectionsresult.Data = response.SectionManagerList;
                TempData["Message"] = hkpsectionsresult.Message;
            }
            #endregion

            #region hkpsections RoomListDropdown
            hkpsectionroommappingDropdownVM modellist = new hkpsectionroommappingDropdownVM();
            //modellist.CompanyID = _httpContextAccessor.HttpContext.Session.getCompanyID();
            //modellist.PropertyID = _httpContextAccessor.HttpContext.Session.getPropertyId();
            modellist.SectionManagerID = (String.IsNullOrEmpty(inputModel.hkpsectionsmodel.SectionManagerID)) ? null : inputModel.hkpsectionsmodel.SectionManagerID;
            modellist.HKPSectionID = (String.IsNullOrEmpty(inputModel.hkpsectionsmodel.HKPSectionID)) ? null : inputModel.hkpsectionsmodel.HKPSectionID;

            var hkpsectionsroomresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.hkpsectionsAPIRequest.GethkpsectionroommappingDropdown),
               JsonConvert.SerializeObject(modellist, Formatting.Indented),
               clsCommon.GetEnumDescription(Enums.MethodType.Post));


            if (hkpsectionsroomresult.Success)
            {
                responsedata = JsonConvert.DeserializeObject<List<dynamic>>(hkpsectionsroomresult.Data.ToString());
                inputModel.sectionroomlist = responsedata;

                var filteredResult = from s in inputModel.sectionroomlist
                                     where s.IsSelected == 1
                                    select s.RoomID;

                ViewBag.SelectRoomIDs = string.Join(",", inputModel.sectionroomlist.Where(c => c.IsSelected == 1).Select(c => c.RoomID));

            }
            else
            {
                hkpsectionsroomresult.Data = responsedata;
                TempData["Message"] = hkpsectionsroomresult.Message;
            }

            #endregion


            return View(inputModel);
        }

    }
}