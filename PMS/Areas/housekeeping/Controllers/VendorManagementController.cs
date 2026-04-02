using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace PMS.Areas.housekeeping.Controllers
{
    public class VendorManagementController : Controller
    {
        private IOptions<AppSettingsModel> _appSetting;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public VendorManagementController(IOptions<AppSettingsModel> appSetting, IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _appSetting = appSetting;

        }

        public IActionResult List()
        {
            ViewBag.lstVendorBusinessDomainTerm = clsCommon.GetVendorBusinessDomainTermItems();
            ViewBag.lstVendorStatus = clsCommon.GetVendorStatusListItems();
            return View();
        }

        public PartialViewResult VendorList()
        {
            return PartialView("_VendorList");
        }

        public PartialViewResult VendorDetails(string CompanyId, string VendorId, bool isNew)
        {
            VendorViewModel obj = new VendorViewModel();
            ViewBag.lstVendorTypeTerm = clsCommon.GetVendorTypeTermListItems();
            ViewBag.lstVendorBusinessDomainTerm = clsCommon.GetVendorBusinessDomainTermItems();
            ViewBag.lstVendorStatus = clsCommon.GetVendorStatusListItems();

            if (!string.IsNullOrEmpty(VendorId) && !isNew)
            {
                obj.Vendor.CompanyID = CompanyId;
                obj.Vendor.VendorID = VendorId;

                var apiresult = new ApiResult();
                apiresult.Data = new VendorViewModel();
                SearchVendorsVM input = new SearchVendorsVM();
                input.VendorID = VendorId;

                var url = clsCommon.GetEnumDescription(Enums.VendorAPIRequest.GetVendorsDetailsByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    obj = JsonConvert.DeserializeObject<VendorViewModel>(apiresult.Data.ToString());
                }

                SearchAccountVM acc = new SearchAccountVM();
                acc.CompanyID = CompanyId;
                acc.AccountPurpose_Term = "PAYABLE";

                var accurl = clsCommon.GetEnumDescription(Enums.VendorAPIRequest.GetPayableAcctByID);
                var accjsonData = JsonConvert.SerializeObject(acc, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(accurl, accjsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    ViewBag.PayableAcct = JsonConvert.DeserializeObject<List<AccountModel>>(apiresult.Data.ToString());
                }
            }
            else
            {
                var apiresult = new ApiResult();
                apiresult.Data = new VendorViewModel();

                SearchAccountVM acc = new SearchAccountVM();
                acc.CompanyID = CompanyId;
                acc.AccountPurpose_Term = "PAYABLE";

                var url = clsCommon.GetEnumDescription(Enums.VendorAPIRequest.GetPayableAcctByID);
                var jsonData = JsonConvert.SerializeObject(acc, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));
                if (apiresult.Success)
                {
                    ViewBag.PayableAcct = JsonConvert.DeserializeObject<List<AccountModel>>(apiresult.Data.ToString());
                }
            }
            return PartialView("_VendorDetails", obj);

        }
    }
}