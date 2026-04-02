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
using PMS.Areas.backoffice.Controllers;
using PMS.Helper;

namespace PMS.Controllers
{
    public class DepositController : BaseController
    {
        private ProjectTermController _projectTermController;
        private AccountController _accountController;



        public DepositController(ProjectTermController projectTermController, AccountController accountController)
        {
            _projectTermController = projectTermController;
            _accountController = accountController;
        }
      
        public IActionResult DepositList()
        {
            return View();
        }

        [HttpPost]
        public PartialViewResult AddDeposit(String companyId, String propertyId, string depositID, bool isNew)
        {
            DepositViewModel model = new DepositViewModel();
            SearchDepositVM input = new SearchDepositVM();
            var response = new DepositViewModel();
            SearchAccountVM model1 = new SearchAccountVM();
            var apiresult1 = new ApiResult();
           
            model.DepositID = depositID;
            model.CompanyID = companyId;
            model.PropertyID = propertyId;

           
            var apiresult2 = _projectTermController.GetProjectTermByCategoryName(null,null).Data as List<ProjectTermResultVM>;

            response.MapDepositName = apiresult2.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapDepositName_Term)).ToList();
            response.DepositTypeTerm = apiresult2.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.DepositType_Term)).ToList();

            var Accountgroup = _accountController.GetAccountName(companyId, clsCommon.GetEnumDescription(Enums.AccountGroups.DEPOSIT)).Data as List<AccountModel>;
            response.Accountgroup = Accountgroup;

           

            if (!isNew)
            {
                input.DepositID = depositID;
                input.CompanyID = companyId;
                input.PropertyID = propertyId;
                input.PageNum = 1;
                input.PageSize = 50;
                //model1.AccountPurpose_Term = 
                var apiresult = new ApiResult();

                var url = clsCommon.GetEnumDescription(Enums.DepositAPIRequest.GetDepositByID);
                var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);
                apiresult = CommonService.CallWebAPIMethod(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

                if (apiresult.Success)
                {
                    response = JsonConvert.DeserializeObject<DepositViewModel>(apiresult.Data.ToString());
                    response.jsonOldData = JsonConvert.SerializeObject(response);
                    response.MapDepositName = apiresult2.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.MapDepositName_Term)).ToList();
                    response.DepositTypeTerm = apiresult2.Where(c => c.CategoryName == clsCommon.GetEnumDescription(Enums.TermCategory.DepositType_Term)).ToList();
                    response.Accountgroup = Accountgroup;

                    apiresult.Data = response;
                }
                else
                {
                    apiresult.Data = response;
                    TempData["Message"] = apiresult.Message;
                }

            }
            return PartialView("_AddDeposit", response);
        }
    }
}