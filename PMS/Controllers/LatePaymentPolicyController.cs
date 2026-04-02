using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PMS.Helper;

namespace PMS.Controllers
{
    public class LatePaymentPolicyController : BaseController
    {
        public IActionResult LatePaymentPolicyList()
        {
            return View();
        }

        [HttpPost]
        public PartialViewResult AddLatePaymentPolicy(String companyId, String propertyId, string latePaymentID, bool isNew)
        {
            LatePaymentPolicyVM model = new LatePaymentPolicyVM();
            LatePaymentPolicyVM input = new LatePaymentPolicyVM();
            var response = new LatePaymentPolicyModel();
          
            var apiresult1 = new ApiResult();

            model.LatePaymentID = latePaymentID;
            model.CompanyID = companyId;
            model.PropertyID = propertyId;


            //var apiresult2 = _projectTermController.GetProjectTermByCategoryName(companyId, null).Data as List<ProjectTermResultVM>;

            //response.MapDepositName = apiresult2.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapDepositName_Term)).ToList();            //response.DepositTypeTerm = apiresult2.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.DepositType_Term)).ToList();

            //var Accountgroup = _accountController.GetAccountName(companyId, clsCommon.GetEnumDescription(Enums.AccountGroups.DEPOSIT)).Data as List<AccountModel>;
            //response.Accountgroup = Accountgroup;



            if (!isNew)
            {
                input.LatePaymentID = latePaymentID;
                input.CompanyID = companyId;
                input.PropertyID = propertyId;
                input.PageNum = 1;
                input.PageSize = 50;
                //model1.AccountPurpose_Term = 
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.LatePaymentPolicyAPIRequest.GetLatePaymentPolicyByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<LatePaymentPolicyModel>(apiresult.Data.ToString());
                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    //response.MapDepositName = apiresult2.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapDepositName_Term)).ToList();
                    //response.DepositTypeTerm = apiresult2.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.DepositType_Term)).ToList();
                    //response.Accountgroup = Accountgroup;

                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }

            }
            return PartialView("_AddLatePaymentPolicy", response);
        }
    }
}