using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Controllers;

namespace PMS.Areas.housekeeping.Controllers
{
    public class ExpenseManagementController : Controller
    {
        private ProjectTermController _projectTermController;
        public ExpenseManagementController(ProjectTermController projectTermController)
        {
            _projectTermController = projectTermController;
        }

        public IActionResult MiscExpenseBillList()
        {
            return View();
        }
        public PartialViewResult MiscExpenseBill(string MiscExpenseBillID,string propertyid,string companyId, bool isNew)
        {
            MiscExpenseBillViewModel model = new MiscExpenseBillViewModel();
            var response = new MiscExpenseBillViewModel();

            ViewBag.lstMOP = new List<ProjectTermResultVM>();
            var projectTermResult = _projectTermController.GetProjectTermByCategoryName("MOP").Data as List<ProjectTermResultVM>;
            if (projectTermResult != null)
            {
                ViewBag.lstMOP = projectTermResult.Where(c => c.CategoryName == "MOP").ToList();
            }

            if (!isNew)
            {
                SearchMiscExpenseBillVM modellist = new SearchMiscExpenseBillVM();
                modellist.MiscExpenseBillID = MiscExpenseBillID;
                modellist.CompanyID = companyId;
                modellist.PropertyID = propertyid;

                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.HkpWidgetAPIRequest.GetByMiscExpenseBillId);
                var jsonData = JsonConvert.SerializeObject(modellist, Newtonsoft.Json.Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    model = JsonConvert.DeserializeObject<MiscExpenseBillViewModel>(apiresult.Data.ToString());

                    if (model.GeneraExpensebillDetail.Count > 0)
                    {
                        model.ItemTotal = model.GeneraExpensebillDetail.Sum(c => c.Total);
                    }
                    if (model.expensebillpaymen != null)
                    {
                        model.expensebillpaymen.IsPaymentTrue = !string.IsNullOrEmpty(model.expensebillpaymen.MiscExpenseBillID);
                    }
                    else
                    {
                        model.expensebillpaymen = new MiscExpenseBillPayment();
                    }
                    //ViewBag.lstMOP = model.expensebillpaymen.Where(c => c.CategoryName == "MOP").ToList();
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }

            }

            #region Vendors Name Dropdown

            SearchVendorsVM inputmodal = new SearchVendorsVM();
            inputmodal.CompanyID = companyId;
            inputmodal.PageNum = 1;
            inputmodal.PageSize = 150;
            var VendorsNameresult = CommonService.CallWebAPIMethod(clsCommon.GetEnumDescription(Enums.HkpWidgetAPIRequest.GetaccountVendorsList),
               JsonConvert.SerializeObject(inputmodal, Newtonsoft.Json.Formatting.Indented),
               clsCommon.GetEnumDescription(Enums.MethodType.Post));


            if (VendorsNameresult.Success)
            {
                response.VendorsNameList = JsonConvert.DeserializeObject<List<Vendors>>(VendorsNameresult.Data.ToString());
                model.VendorsNameList = response.VendorsNameList;
            }
            else
            {
                model.VendorsNameList = response.VendorsNameList;
                TempData["Message"] = VendorsNameresult.Message;
            }

            #endregion
           // model.misGeneralBil.UpdateLog = updateLog;
            return PartialView("_MiscExpenseBill", model); 
        }
    }
}