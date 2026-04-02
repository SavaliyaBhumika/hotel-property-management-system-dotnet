using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{
    [Route("api/v1/BackOfficeReport")]
    [ApiController]
    public class BackOfficeReportController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public BackOfficeReportController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Account Ledger Report

        [Authorize]
        [HttpPost]
        [Route("AccountLedgerReport")]
        //[RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.Backoffice, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> AccountLedgerReport(SearchAccountLedgerReportVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                
                var spResult = await BackOfficeReportRepository.AccountLedgerReport(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<AccountLedgerReportModel>;
                        result.Message = Constants.CommonErrorMessage.RecordMessage;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "AccountLedgerReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "AccountLedgerReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Trial Balance Report

        [Authorize]
        [HttpGet]
        [Route("TrialBalanceReport")]
        public async Task<ActionResult<ApiResult>> TrialBalanceReport(string CompanyId)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await BackOfficeReportRepository.TrialBalanceReport(CompanyId);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<TrialBalanceReportViewModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "TrialBalanceReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "TrialBalanceReport", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Get All DropDown List


        [Authorize]
        [HttpPost]
        [Route("AccountLedgerReportDDL")]
        public async Task<ActionResult<ApiResult>> AccountLedgerReportDDL(SearchAccountLedgerReportVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await BackOfficeReportRepository.AccountLedgerReportDDL(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as AccountLedgerReportViewModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "AccountLedgerReport", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "AccountLedgerReport", result.Message));
                return Ok(result);
            }
        }
        #endregion
    }
}