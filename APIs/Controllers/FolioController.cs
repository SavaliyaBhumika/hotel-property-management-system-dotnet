using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using APIs.Helpers;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace APIs.Controllers
{
    [Route("api/v1/Folio")]
    [ApiController]
    public class FolioController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        private readonly IEmailService _emailService;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;


        public FolioController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, IEmailService emailService, IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _emailService = emailService;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;

        }

        #region Folio List 

        [Authorize]
        [HttpPost]
        [Route("GetFolioList")]
        [RoleCheck(MenuName = Constants.MenuName.Folio, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetFolioList()
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            SearchFolioVM input = new SearchFolioVM();
            input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
            input.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            input.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            var draw = Request.Form["draw"].FirstOrDefault();

            input.FolioNo = string.IsNullOrEmpty(Request.Form["FolioNo"].FirstOrDefault()) ? null : Request.Form["FolioNo"].FirstOrDefault();
            input.DisplayName = string.IsNullOrEmpty(Request.Form["DisplayName"].FirstOrDefault()) ? null : Request.Form["DisplayName"].FirstOrDefault();
            input.Status_Term = string.IsNullOrEmpty(Request.Form["Status_Term"].FirstOrDefault()) ? null : Request.Form["Status_Term"].FirstOrDefault();
            input.RoomNo = string.IsNullOrEmpty(Request.Form["RoomNo"].FirstOrDefault()) ? null : Request.Form["RoomNo"].FirstOrDefault();

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await FolioRepository.GetFolioList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        RoleCheckModel roleCheck = RoleRightsRepository.GetRoleDataByMenuNameAndRoleID(Constants.ModuleName.Frontdesk, Constants.MenuName.Folio, clsCommon.GetRoleIds(userIdentity), clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));

                        result.Success = true;
                        result.Data = new { List = spResult.Data == null ? new List<FolioModel>() : spResult.Data as List<FolioModel>, ExportRole = roleCheck.IsExport };

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFolioList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFolioList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Folio Insert

        [Authorize]
        [HttpPost]
        [Route("InsertFolio")]
        //[RoleCheck(MenuName = Constants.MenuName.FolioSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertFolio([FromForm] FolioModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await FolioRepository.Insert(input);

                if (spResult != null)
                {
                    string FolioID;

                    if (spResult.Data != null)
                    {
                        FolioID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(FolioID))
                        {
                            input.FolioID = FolioID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertFolio", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertFolio", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Folio Update

        [Authorize]
        [HttpPost]
        [Route("UpdateFolio")]
        //[RoleCheck(MenuName = Constants.MenuName.FolioSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateFolio([FromForm] FolioModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await FolioRepository.Update(inputModel);

                if (spResult != null)
                {
                    if (spResult.Data != null)
                    {
                        if (!string.IsNullOrEmpty(inputModel.FolioID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateFolio", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateFolio", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Folio Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteFolio")]
        //[RoleCheck(MenuName = Constants.MenuName.FolioSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]

        public async Task<ActionResult<ApiResult>> DeleteFolio(String FolioId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };
            try
            {
                var spResult = await FolioRepository.Delete(FolioId, updateLog);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteFolio", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteFolio", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Folio By Id 

        [Authorize]
        [HttpPost]
        [Route("GetFolioByID")]
        public async Task<ActionResult<ApiResult>> GetFolioByID(SearchFolioVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await FolioRepository.GetFolioByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new FolioModel() : spResult.Data as FolioModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFolioByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFolioByID", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Get AccountList for Folio
        [Authorize]
        [HttpPost]
        [Route("GetAccountListForFolio")]
        public async Task<ActionResult<ApiResult>> GetAccountListForFolio(SearchAccountVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await AccountRepository.GetAccountListForFolio(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<AccountModel>() : spResult.Data as List<AccountModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountListForFolio", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountListForFolio", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Folio with QuickPost

        [Authorize]
        [HttpPost]
        [Route("InsertFolioDetail")]
        //[RoleCheck(MenuName = Constants.MenuName.FolioSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> InsertFolioDetail([FromForm] FolioViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            string CompanyID = clsCommon.GetCompanyId(userIdentity);
            string PropertyID = clsCommon.GetPropertyId(userIdentity);
            string UserID = clsCommon.GetLogInUserId(userIdentity);

            var paymentBookID = "";
            if (!String.IsNullOrEmpty(input.paymentReceived.PaymentAcctID))
            {
                input.paymentReceived.CompanyID = CompanyID;
                input.paymentReceived.PropertyID = PropertyID;
                input.paymentReceived.UserID = UserID;
                var paymentResult = await ReservationTransactionRepository.PaymentReceived(input.paymentReceived);
                paymentBookID = paymentResult.Data.GetType().GetProperty("BookID").GetValue(paymentResult.Data, null);
            }

            foreach (var item in input.quickpostAccountlist)
            {
                item.CompanyID = CompanyID;
                item.PropertyID = PropertyID;
                item.UserID = UserID;
                item.CounterID = input.paymentReceived.CounterID;
                item.RefBookID = paymentBookID;
                await ReservationTransactionRepository.QuickPostInAccount(item);
            }

            foreach (var item in input.quickpostServicelist)
            {
                item.CompanyID = CompanyID;
                item.PropertyID = PropertyID;
                item.UserID = UserID;
                item.CounterID = input.paymentReceived.CounterID;
                item.RefBookID = paymentBookID;
                await ReservationTransactionRepository.QuickPostInService(item);
            }

            result.Success = true;
            return result;
        }

        #endregion

        #region Get All Transaction for Folio
        [Authorize]
        [HttpPost]
        [Route("GetAllTransactionForFolio")]
        [RoleCheck(MenuName = Constants.MenuName.Folio, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetAllTransactionForFolio(SearchFolioAllTransactioVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await FolioRepository.GetTransactionListForFolio(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<ViewFolioViewModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllTransactionForFolio", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllTransactionForFolio", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Get Folio Detail
        [Authorize]
        [HttpPost]
        [Route("GetFolioDetail")]
        [RoleCheck(MenuName = Constants.MenuName.Folio, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetFolioDetail(SearchFolioAllTransactioVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await FolioRepository.GetFolioDetail(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<dynamic>() : spResult.Data as List<dynamic>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFolioDetail", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFolioDetail", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Get Folio Book Detail
        [Authorize]
        [HttpGet]
        [Route("GetFolioBookDetail")]
        [RoleCheck(MenuName = Constants.MenuName.Folio, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetFolioBookDetail(string bookID)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await FolioRepository.GetFolioBookDetail(bookID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<FolioBookDetailViewModel>() : spResult.Data as List<FolioBookDetailViewModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFolioBookDetail", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFolioBookDetail", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Print Folio Statement
        //[Authorize]
        [HttpPost]
        [Route("PrintFolioStatement")]
        public async Task<ActionResult<ApiResult>> PrintFolioStatement(SearchFolioPrintStatement input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await FolioRepository.PrintFolioStatement(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as PrintFolioStatementViewModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllTransactionForFolio", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PrintFolioStatement", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Folio Invoice
        [Authorize]
        [HttpPost]
        [Route("InsertFolioInvoice")]
        public async Task<ActionResult<ApiResult>> InsertFolioInvoice(FolioInvoiceModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.UserID))
                {
                    input.UserID = clsCommon.GetLogInUserId(userIdentity);
                }

                var spResult = await FolioRepository.InsertFolioInvoice(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllTransactionForFolio", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PrintFolioStatement", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Folio Invoice List
        [Authorize]
        [HttpPost]
        [Route("FolioInvoiceList")]
        public async Task<ActionResult<ApiResult>> FolioInvoiceList(SearchFolioInvoiceList input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await FolioRepository.FolioInvoiceList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FolioInvoiceList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FolioInvoiceList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Folio Invoice Detail
        [Authorize]
        [HttpPost]
        [Route("FolioInvoiceDetail")]
        public async Task<ActionResult<ApiResult>> FolioInvoiceDetail(SearchFolioInvoiceList input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await FolioRepository.FolioInvoiceDetail(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FolioInvoiceList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FolioInvoiceList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Get All Unbilled Transaction for Folio
        [Authorize]
        [HttpPost]
        [Route("GetAllUnbilledTransactionForFolio")]
        public async Task<ActionResult<ApiResult>> GetAllUnbilledTransactionForFolio(SearchFolioAllTransactioVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await FolioRepository.GetUnbilledTransactionListForFolio(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as List<ViewFolioViewModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllUnbilledTransactionForFolio", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllUnbilledTransactionForFolio", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Folio Invoice Payment Received
        [Authorize]
        [HttpPost]
        [Route("FolioInvoicePaymentReceived")]
        public async Task<ActionResult<ApiResult>> FolioInvoicePaymentReceived(FolioInvoicePaymaentViewModel input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            var companyID = clsCommon.GetCompanyId(userIdentity);
            var propertyID = clsCommon.GetPropertyId(userIdentity);
            var userID = clsCommon.GetLogInUserId(userIdentity);
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                if (!String.IsNullOrEmpty(input.paymentModel.MOP_Term) &&
                    !String.IsNullOrEmpty(input.paymentModel.PaymentAcctID) &&
                    input.paymentModel.Amt > 0
                    )
                {
                    input.paymentModel.CompanyID = companyID;
                    input.paymentModel.PropertyID = propertyID;
                    input.paymentModel.UserID = userID;
                    var paymentspResult = await ReservationTransactionRepository.PaymentReceived(input.paymentModel);
                    if (paymentspResult.Success)
                    {
                        string BookID = paymentspResult.Data.GetType().GetProperty("BookID").GetValue(paymentspResult.Data, null);
                        for (var i = 0; i < input.folioInvoicePayment.Count; i++)
                        {
                            FolioInvoicePayment invoiceDetail = new FolioInvoicePayment()
                            {
                                CompanyID = companyID,
                                PropertyID = propertyID,
                                InvoiceID = input.folioInvoicePayment[i].InvoiceID,
                                ReservationID = input.folioInvoicePayment[i].ReservationID,
                                ReceiptNo = input.folioInvoicePayment[i].ReceiptNo,
                                FolioID = input.folioInvoicePayment[i].FolioID,
                                PaymentBookID = BookID,
                                EntryDate = input.folioInvoicePayment[i].EntryDate,
                                SettleAmt = input.folioInvoicePayment[i].SettleAmt,
                                NoOfDays = input.folioInvoicePayment[i].NoOfDays
                            };
                            var spResult = await FolioRepository.FolioInvoicePaymentReceived(invoiceDetail);
                            if (spResult != null)
                            {
                                if (spResult.Success)
                                {
                                    result.Success = true;
                                    result.Data = spResult.Data;
                                }
                                else
                                {
                                    result.Success = false;
                                    result.Message = spResult.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllUnbilledTransactionForFolio", spResult.Message));
                                }
                            }
                        }

                        string ReceiptNo = paymentspResult.Data.GetType().GetProperty("ReceiptNo").GetValue(paymentspResult.Data, null);
                        byte[] pdfArray = await GenerateReceipt(input.paymentModel, ReceiptNo);

                        SearchEmailTempleteVM searchEmailTemplate = new SearchEmailTempleteVM()
                        {
                            OperationType_Term = "Payment Received",
                            CompanyID = companyID,
                            PageNum = 1,
                            PageSize = 100
                        };
                        var templateResult = await EmailTemplateRepository.GetEmailTemplateByID(searchEmailTemplate);
                        var emailTemplate = templateResult.Data as EmailTemplateResultVM;

                        SearchEmailConfigVM searchConfig = new SearchEmailConfigVM()
                        {
                            EMailAccountID = emailTemplate.EMailAccountID,
                            CompanyID = companyID,
                            PageNum = 1,
                            PageSize = 100
                        };
                        var emailConfigResult = await EmailConfigRepository.GetEmailConfigByID(searchConfig);
                        var emailConfig = emailConfigResult.Data as EmailConfigResultVm;

                        SearchReservationVM searchReservation = new SearchReservationVM()
                        {
                            CompanyID = companyID,
                            PropertyID = propertyID,
                            ReservationID = input.paymentModel.ReservationID,
                            PageNum = 1,
                            PageSize = 100
                        };
                        var reservationResult = await ReservationRepository.GetReservationAllDetailsByID(searchReservation);
                        var reservationDetail = reservationResult.Data as ReservationViewModel;

                        var toEmail = reservationDetail.Member.EMail;
                        string subject = "Payment Received";

                        await _emailService.SendEmailAsync(toEmail, subject, emailTemplate.EMailBody, null, emailConfig.EMail, emailConfig.Password, emailConfig.OutgoingMailServer, emailConfig.PortNo, pdfArray);

                        result.Data = pdfArray;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = paymentspResult.Message;
                    }
                    return Ok(result);

                }
                else
                {
                    result.Success = false;
                    result.Message = "Please fill All Values for Payment";
                    return Ok(result);
                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllUnbilledTransactionForFolio", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Folio Monthly Consolidated Invoice  Email

        [HttpPost]
        [Route("FolioMonthlyConsolidatedInvoiceEmail")]
        public async Task<ActionResult<ApiResult>> FolioMonthlyConsolidatedInvoiceEmail()
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                // Get Property List
                await BaseDataProvider.ExecuteAsync("acc_aatemp_insert");
                SearchPropertyModel property = new SearchPropertyModel()
                {
                    PageNum = 1,
                    PageSize = 1000
                };
                var propertyResult = await PropertyRepository.GetPropertyList(property);
                var propertyList = propertyResult.Data as List<PropertyResultVM>;
                for (var i = 0; i < propertyList.Count; i++)
                {
                    //For User Selection
                    SearchUserVM userinput = new SearchUserVM()
                    {
                        CompanyID = propertyList[i].CompanyID,
                        PageNum = 1,
                        PageSize = 100
                    };
                    var userResult = await UserRepository.GetUserList(userinput);
                    List<UserModel> userList = userResult.Data as List<UserModel>;
                    UserModel user = userList.FirstOrDefault(x => x.IsDefault == true);
                    //For Counter Selection
                    CounterModel input = new CounterModel()
                    {
                        CompanyID = propertyList[i].CompanyID,
                        PropertyID = propertyList[i].PropertyID,
                        IsDefault = true
                    };

                    //List<CounterModel> counterList = new List<CounterModel>();
                    //var counterResult = await CounterRepository.GetAllAvailableCounters(input);
                    //if (counterResult.Success)
                    //{
                    //    counterList = counterResult.Data as List<CounterModel>;
                    //}
                    //if (counterList.Count > 0)
                    //{
                    List<dynamic> depatureList = new List<dynamic>();
                    SearchDepartureVM depatureinput = new SearchDepartureVM()
                    {
                        CompanyID = propertyList[i].CompanyID,
                        PropertyID = propertyList[i].PropertyID,
                        ToDaysDate = DateTime.Now.AddDays(-1)
                    };
                    var depatureResult = await WidgetRepository.GetDepartureListMonthlyExtend(depatureinput);
                    if (depatureResult.Success)
                    {
                        depatureList = depatureResult.Data as List<dynamic>;
                    }
                    if (depatureList.Count > 0)
                    {
                        for (var m = 0; m < depatureList.Count; m++)
                        {
                            MonthlyReservationExtendData ExtendReservationData = new MonthlyReservationExtendData();
                            var checkoutDate = depatureList[m].CheckOutDate;
                            DateTime newcheckoutDate = DateTime.Parse(Convert.ToString(checkoutDate));
                            MonthlyReservationExtendData ReservationData = new MonthlyReservationExtendData();

                            SearchResBlockDateRateReservationIDVM blockDateRateInput = new SearchResBlockDateRateReservationIDVM()
                            {
                                CompanyID = propertyList[i].CompanyID,
                                PropertyID = propertyList[i].PropertyID,
                                ReservationID = depatureList[m].ReservationID,
                            };
                            var blockDateData = await ResBlockDateRateRepository.GetListByReservationID(blockDateRateInput);
                            ExtendReservationData.blockDateRateData = blockDateData.Data;

                            SearchResserviceListReservationIDVM resServiceInput = new SearchResserviceListReservationIDVM()
                            {
                                CompanyID = propertyList[i].CompanyID,
                                PropertyID = propertyList[i].PropertyID,
                                ReservationID = depatureList[m].ReservationID,
                            };
                            var resServcieData = await ResserviceListRepository.GetListByReservationID(resServiceInput);
                            ExtendReservationData.resServiceData = resServcieData.Data;

                            Resservatio_MonthalyExtendVM MonthlyDatainput = new Resservatio_MonthalyExtendVM()
                            {
                                CompanyID = propertyList[i].CompanyID,
                                PropertyID = propertyList[i].PropertyID,
                                RateID = depatureList[m].RateID,
                                RoomTypeID = depatureList[m].RoomTypeID,
                                ReservationID = depatureList[m].ReservationID,
                                CheckInDate = depatureList[m].ActualCheckInDate,
                                CheckOutDate = newcheckoutDate.AddMonths(1)
                            };

                            var reservationDataResult = await FolioRepository.GetMonthlyExtendReservationData(MonthlyDatainput);
                            if (reservationDataResult.Success)
                            {
                                ReservationData = reservationDataResult.Data as MonthlyReservationExtendData;
                            }

                            if (ReservationData != null)
                            {
                                if (ReservationData.discountData != null)
                                {
                                    MonthlyReservationExtendData serviceandblockdaterate = CalculateResBlockDateRate(ReservationData, int.Parse(Convert.ToString(depatureList[m].NoOfStay)));
                                    for (var j = 0; j < serviceandblockdaterate.blockDateRateData.Count; j++)
                                    {
                                        if (newcheckoutDate.Date <= DateTime.Parse(Convert.ToString(serviceandblockdaterate.blockDateRateData[j].date)).Date)
                                        {
                                            ExtendReservationData.blockDateRateData.Add(serviceandblockdaterate.blockDateRateData[j]);
                                        }
                                    }
                                    for (var j = 0; j < serviceandblockdaterate.resServiceData.Count; j++)
                                    {
                                        if (newcheckoutDate.Date <= DateTime.Parse(Convert.ToString(serviceandblockdaterate.resServiceData[j].date)).Date)
                                        {
                                            ExtendReservationData.resServiceData.Add(serviceandblockdaterate.resServiceData[j]);
                                        }
                                    }
                                }
                                else
                                {
                                    //ExtendReservationData = ReservationData;
                                    for (var j = 0; j < ReservationData.blockDateRateData.Count; j++)
                                    {
                                        if (newcheckoutDate.Date <= DateTime.Parse(Convert.ToString(ReservationData.blockDateRateData[j].date)).Date)
                                        {
                                            ExtendReservationData.blockDateRateData.Add(ReservationData.blockDateRateData[j]);
                                        }
                                    }
                                    for (var j = 0; j < ReservationData.resServiceData.Count; j++)
                                    {
                                        if (newcheckoutDate.Date <= DateTime.Parse(Convert.ToString(ReservationData.resServiceData[j].date)).Date)
                                        {
                                            ExtendReservationData.resServiceData.Add(ReservationData.resServiceData[j]);
                                        }
                                    }
                                }

                                ExtendReservationRoomModel extendReservationInput = new ExtendReservationRoomModel()
                                {
                                    CompanyID = propertyList[i].CompanyID,
                                    PropertyID = propertyList[i].PropertyID,
                                    ReservationID = depatureList[m].ReservationID,
                                    NewCheckOutDate = newcheckoutDate.AddMonths(1),
                                    UpdateLog = depatureList[m].UpdateLog,
                                    ResBlockDateRate = ExtendReservationData.blockDateRateData,
                                    ResService = ExtendReservationData.resServiceData
                                };

                                var ExtendReservationResponce = await ReservationRepository.ExtendReservation(extendReservationInput);
                                if (ExtendReservationResponce.Success)
                                {
                                    result.Success = true;
                                    result.Message = "Reservation Extend Succesfully!";
                                }
                            }
                        }
                    }
                    //if (1 == 2)
                    //{
                    SearchReservationVM reserationinput = new SearchReservationVM()
                    {
                        CompanyID = propertyList[i].CompanyID,
                        PropertyID = propertyList[i].PropertyID,
                        PageNum = 1,
                        PageSize = 1000,
                        ReservationStatus_Term = "CheckIn",
                    };

                    List<dynamic> reservationList = new List<dynamic>();
                    var reservatinResult = await ReservationRepository.GetListBySearch(reserationinput);
                    if (reservatinResult.Success)
                    {
                        reservationList = reservatinResult.Data as List<dynamic>;
                    }

                    for (var j = 0; j < reservationList.Count; j++)
                    {
                        if (reservationList[j].StayType_Term == "Monthly") {
                            #region Post Accomodation
                            List<dynamic> accomodationList = new List<dynamic>();
                            SearchDayEndServiceListVM accomodationcharge = new SearchDayEndServiceListVM()
                            {
                                CompanyID = reservationList[j].CompanyID,
                                PropertyID = reservationList[j].PropertyID,
                                ReservationID = reservationList[j].ReservationID,
                                ServiceDate = DateTime.Now
                            };
                            var accomodationResult = await DayEndRepository.GetDayEndUnPostedAcomodationCharges(accomodationcharge);
                            accomodationList = accomodationResult.Data as List<dynamic>;
                            if (accomodationList.Count > 0)
                            {
                                for (var k = 0; k < accomodationList.Count; k++)
                                {
                                    ReservationTransaction_PostAccommodationCharge postAccomodation = new ReservationTransaction_PostAccommodationCharge()
                                    {
                                        CompanyID = reservationList[j].CompanyID,
                                        PropertyID = reservationList[j].PropertyID,
                                        ReservationID = reservationList[j].ReservationID,
                                        CounterID = "c55c5274-fcb9-11eb-9d42-0a45d0ca11ca",//counterList[0].CounterID,//"e7159825-c219-11eb-9273-1866da8a03e9",
                                        ResBlockDateRateID = accomodationList[k].ResBlockDateRateID,
                                        UserID = user.UserID
                                    };
                                    await ReservationTransactionRepository.PostAccommodationCharge(postAccomodation);
                                }
                            }
                            #endregion

                            #region Post Service
                            List<dynamic> serviceList = new List<dynamic>();
                            SearchDayEndServiceListVM servicecharge = new SearchDayEndServiceListVM()
                            {
                                CompanyID = reservationList[j].CompanyID,
                                PropertyID = reservationList[j].PropertyID,
                                ReservationID = reservationList[j].ReservationID,
                                ServiceDate = DateTime.Now
                            };
                            var serviceResult = await DayEndRepository.GetDayEndUnPostedserviceCharges(servicecharge);
                            serviceList = serviceResult.Data as List<dynamic>;
                            if (serviceList.Count > 0)
                            {
                                for (var k = 0; k < serviceList.Count; k++)
                                {
                                    ReservationTransaction_PostServiceCharge postservice = new ReservationTransaction_PostServiceCharge()
                                    {
                                        CompanyID = reservationList[j].CompanyID,
                                        PropertyID = reservationList[j].PropertyID,
                                        ReservationID = reservationList[j].ReservationID,
                                        CounterID = "c55c5274-fcb9-11eb-9d42-0a45d0ca11ca",//counterList[0].CounterID,//"e7159825-c219-11eb-9273-1866da8a03e9",
                                        ResServiceID = serviceList[k].ResServiceID,
                                        ServiceDate = serviceList[k].ServiceDate,
                                        UserID = user.UserID
                                    };
                                    await ReservationTransactionRepository.PostServiceCharge(postservice);
                                }
                            }
                            #endregion

                            #region Generate Invoice & Email
                            List<dynamic> folioDetail = new List<dynamic>();
                            SearchFolioAllTransactioVM folioModal = new SearchFolioAllTransactioVM()
                            {
                                CompanyID = reservationList[j].CompanyID,
                                PropertyID = reservationList[j].PropertyID,
                                ReservationID = reservationList[j].ReservationID,
                                FolioID = reservationList[j].MemberFolioID,
                            };
                            var folioResult = await FolioRepository.GetFolioDetail(folioModal);
                            folioDetail = folioResult.Data as List<dynamic>;

                            List<ViewFolioViewModel> transactionList = new List<ViewFolioViewModel>();
                            List<dynamic> invoiceDetail = new List<dynamic>();
                            SearchFolioAllTransactioVM transactionModal = new SearchFolioAllTransactioVM()
                            {
                                CompanyID = reservationList[j].CompanyID,
                                PropertyID = reservationList[j].PropertyID,
                                ReservationID = reservationList[j].ReservationID,
                                FolioID = reservationList[j].MemberFolioID,
                            };
                            var transactionResult = await FolioRepository.GetUnbilledTransactionListForFolio(transactionModal);
                            transactionList = transactionResult.Data as List<ViewFolioViewModel>;
                            if (transactionList.Count > 0)
                            {
                                for (var k = 0; k < transactionList.Count; k++)
                                {
                                    var Status_Term = "";
                                    if (string.IsNullOrEmpty(transactionList[k].ItemType_Term))
                                    {
                                        if (transactionList[k].Status_Term == "Accommodation Charge")
                                        {
                                            Status_Term = "Rent Charges";
                                        }
                                        else if (transactionList[k].Status_Term == "Payment Received")
                                        {
                                            Status_Term = "Amount Received";
                                        }
                                        else if (transactionList[k].Status_Term == "Deposit")
                                        {
                                            Status_Term = transactionList[k].AssociationType_Term;
                                        }
                                        else if (transactionList[k].Status_Term == "Discount")
                                        {
                                            Status_Term = "Discount";
                                        }
                                        else
                                        {
                                            Status_Term = transactionList[k].Status_Term;
                                        }
                                    }
                                    else if (transactionList[k].ItemType_Term == "Service" || transactionList[k].ItemType_Term == "Laundry" || transactionList[k].ItemType_Term == "ROOM SERVICE CHARGE")
                                    {
                                        Status_Term = "Maintenance Charges";
                                    }
                                    else if (transactionList[k].ItemType_Term == "Food")
                                    {
                                        Status_Term = "Food charges";
                                    }
                                    else if (transactionList[k].ItemType_Term == "RENT COLLECTION")
                                    {
                                        Status_Term = "Rent Charges";
                                    }
                                    else if (transactionList[k].ItemType_Term == "RECEIVABLE" || transactionList[k].ItemType_Term == "CANCELLATION CHARGE")
                                    {
                                        Status_Term = "MISC Charges";
                                    }

                                    dynamic transaction = new
                                    {
                                        BookID = transactionList[k].BookID,
                                        BookNo = transactionList[k].BookNo,
                                        EntryDate = transactionList[k].EntryDate,
                                        Narration = transactionList[k].Narration,
                                        Status_Term = Status_Term,
                                        NoOfDays = folioDetail[0].NoOfStay,//transactionList[k].BookID,
                                        Rate = transactionList[k].Rate - transactionList[k].TAX,
                                        Qty = transactionList[k].Qty,
                                        Total = transactionList.Sum(x => x.Charge),
                                        TAX = transactionList[k].TAX,
                                        Payment = transactionList[k].Payment,
                                        AdjustmentType_Term = transactionList[k].AdjustmentType_Term,
                                        AdjustmentAmt = 0,
                                    };
                                    invoiceDetail.Add(transaction);
                                    // await ReservationTransactionRepository.PostServiceCharge(postservice);
                                }

                                var dueAmt = transactionList.Sum(x => x.Charge) - transactionList.Sum(x => x.Payment);
                                FolioInvoiceModel invoiceData = new FolioInvoiceModel()
                                {
                                    CompanyID = reservationList[j].CompanyID,
                                    PropertyID = reservationList[j].PropertyID,
                                    MemberID = reservationList[j].MemberID,
                                    BillTo_Term = "Member",
                                    BillAmt = transactionList.Sum(x => Convert.ToDecimal(x.Charge)),
                                    ReceivedAmt = transactionList.Sum(x => Convert.ToDecimal(x.Payment)),
                                    DueAmt = dueAmt,
                                    TAX = transactionList.Sum(x => Convert.ToDecimal(x.TAX)),
                                    BillingLocation_Term = "frontdesk",
                                    ReservationID = reservationList[j].ReservationID,
                                    AssociationID = reservationList[j].MemberFolioID,
                                    FolioID = reservationList[j].MemberFolioID,
                                    PeriodStartDate = DateTime.Now,
                                    PeriodEndDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, 1).AddDays(-1),
                                    TotalNights = folioDetail[0].NoOfStay,
                                    InvoiceDetail = JsonConvert.SerializeObject(invoiceDetail),
                                    UserID = user.UserID,
                                    BalanceAmt = folioDetail[0].Balance
                                };

                                var generatedInvoice = await FolioRepository.InsertFolioInvoice(invoiceData);
                                if (generatedInvoice.Success && generatedInvoice.Data != null)
                                {
                                    bool isEmailSend = await SendInvoiceMail(reservationList[j].CompanyID, reservationList[j].PropertyID, generatedInvoice.Data);
                                    if (isEmailSend)
                                    {
                                        SearchFolioInvoiceList updateEmail = new SearchFolioInvoiceList()
                                        {
                                            CompanyID = reservationList[j].CompanyID,
                                            PropertyID = reservationList[j].PropertyID,
                                            InvoiceID = generatedInvoice.Data
                                        };
                                        await FolioRepository.FolioInvoiceUpdateEmailField(updateEmail, isEmailSend);
                                        result.Success = true;
                                        result.Message = "Email sent successfully";
                                    }
                                }

                            }
                            #endregion
                        }
                    }

                    //}
                    //else
                    //{
                    //    result.Success = true;
                    //    result.Message = "reservation extend";
                    //}
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAllUnbilledTransactionForFolio", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Private Functions
        private async Task<bool> SendInvoiceMail(string companyId, string propertyId, string invoiceId)
        {
            bool isEmailSend = false;
            SearchFolioInvoiceList invoiceDetail = new SearchFolioInvoiceList()
            {
                CompanyID = companyId,
                PropertyID = propertyId,
                InvoiceID = invoiceId,
                ReservationID = null,
                FolioID = null
            };

            var spResult = await FolioRepository.FolioMonthlyConsolidateInvoice(invoiceDetail);
            if (spResult != null)
            {
                if (spResult.Success)
                {
                    FolioConsolidateInvoiceViewModel folioConsolidateInvoiceViewModel = new FolioConsolidateInvoiceViewModel();
                    folioConsolidateInvoiceViewModel = spResult.Data;

                    StringBuilder template = new StringBuilder();
                    string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
                    string emailTemplatePath = string.Format("{0}/{1}", webRootPath, "EmailTemplate");
                    string templateFile = string.Empty;

                    templateFile = string.Format("{0}/{1}", emailTemplatePath, "FolioInvoiceConsolidateIInvoiceTemplate.html");

                    using (StreamReader reader = System.IO.File.OpenText(templateFile))
                    {
                        template.Append(reader.ReadToEnd());
                    }

                    byte[] pdfArray = GeneratePdf(template, folioConsolidateInvoiceViewModel);

                    DateTime invoiceDate = Convert.ToDateTime(Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.InvoiceDate), CultureInfo.InvariantCulture);

                    StringBuilder emailBody = new StringBuilder();
                    emailBody.Append("Dear Localites,<br>");
                    emailBody.Append("<br>");
                    emailBody.Append("Greetings !,<br>");
                    emailBody.Append("<br>");
                    emailBody.Append("Please find attached the invoice for the month of " + invoiceDate.ToString("MMMM") + " " + invoiceDate.ToString("yyyy") + ".The invoice is due by 5th of " + invoiceDate.ToString("MMMM") + "<br>");
                    emailBody.Append("<br>");
                    emailBody.Append("If you have questions, comments  or concerns on the invoice please reach out to our Property Manager (or) revert to this mail. <br>");
                    emailBody.Append("<br>");
                    emailBody.Append("We thank you for choosing LOCL to your accommodation requirement. We look forward for a long term relationship with you.<br>");
                    emailBody.Append("<br>");
                    emailBody.Append("Warm Regards,<br>");
                    emailBody.Append("<br>");
                    emailBody.Append("Team LOCL<br>");
                    emailBody.Append("<br>");

                    var toEmail = folioConsolidateInvoiceViewModel.InvoiceDetail.EMail;

                    string subject = "Monthly Invoice";
                    if (pdfArray != null)
                    {
                        isEmailSend = await _emailService.SendEmailAsync(toEmail, subject, Convert.ToString(emailBody), null, null, null, null, null, pdfArray);
                    }
                }

            }

            return isEmailSend;
        }

        private byte[] GeneratePdf(StringBuilder template, FolioConsolidateInvoiceViewModel folioConsolidateInvoiceViewModel)
        {

            template.Replace("$INVOICENO$", folioConsolidateInvoiceViewModel.InvoiceDetail.InvoiceNo);
            template.Replace("$INVOICEDATE$", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.InvoiceDate));
            template.Replace("$ROOMNO$", folioConsolidateInvoiceViewModel.InvoiceDetail.RoomNo);
            template.Replace("$ROOMTYPE$", folioConsolidateInvoiceViewModel.InvoiceDetail.RoomTypeName);
            template.Replace("$PERIODDATE$", String.Concat(Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.PeriodStartDate), "-", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.PeriodEndDate)));
            template.Replace("$DAYS$", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.TotalNights));

            template.Replace("$COMPANY$", folioConsolidateInvoiceViewModel.InvoiceDetail.CompanyName);
            template.Replace("$ADDRESS1$", folioConsolidateInvoiceViewModel.InvoiceDetail.Add1);
            string ADD2 = String.Concat(folioConsolidateInvoiceViewModel.InvoiceDetail.Add2, string.IsNullOrEmpty(folioConsolidateInvoiceViewModel.InvoiceDetail.Add2) ? "" : " ",
                                        folioConsolidateInvoiceViewModel.InvoiceDetail.LandMark, string.IsNullOrEmpty(folioConsolidateInvoiceViewModel.InvoiceDetail.LandMark) ? "" : " ",
                                        folioConsolidateInvoiceViewModel.InvoiceDetail.City, string.IsNullOrEmpty(folioConsolidateInvoiceViewModel.InvoiceDetail.City) ? "" : " ",
                                        folioConsolidateInvoiceViewModel.InvoiceDetail.ZipCode, string.IsNullOrEmpty(folioConsolidateInvoiceViewModel.InvoiceDetail.ZipCode) ? "" : " ",
                                        folioConsolidateInvoiceViewModel.InvoiceDetail.State);

            template.Replace("$ADDRESS2$", ADD2);
            template.Replace("$GSTNO$", folioConsolidateInvoiceViewModel.InvoiceDetail.GSTNo);

            template.Replace("$GUESTNAME$", folioConsolidateInvoiceViewModel.InvoiceDetail.DisplayName);
            template.Replace("$GUESTADDRESS1$", folioConsolidateInvoiceViewModel.InvoiceDetail.MemberAddress);
            template.Replace("$GUESTGST$", "");

            StringBuilder invoiceData = new StringBuilder();
            StringBuilder creditData = new StringBuilder();
            var chargeTotal = 0.00;

            for (var j = 0; j < folioConsolidateInvoiceViewModel.AmtDetail.Count; j++)
            {
                if (folioConsolidateInvoiceViewModel.AmtDetail[j].Charge != null)
                {
                    invoiceData.Append("<tr>");
                    invoiceData.Append("<td width='60%' class='left-margin'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Status_Term + "</td>");
                    invoiceData.Append("<td width='20%' class='text-right'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Charge + "</td>");
                    invoiceData.Append("<td width='20%' class='text-right'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Charge + "</td>");
                    invoiceData.Append("</tr>");
                    chargeTotal = Convert.ToDouble(Convert.ToDecimal(chargeTotal) + Convert.ToDecimal(folioConsolidateInvoiceViewModel.AmtDetail[j].Charge));
                }
                else
                {
                    creditData.Append("<tr>");
                    creditData.Append("<td width='60%' class='left-margin'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Status_Term + "</td>");
                    creditData.Append("<td width='20%' class='text-right'>-" + folioConsolidateInvoiceViewModel.AmtDetail[j].Credit + "</td>");
                    creditData.Append("<td width='20%' class='text-right'>-" + folioConsolidateInvoiceViewModel.AmtDetail[j].Credit + "</td>");
                    creditData.Append("</tr>");
                    chargeTotal = Convert.ToDouble(Convert.ToDecimal(chargeTotal) - Convert.ToDecimal(folioConsolidateInvoiceViewModel.AmtDetail[j].Credit));
                }
            }
            invoiceData.Append(creditData);
            template.Replace("$INVOICEDATA$", Convert.ToString(invoiceData));
            template.Replace("$CHARGETOTAL$", Convert.ToString(chargeTotal));

            StringBuilder taxData = new StringBuilder();
            var taxTotal = 0.00;
            for (var k = 0; k < folioConsolidateInvoiceViewModel.TaxDetail.Count; k++)
            {
                taxData.Append("<tr>");
                taxData.Append("<td class='left-margin'>" + folioConsolidateInvoiceViewModel.TaxDetail[k].AccountName + "</td>");
                taxData.Append("<td class='text-right'>" + folioConsolidateInvoiceViewModel.TaxDetail[k].Rate + "</td>");
                taxData.Append("<td class='text-right'>" + folioConsolidateInvoiceViewModel.TaxDetail[k].TAX + "</td>");
                taxData.Append("</tr>");
                taxTotal = Convert.ToDouble(Convert.ToDecimal(taxTotal) + Convert.ToDecimal(folioConsolidateInvoiceViewModel.TaxDetail[k].TAX));
            }
            template.Replace("$GSTDATA$", Convert.ToString(taxData));
            template.Replace("$GSTTOTAL$", Convert.ToString(taxTotal));


            var GrandTotal = 0.00;
            GrandTotal = Convert.ToDouble(Convert.ToDecimal(chargeTotal)) + Convert.ToDouble(Convert.ToDecimal(taxTotal));

            template.Replace("$GRANDTOTAL$", Convert.ToString(GrandTotal.ToString("0.00")));


            byte[] pdfArray = null;

            var url = _configuration["PDF:URL"];

            ApiResult apiresults = new ApiResult();
            var input = new HtmlContentModel();
            input.HtmlContent = Convert.ToString(template);

            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);

            apiresults = CommonService.CallAPIMethodFromAPI(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            pdfArray = Convert.FromBase64String(apiresults.Data);

            //DateTime invoiceDate = DateTime.ParseExact(Convert.ToString(invoiceList[i].InvoiceDate), "dd-MM-yyyy hh.mm.ss", CultureInfo.InvariantCulture);
            return pdfArray;
        }

        private async Task<byte[]> GenerateReceipt(ReservationTransaction_PaymentReceived paymentModel, string ReceiptNo)
        {
            byte[] PDFArray = null;
            SearchPropertyModel property = new SearchPropertyModel()
            {
                PropertyID = paymentModel.PropertyID,
                PageNum = 1,
                PageSize = 1
            };
            var propertyResult = await PropertyRepository.GetPropertyByID(property);
            var propertyList = propertyResult.Data as PropertyResultVM;

            var companyResult = await CompanyRepository.GetCompanyById(paymentModel.CompanyID);
            var companyList = companyResult.Data as CompanyModel;

            List<dynamic> folioDetail = new List<dynamic>();
            SearchFolioAllTransactioVM folioModal = new SearchFolioAllTransactioVM()
            {
                CompanyID = paymentModel.CompanyID,
                PropertyID = paymentModel.PropertyID,
                ReservationID = paymentModel.ReservationID,
                FolioID = paymentModel.FolioID,
            };
            var folioResult = await FolioRepository.GetFolioDetail(folioModal);
            folioDetail = folioResult.Data as List<dynamic>;

            StringBuilder template = new StringBuilder();
            string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
            string emailTemplatePath = string.Format("{0}/{1}", webRootPath, "EmailTemplate");
            string templateFile = string.Empty;

            templateFile = string.Format("{0}/{1}", emailTemplatePath, "PaymentReceipt.html");

            using (StreamReader reader = System.IO.File.OpenText(templateFile))
            {
                template.Append(reader.ReadToEnd());
            }

            template.Replace("$ADDCompanyName$", companyList.CompanyName);
            template.Replace("$ADDRESS$", propertyList.Address);
            template.Replace("$GUESTNAME$", folioDetail[0].DisplayName);
            template.Replace("$FOLIONO$", folioDetail[0].FolioNo);
            template.Replace("$RECEIPTDATE$", Convert.ToString(DateTime.Now));
            template.Replace("$RECIVED$", paymentModel.UserName);

            StringBuilder receiptData = new StringBuilder();

            receiptData.Append("<tr>");
            receiptData.Append("<td width='20%'>1</td>");
            receiptData.Append("<td width='20%'>" + ReceiptNo + "</td>");
            receiptData.Append("<td width='20%'>" + DateTime.Now + "</td>");
            receiptData.Append("<td class='text-right' width='20%'>" + paymentModel.Amt + "</td>");
            receiptData.Append("<td width='20%'>" + paymentModel.MOP_Term + "</td>");
            receiptData.Append("</tr>");
            receiptData.Append("<tr>");
            receiptData.Append("<th colspan='3'>Total</th>");
            receiptData.Append("<th class='text-right'>" + paymentModel.Amt + "</th>");
            receiptData.Append("<th></th>");
            receiptData.Append("</tr>");

            template.Replace("$RECIEPTDATA$", Convert.ToString(receiptData));

            var url = _configuration["PDF:URL"];

            ApiResult apiresults = new ApiResult();
            var input = new HtmlContentModel();
            input.HtmlContent = Convert.ToString(template);

            var jsonData = JsonConvert.SerializeObject(input, Formatting.Indented);

            apiresults = CommonService.CallAPIMethodFromAPI(url, jsonData, clsCommon.GetEnumDescription(Enums.MethodType.Post));

            PDFArray = Convert.FromBase64String(apiresults.Data);

            return PDFArray;
        }

        private MonthlyReservationExtendData CalculateResBlockDateRate(MonthlyReservationExtendData ReservationData, int NoofStay)
        {
            if (ReservationData.discountData.MinStay <= NoofStay)
            {
                for (var j = 0; j < ReservationData.blockDateRateData.Count; j++)
                {
                    if (string.IsNullOrEmpty(ReservationData.discountData.ApplicableMonths))
                    {
                        int key = j + 1;
                        if (ReservationData.discountData.ApplicableMonths.Contains(key.ToString()))
                        {
                            ReservationData.blockDateRateData[j].isDiscount = true;
                            if (ReservationData.discountData.IsDiscountFlat)
                            {
                                if (ReservationData.discountData.DiscountTransType_Term == "Food Charges")
                                {
                                    ReservationData.blockDateRateData[j].FoodDiscountAmt = ReservationData.discountData.DiscountAmount;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "All")
                                {
                                    ReservationData.blockDateRateData[j].FoodDiscountAmt = ReservationData.discountData.DiscountAmount;
                                    ReservationData.blockDateRateData[j].ServiceDiscountAmt = ReservationData.discountData.DiscountAmount;
                                    ReservationData.blockDateRateData[j].DiscountAmt = ReservationData.discountData.DiscountAmount;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "Service Charges")
                                {
                                    ReservationData.blockDateRateData[j].ServiceDiscountAmt = ReservationData.discountData.DiscountAmount;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "Accommodation")
                                {
                                    ReservationData.blockDateRateData[j].DiscountAmt = ReservationData.discountData.DiscountAmount;
                                }

                            }
                            else
                            {
                                if (ReservationData.discountData.DiscountTransType_Term == "Food Charges")
                                {
                                    ReservationData.blockDateRateData[j].FoodDiscountAmt = ((ReservationData.blockDateRateData[j].FoodAmt + ReservationData.blockDateRateData[j].FoodChargeGST) * ReservationData.discountData.DiscountAmount) / 100;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "All")
                                {
                                    ReservationData.blockDateRateData[j].FoodDiscountAmt = ((ReservationData.blockDateRateData[j].FoodAmt + ReservationData.blockDateRateData[j].FoodChargeGST) * ReservationData.discountData.DiscountAmount) / 100;
                                    ReservationData.blockDateRateData[j].ServiceDiscountAmt = ((ReservationData.blockDateRateData[j].ExtraServiceAmt + ReservationData.blockDateRateData[j].ExtraServiceGST) * ReservationData.discountData.DiscountAmount) / 100;
                                    ReservationData.blockDateRateData[j].DiscountAmt = ((ReservationData.blockDateRateData[j].RackRate + ReservationData.blockDateRateData[j].RackRateGST) * ReservationData.discountData.DiscountAmount) / 100;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "Service Charges")
                                {
                                    ReservationData.blockDateRateData[j].ServiceDiscountAmt = ((ReservationData.blockDateRateData[j].ExtraServiceAmt + ReservationData.blockDateRateData[j].ExtraServiceGST) * ReservationData.discountData.DiscountAmount) / 100;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "Accommodation")
                                {
                                    ReservationData.blockDateRateData[j].DiscountAmt = ((ReservationData.blockDateRateData[j].RackRate + ReservationData.blockDateRateData[j].RackRateGST) * ReservationData.discountData.DiscountAmount) / 100;
                                }
                            }
                        }
                    }
                    else
                    {
                        ReservationData.blockDateRateData[j].isDiscount = true;
                        if (ReservationData.discountData.IsDiscountFlat)
                        {
                            if (ReservationData.discountData.DiscountTransType_Term == "Food Charges")
                            {
                                ReservationData.blockDateRateData[j].FoodDiscountAmt = ReservationData.discountData.DiscountAmount;
                            }
                            else if (ReservationData.discountData.DiscountTransType_Term == "All")
                            {
                                ReservationData.blockDateRateData[j].FoodDiscountAmt = ReservationData.discountData.DiscountAmount;
                                ReservationData.blockDateRateData[j].ServiceDiscountAmt = ReservationData.discountData.DiscountAmount;
                                ReservationData.blockDateRateData[j].DiscountAmt = ReservationData.discountData.DiscountAmount;
                            }
                            else if (ReservationData.discountData.DiscountTransType_Term == "Service Charges")
                            {
                                ReservationData.blockDateRateData[j].ServiceDiscountAmt = ReservationData.discountData.DiscountAmount;
                            }
                            else if (ReservationData.discountData.DiscountTransType_Term == "Accommodation")
                            {
                                ReservationData.blockDateRateData[j].DiscountAmt = ReservationData.discountData.DiscountAmount;
                            }

                        }
                        else
                        {
                            if (ReservationData.discountData.DiscountTransType_Term == "Food Charges")
                            {
                                ReservationData.blockDateRateData[j].FoodDiscountAmt = ((ReservationData.blockDateRateData[j].FoodAmt + ReservationData.blockDateRateData[j].FoodChargeGST) * ReservationData.discountData.DiscountAmount) / 100;
                            }
                            else if (ReservationData.discountData.DiscountTransType_Term == "All")
                            {
                                ReservationData.blockDateRateData[j].FoodDiscountAmt = ((ReservationData.blockDateRateData[j].FoodAmt + ReservationData.blockDateRateData[j].FoodChargeGST) * ReservationData.discountData.DiscountAmount) / 100;
                                ReservationData.blockDateRateData[j].ServiceDiscountAmt = ((ReservationData.blockDateRateData[j].ExtraServiceAmt + ReservationData.blockDateRateData[j].ExtraServiceGST) * ReservationData.discountData.DiscountAmount) / 100;
                                ReservationData.blockDateRateData[j].DiscountAmt = ((ReservationData.blockDateRateData[j].RackRate + ReservationData.blockDateRateData[j].RackRateGST) * ReservationData.discountData.DiscountAmount) / 100;
                            }
                            else if (ReservationData.discountData.DiscountTransType_Term == "Service Charges")
                            {
                                ReservationData.blockDateRateData[j].ServiceDiscountAmt = ((ReservationData.blockDateRateData[j].ExtraServiceAmt + ReservationData.blockDateRateData[j].ExtraServiceGST) * ReservationData.discountData.DiscountAmount) / 100;
                            }
                            else if (ReservationData.discountData.DiscountTransType_Term == "Accommodation")
                            {
                                ReservationData.blockDateRateData[j].DiscountAmt = ((ReservationData.blockDateRateData[j].RackRate + ReservationData.blockDateRateData[j].RackRateGST) * ReservationData.discountData.DiscountAmount) / 100;
                            }
                        }

                    }
                }

                for (var n = 0; n < ReservationData.resServiceData.Count; n++)
                {
                    decimal? amount = 0;
                    decimal? amtTax = 0;
                    string discountId = "";
                    decimal? discAmount = 0;
                    int index = ReservationData.blockDateRateData.FindIndex(c => c.date == ReservationData.resServiceData[n].date);
                    if (index >= 0 && index != null)
                    {
                        var rawData = ReservationData.blockDateRateData[index];
                        if (rawData.isDiscount)
                        {
                            if (ReservationData.discountData.IsDiscountFlat)
                            {
                                amount = Convert.ToDecimal(ReservationData.resServiceData[n].Amt - ReservationData.discountData.DiscountAmount);
                                if (ReservationData.discountData.DiscountTransType_Term == "Food Charges" && ReservationData.resServiceData[n].ItemType_Term == "Food" && !string.IsNullOrEmpty(ReservationData.resServiceData[n].RateID))
                                {
                                    discAmount = ReservationData.discountData.DiscountAmount;
                                    discountId = ReservationData.discountData.DiscountID;
                                    ReservationData.resServiceData[n].Total = ReservationData.resServiceData[n].Total - ReservationData.discountData.DiscountAmount;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "Service Charges" && ReservationData.resServiceData[n].ItemType_Term == "Service" && !string.IsNullOrEmpty(ReservationData.resServiceData[n].RateID))
                                {
                                    discAmount = ReservationData.discountData.DiscountAmount;
                                    discountId = ReservationData.discountData.DiscountID;
                                    ReservationData.resServiceData[n].Total = ReservationData.resServiceData[n].Total - ReservationData.discountData.DiscountAmount;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "All" && !string.IsNullOrEmpty(ReservationData.resServiceData[n].RateID))
                                {
                                    discAmount = ReservationData.discountData.DiscountAmount;
                                    discountId = ReservationData.discountData.DiscountID;
                                    ReservationData.resServiceData[n].Total = ReservationData.resServiceData[n].Total - ReservationData.discountData.DiscountAmount;
                                }
                            }
                            else
                            {
                                amount = ((ReservationData.resServiceData[n].Amt) * ReservationData.discountData.DiscountAmount) / 100;
                                amtTax = ((ReservationData.resServiceData[n].TAX) * ReservationData.discountData.DiscountAmount) / 100;
                                if (ReservationData.discountData.DiscountTransType_Term == "Food Charges" && ReservationData.resServiceData[n].ItemType_Term == "Food" && !string.IsNullOrEmpty(ReservationData.resServiceData[n].RateID))
                                {
                                    discAmount = amount + amtTax;
                                    discountId = ReservationData.discountData.DiscountID;
                                    ReservationData.resServiceData[n].Total = ReservationData.resServiceData[n].Total - discAmount;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "Service Charges" && (ReservationData.resServiceData[n].ItemType_Term == "Service" || ReservationData.resServiceData[n].ItemType_Term == "Laundry") && !string.IsNullOrEmpty(ReservationData.resServiceData[n].RateID))
                                {
                                    discAmount = amount + amtTax;
                                    discountId = ReservationData.discountData.DiscountID;
                                    ReservationData.resServiceData[n].Total = ReservationData.resServiceData[n].Total - discAmount;
                                }
                                else if (ReservationData.discountData.DiscountTransType_Term == "All" && !string.IsNullOrEmpty(ReservationData.resServiceData[n].RateID))
                                {
                                    discAmount = amount + amtTax;
                                    discountId = ReservationData.discountData.DiscountID;
                                    ReservationData.resServiceData[n].Total = ReservationData.resServiceData[n].Total - discAmount;
                                }
                            }

                        }
                    }

                    ReservationData.resServiceData[n].DiscountAmt = discAmount;
                    ReservationData.resServiceData[n].DiscountID = discountId;
                }
            }

            return ReservationData;
        }

        #endregion


        #region Print Invoice
        [HttpPost]
        [Route("GetInvoiceByID")]
        public async Task<ActionResult<ApiResult>> GetInvoiceByID(SearchFolioInvoiceList input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await FolioRepository.FolioMonthlyConsolidateInvoice(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        FolioConsolidateInvoiceViewModel folioConsolidateInvoiceViewModel = new FolioConsolidateInvoiceViewModel();
                        folioConsolidateInvoiceViewModel = spResult.Data;

                        StringBuilder template = new StringBuilder();
                        string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
                        string emailTemplatePath = string.Format("{0}/{1}", webRootPath, "EmailTemplate");
                        string templateFile = string.Empty;

                        templateFile = string.Format("{0}/{1}", emailTemplatePath, "FolioInvoiceConsolidateIInvoiceTemplate.html");

                        using (StreamReader reader = System.IO.File.OpenText(templateFile))
                        {
                            template.Append(reader.ReadToEnd());
                        }

                        byte[] pdfArray = GeneratePdf(template, folioConsolidateInvoiceViewModel);

                        if (pdfArray != null)
                        {
                            result.Success = true;
                            result.Data = new
                            {
                                InvoicePDF = pdfArray
                            };
                            result.StatusCode = 1;
                        }
                        else
                        {
                            result.Success = false;
                            result.Data = new { };
                            result.StatusCode = 0;
                            result.Message = "Invoice PDF not Generated.";
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetInvoiceByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetInvoiceByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}