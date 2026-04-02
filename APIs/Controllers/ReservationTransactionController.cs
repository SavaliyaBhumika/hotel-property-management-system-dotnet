using System;
using System.Collections.Generic;
using System.IO;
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
    [Authorize]
    [Route("api/v1/ReservationTransaction")]
    [ApiController]
    public class ReservationTransactionController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        public ReservationTransactionController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, System.Security.Claims.ClaimsPrincipal principal, IHostingEnvironment hostingEnvironment, IConfiguration configuration, IEmailService emailService)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
            _emailService = emailService;
        }

        [HttpPost]
        [Route("AllTransactionVoid")]
        [RoleCheck(MenuName = Constants.MenuName.VoidTransaction, ModuleName_Term = Constants.ModuleName.UserAccessRight, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> AllTransactionVoid(ReservationTransaction_AllTransactionVoidModel input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.VoidByUserID = clsCommon.GetLogInUserId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                var spResult = await ReservationTransactionRepository.AllTransactionVoid(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.CommonErrorMessage.RecordSave;

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "AllTransactionVoid", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "AllTransactionVoid", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("CheckEntriesInLedger")]
        public async Task<ActionResult<ApiResult>> CheckEntriesInLedger(ReservationTransaction_CheckEntriesInLedger input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                var spResult = await ReservationTransactionRepository.CheckEntriesInLedger(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.CommonErrorMessage.RecordSave;

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckEntriesInLedger", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckEntriesInLedger", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("DepositReceived")]
        public async Task<ActionResult<ApiResult>> DepositReceived(ReservationTransaction_DepositReceived input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            input.UserID = clsCommon.GetLogInUserId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.DepositReceived(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositReceived", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositReceived", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("DepositRefund")]
        [RoleCheck(MenuName = Constants.MenuName.DepositTransaction, ModuleName_Term = Constants.ModuleName.UserAccessRight, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DepositRefund(ReservationTransaction_DepositRefund input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            input.UserID = clsCommon.GetLogInUserId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.DepositRefund(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositRefund", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositRefund", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("DepositTransferred")]
        [RoleCheck(MenuName = Constants.MenuName.DepositTransaction, ModuleName_Term = Constants.ModuleName.UserAccessRight, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> DepositTransferred(ReservationTransaction_DepositTransferred input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            input.UserID = clsCommon.GetLogInUserId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };
                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.DepositTransferred(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositTransferred", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DepositTransferred", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("PaymentReceived")]
        public async Task<ActionResult<ApiResult>> PaymentReceived(ReservationTransaction_PaymentReceived input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            input.UserID = clsCommon.GetLogInUserId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };
                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.PaymentReceived(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            string BookID = spResult.Data.GetType().GetProperty("BookID").GetValue(spResult.Data, null);
                            string ReceiptNo = spResult.Data.GetType().GetProperty("ReceiptNo").GetValue(spResult.Data, null);
                            byte[] pdfArray = await GenerateReceipt(input, ReceiptNo);

                            SearchEmailTempleteVM searchEmailTemplate = new SearchEmailTempleteVM()
                            {
                                OperationType_Term = "Payment Received",
                                CompanyID = input.CompanyID,
                                PageNum = 1,
                                PageSize = 100
                            };
                            var templateResult = await EmailTemplateRepository.GetEmailTemplateByID(searchEmailTemplate);
                            var emailTemplate = templateResult.Data as EmailTemplateResultVM;

                            SearchEmailConfigVM searchConfig = new SearchEmailConfigVM()
                            {
                                EMailAccountID = emailTemplate.EMailAccountID,
                                CompanyID = input.CompanyID,
                                PageNum = 1,
                                PageSize = 100
                            };
                            var emailConfigResult = await EmailConfigRepository.GetEmailConfigByID(searchConfig);
                            var emailConfig = emailConfigResult.Data as EmailConfigResultVm;

                            SearchReservationVM searchReservation = new SearchReservationVM()
                            {
                                CompanyID = input.CompanyID,
                                PropertyID = input.PropertyID,
                                ReservationID = input.ReservationID,
                                PageNum = 1,
                                PageSize = 100
                            };
                            var reservationResult = await ReservationRepository.GetReservationAllDetailsByID(searchReservation);
                            var reservationDetail = reservationResult.Data as ReservationViewModel;

                            var toEmail = reservationDetail.Member.EMail;
                            string subject = "Payment Received";

                            await _emailService.SendEmailAsync(toEmail, subject, emailTemplate.EMailBody, null, emailConfig.EMail, emailConfig.Password, emailConfig.OutgoingMailServer, emailConfig.PortNo, pdfArray,"PaymentReceipt.pdf");

                            result.Success = true;
                            result.Data = new {
                                BookID = BookID,
                                pdfArray = pdfArray
                            };
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PaymentReceived", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PaymentReceived", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("PostAccommodationCharge")]
        public async Task<ActionResult<ApiResult>> PostAccommodationCharge(ReservationTransaction_PostAccommodationCharge input)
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
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };


                var spResult = await ReservationTransactionRepository.PostAccommodationCharge(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.CommonErrorMessage.RecordSave;

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PostAccommodationCharge", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PostAccommodationCharge", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("PostAmountInAccount")]
        public async Task<ActionResult<ApiResult>> PostAmountInAccount(ReservationTransaction_PostAmountInAccount input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.PostAmountInAccount(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PostAmountInAccount", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PostAmountInAccount", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("PostServiceCharge")]
        public async Task<ActionResult<ApiResult>> PostServiceCharge(List<ReservationTransaction_PostServiceCharge> input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                for(var i = 0;i < input.Count; i++)
                {
                    input[i].CompanyID = clsCommon.GetCompanyId(userIdentity);
                    input[i].PropertyID = clsCommon.GetPropertyId(userIdentity);
                    input[i].UserID = clsCommon.GetLogInUserId(userIdentity);

                    var spResult = await ReservationTransactionRepository.PostServiceCharge(input[i]);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PostServiceCharge", spResult.Message));
                        }
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PostServiceCharge", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("PostTransactionDiscount")]
        [RoleCheck(MenuName = Constants.MenuName.DiscountTransaction, ModuleName_Term = Constants.ModuleName.UserAccessRight, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> PostTransactionDiscount(ReservationTransaction_PostTransactionDiscount input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            input.DiscountByUserID = clsCommon.GetLogInUserId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };


                var spResult = await ReservationTransactionRepository.PostTransactionDiscount(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.CommonErrorMessage.RecordSave;

                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PostTransactionDiscount", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "PostTransactionDiscount", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("QuickPostInAccount")]
        public async Task<ActionResult<ApiResult>> QuickPostInAccount(ReservationTransaction_QuickPostInAccount input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            input.UserID = clsCommon.GetLogInUserId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.QuickPostInAccount(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "QuickPostInAccount", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "QuickPostInAccount", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("QuickPostInService")]
        public async Task<ActionResult<ApiResult>> QuickPostInService(ReservationTransaction_QuickPostInService input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            input.UserID = clsCommon.GetLogInUserId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.QuickPostInService(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "QuickPostInService", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "QuickPostInService", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("RefundPayment")]
        public async Task<ActionResult<ApiResult>> RefundPayment(ReservationTransaction_RefundPayment input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            input.UserID = clsCommon.GetLogInUserId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.RefundPayment(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "RefundPayment", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "RefundPayment", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("TransactionOverride")]
        [RoleCheck(MenuName = Constants.MenuName.OverrideTransaction, ModuleName_Term = Constants.ModuleName.UserAccessRight, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> TransactionOverride(ReservationTransaction_TransactionOverride input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.OverrideByUserID = clsCommon.GetLogInUserId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                if (input.OverrideAmt > 0)
                {
                    var spResult = await ReservationTransactionRepository.TransactionOverride(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "TransactionOverride", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "TransactionOverride", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("TransactionVoid")]
        public async Task<ActionResult<ApiResult>> TransactionVoid(ReservationTransaction_TransactionVoid input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };


                var spResult = await ReservationTransactionRepository.TransactionVoid(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.CommonErrorMessage.RecordSave;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "TransactionVoid", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "TransactionVoid", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("UpdateCurrentBalance")]
        public async Task<ActionResult<ApiResult>> UpdateCurrentBalance(ReservationTransaction_UpdateCurrentBalance input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };

                if (input.Amt > 0)
                {
                    var spResult = await ReservationTransactionRepository.UpdateCurrentBalance(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CommonErrorMessage.RecordSave;

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCurrentBalance", spResult.Message));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCurrentBalance", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetItemTax")]
        public async Task<ActionResult<ApiResult>> GetItemTax(string ItemID, decimal ItemAmt)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordMessage
                };


                var spResult = await ReservationTransactionRepository.GetItemTax(ItemID, ItemAmt);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetItemTax", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetItemTax", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetAccountTax")]
        public async Task<ActionResult<ApiResult>> GetAccountTax(string AccountID, decimal Amt)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordMessage
                };


                var spResult = await ReservationTransactionRepository.GetAccountTax(AccountID, Amt);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountTax", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAccountTax", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("CalculateCheckInPayment")]
        public async Task<ActionResult<ApiResult>> CalculateCheckInPayment(ReservationTransaction_CalculateCheckInPayment input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };


                var spResult = await ReservationTransactionRepository.CalculateCheckInPayment(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.CommonErrorMessage.RecordMessage;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CalculateCheckInPayment", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CalculateCheckInPayment", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        [HttpPost]
        [Route("GetCancelReservationCharges")]
        public async Task<ActionResult<ApiResult>> GetCancelReservationCharges(ReservationTransaction_GetCancelReservationCharges input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InternalServerError
                };


                var spResult = await ReservationTransactionRepository.GetCancelReservationCharges(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.CommonErrorMessage.RecordMessage;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CancelReservationCharges", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CancelReservationCharges", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #region Private Function
        private async Task<byte[]> GenerateReceipt(ReservationTransaction_PaymentReceived paymentModel,string ReceiptNo)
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
            receiptData.Append("<td width='20%'>"+ ReceiptNo + "</td>");
            receiptData.Append("<td width='20%'>"+DateTime.Now+"</td>");
            receiptData.Append("<td class='text-right' width='20%'>"+paymentModel.Amt+"</td>");
            receiptData.Append("<td width='20%'>"+paymentModel.MOP_Term+"</td>");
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

        #endregion
    }
}