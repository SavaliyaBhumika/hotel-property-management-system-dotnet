using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace PMS.Areas.backoffice.Controllers
{
    public class ReportController : Controller
    {
        public IActionResult AccountLedgerReport()
        {
            AccountLedgerReportViewModel response = new AccountLedgerReportViewModel();
            SearchAccountLedgerReportVM model = new SearchAccountLedgerReportVM();
            var apiresult = new ApiResult();

            DateTime date = DateTime.Now;
            model.StartDate = new DateTime(date.Year, date.Month, 1);
            model.EndDate = model.StartDate.AddMonths(1).AddDays(-1);

            var accountLedgerReporturl = clsCommon.GetEnumDescription(Enums.BackOfficeReportAPIRequest.AccountLedgerReportDDL);
            var accountLedgerReportData = JsonConvert.SerializeObject(model, Formatting.Indented);
            apiresult = CommonService.CallWebAPIMethod(accountLedgerReporturl, accountLedgerReportData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            if (apiresult.Success)
            {
                response = JsonConvert.DeserializeObject<AccountLedgerReportViewModel>(apiresult.Data.ToString());
                apiresult.Data = response;
            }
            else
            {
                apiresult.Data = response;
                TempData["Message"] = apiresult.Message;
            }

            return View(response);
        }

        public IActionResult TrialBalanceReport()
        {
            return View();
        }
    }
}