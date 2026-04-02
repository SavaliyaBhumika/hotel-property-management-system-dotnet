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
    [Authorize]
    [Route("api/v1/Reservation")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        private readonly IEmailService _emailService;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;
        public ReservationController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, System.Security.Claims.ClaimsPrincipal principal, IEmailService emailService, IHostingEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;

        }
        #region Reservation 

        [HttpPost]
        [Route("GetReservationList")]
        [RoleCheck(MenuName = "Reservation List", ModuleName_Term = "Frontdesk", ActionType = "View")]
        public async Task<ActionResult<ApiResult>> GetReservationList()
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            SearchReservationVM input = new SearchReservationVM();
            input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
            input.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            input.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            //var start = Request.Form["start"].FirstOrDefault();
            var draw = Request.Form["draw"].FirstOrDefault();

            if (Request.Form["CheckInDate"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["CheckInDate"].FirstOrDefault()))
                {
                    input.CheckInDate = Convert.ToDateTime(Request.Form["CheckInDate"].FirstOrDefault());
                }
            }
            if (Request.Form["CheckOutDate"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["CheckOutDate"].FirstOrDefault()))
                {
                    input.CheckOutDate = Convert.ToDateTime(Request.Form["CheckOutDate"].FirstOrDefault());
                }
            }
            input.CorporateID = Request.Form["CorporateID"].FirstOrDefault();
            input.MemberName = Request.Form["MemberName"].FirstOrDefault();
            input.ReservationNo = Request.Form["ReservationNo"].FirstOrDefault();
            input.ReservationStatus_Term = Request.Form["ReservationStatus_Term"].FirstOrDefault();
            input.RoomNo = Request.Form["RoomNo"].FirstOrDefault();
            input.RoomTypeID = Request.Form["RoomTypeID"].FirstOrDefault();
            input.DiscountID = Request.Form["DiscountID"].FirstOrDefault();
            input.RateCardID = Request.Form["RateCardID"].FirstOrDefault();

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await ReservationRepository.GetListBySearch(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        RoleCheckModel roleCheck = RoleRightsRepository.GetRoleDataByMenuNameAndRoleID(Constants.ModuleName.Frontdesk, Constants.MenuName.ReservationList, clsCommon.GetRoleIds(userIdentity), clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));

                        result.Success = true;
                        result.Data = new { List = spResult.Data, ExportRole = roleCheck.IsExport };
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetReservationAllDetailsByID")]
        public async Task<ActionResult<ApiResult>> GetReservationAllDetailsByID(SearchReservationVM input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await ReservationRepository.GetReservationAllDetailsByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationAllDetailsByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationAllDetailsByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        [Authorize]
        [HttpPost]
        [Route("ReservationAddEdit")]
        [RoleCheck(MenuName = "Reservation List", ModuleName_Term = "Frontdesk", ActionType = "Create/Update")]
        public async Task<ActionResult<ApiResult>> ReservationAddEdit([FromForm] ReservationViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.Reservation.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.Reservation.PropertyID = clsCommon.GetPropertyId(userIdentity);

                if (string.IsNullOrEmpty(input.Member.MemberID))
                {
                    string strChkDataDuplication = BaseDataProvider.CheckDataDuplication("MemberID", "res_member", input.Member.MemberID, "CompanyID", clsCommon.GetCompanyId(userIdentity), null, null, "MobileNo", Convert.ToString(input.Member.MobileNo).Trim(), "EMail", Convert.ToString(input.Member.EMail).Trim());

                    if (!string.IsNullOrEmpty(strChkDataDuplication))
                    {
                        result.Success = false;
                        result.Message = string.Format("{0} {1}", "Member", "Already Exists With This Details,So Search And Select Member");
                        result.StatusValueCode = 1;
                        return result;
                    }
                }


                if (input.Reservation.ReservationStatus_Term.ToUpper() == "UNCONFIRMED")
                {
                    input.Reservation.RoomNo = null;
                    input.Reservation.RoomID = null;

                }
                if (!string.IsNullOrEmpty(input.Reservation.ReservationID))
                {
                    var spReservation = await ReservationRepository.GetByID(input.Reservation.ReservationID);

                    if (spReservation != null)
                    {
                        if (spReservation.Success)
                        {

                            if (spReservation.Data != null)
                            {
                                ReservationModel reservation = spReservation.Data as ReservationModel;
                                if (reservation != null && !string.IsNullOrEmpty(reservation.ReservationID))
                                {
                                    reservation.RoomTypeName = input.Reservation.RoomTypeName;
                                    reservation.CheckInDate = input.Reservation.CheckInDate;
                                    reservation.RateID = input.Reservation.RateID;
                                    reservation.StayType_Term = input.Reservation.StayType_Term;
                                    reservation.NoOfStay = input.Reservation.NoOfStay;
                                    reservation.CheckOutDate = input.Reservation.CheckOutDate;
                                    reservation.DiscountID = input.Reservation.DiscountID;
                                    reservation.RoomTypeID = input.Reservation.RoomTypeID;
                                    reservation.DefaultMOP_Term = input.Reservation.DefaultMOP_Term;

                                    reservation.RoomTypeName = input.Reservation.RoomTypeName;
                                    reservation.RoomNo = input.Reservation.RoomNo;
                                    reservation.RoomID = input.Reservation.RoomID;
                                    input.Reservation = reservation;
                                }
                            }
                        }
                    }
                }
                else
                {
                    input.Reservation.ReservationStatus_Term = "UnConfirmed";
                }

                var spResult = await ReservationRepository.InsertUpdate(input, clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAccount", result.Message));

                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAccount", result.Message));
                return Ok(result);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("ConfirmedReservationStatus")]
        public async Task<ActionResult<ApiResult>> ConfirmedReservationStatus(ChangeReservationStatusViewModel_Member input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                if (!string.IsNullOrEmpty(input.ReservationID))
                {
                    var spReservation = await ReservationRepository.GetByID(input.ReservationID);

                    if (spReservation != null)
                    {
                        if (spReservation.Success)
                        {

                            if (spReservation.Data != null)
                            {
                                ReservationModel reservation = spReservation.Data as ReservationModel;
                                if (reservation != null && !string.IsNullOrEmpty(reservation.ReservationID))
                                {
                                    if (reservation.ReservationStatus_Term.ToUpper() == "UNCONFIRMED")
                                    {
                                        reservation.ReservationStatus_Term = "Confirmed";

                                        var spResult = await ReservationRepository.Update(reservation);

                                        if (spResult != null)
                                        {
                                            if (spResult.Success)
                                            {
                                                result.Success = true;
                                                result.Data = reservation.ReservationStatus_Term;
                                                result.Message = spResult.Message;
                                            }
                                            else
                                            {
                                                result.Success = false;
                                                result.Message = spResult.Message;
                                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAccount", result.Message));

                                            }
                                        }
                                    }

                                }
                            }
                        }
                    }
                }


                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAccount", result.Message));
                return Ok(result);
            }
        }

        [HttpPost]
        [Route("GetByID")]
        public async Task<ActionResult<ApiResult>> GetByID(SearchReservationVM input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await ReservationRepository.GetByID(input.ReservationID);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("CheckInReservation")]
        [RoleCheck(MenuName = Constants.MenuName.CheckIn, ModuleName_Term = "Frontdesk", ActionType = "CREATE")]
        public async Task<ActionResult<ApiResult>> CheckInReservation(ReservationCheckInReservationModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                input.UserID = clsCommon.GetLogInUserId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InvalidRequest
                };

                if (
                    !string.IsNullOrEmpty(input.ReservationID) &&
                    !string.IsNullOrEmpty(input.CompanyID) &&
                    !string.IsNullOrEmpty(input.PropertyID) &&
                    !string.IsNullOrEmpty(input.UserID) &&
                    !string.IsNullOrEmpty(input.CounterID) &&
                    input.UpdateLog != null
                    )
                {
                    if (!string.IsNullOrEmpty(input.RoomID) && !string.IsNullOrEmpty(input.RoomNo))
                    {
                        var spReservation = await ReservationRepository.GetByID(input.ReservationID);

                        if (spReservation != null)
                        {
                            if (spReservation.Success)
                            {
                                if (spReservation.Data != null)
                                {
                                    ReservationModel reservation = spReservation.Data as ReservationModel;
                                    if (reservation != null && !string.IsNullOrEmpty(reservation.ReservationID) && input.UpdateLog == reservation.UpdateLog)
                                    {
                                        reservation.RoomID = input.RoomID;
                                        reservation.RoomNo = input.RoomNo;
                                        var spResult = await ReservationRepository.Update(reservation);
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Message = "This infromation was updated by another user";
                                    }
                                }
                            }
                        }
                    }

                    SearchReservationVM model = new SearchReservationVM();
                    model.CompanyID = input.CompanyID;
                    model.PropertyID = input.PropertyID;
                    model.ReservationID = input.ReservationID;
                    var ReservationCheckData = await ReservationRepository.GetReservationAllDetailsByID(model);

                    if (ReservationCheckData != null)
                    {
                        if (ReservationCheckData.Success)
                        {
                            if (ReservationCheckData.Data != null)
                            {
                                ReservationViewModel ReservationDetails = ReservationCheckData.Data as ReservationViewModel;
                                if (ReservationDetails != null)
                                {
                                    bool CheckInReservationMemberBankDetailsValidation = false;
                                    bool CheckInReservationDepositValidation = false;
                                    bool CheckInReservationMemberDocumentValidation = false;

                                    if (ReservationDetails.Reservation.TotalDeposit != null && ReservationDetails.Reservation.TotalDeposit > 0)
                                    {
                                        CheckInReservationDepositValidation = true;
                                    }

                                    if (ReservationDetails.MemBankDetail != null && !string.IsNullOrEmpty(ReservationDetails.MemBankDetail.MemBankDetailID))
                                    {
                                        CheckInReservationMemberBankDetailsValidation = true;
                                    }

                                    if (ReservationDetails.MemberDocument != null && ReservationDetails.MemberDocument.Count > 0)
                                    {
                                        CheckInReservationMemberDocumentValidation = true;
                                    }

                                    if (!CheckInReservationMemberBankDetailsValidation || !CheckInReservationDepositValidation || !CheckInReservationMemberDocumentValidation)
                                    {
                                        ReservationConfigVM RCInput = new ReservationConfigVM();
                                        RCInput.CompanyID = clsCommon.GetCompanyId(userIdentity);
                                        RCInput.PropertyID = clsCommon.GetPropertyId(userIdentity);

                                        var RCspResult = await ReservationConfigRepository.GetReservationConfig(RCInput);

                                        if (RCspResult != null)
                                        {
                                            if (RCspResult.Success)
                                            {
                                                ReservationConfigViewModel recvm = RCspResult.Data == null ? new ReservationConfigViewModel() : RCspResult.Data as ReservationConfigViewModel;
                                                if (recvm != null)
                                                {
                                                    if (!recvm.IsGuestBankInformationRequired)
                                                    {
                                                        CheckInReservationMemberBankDetailsValidation = true;
                                                    }

                                                    if (!recvm.IsShowDepositCompulsoryOnCheckIn)
                                                    {
                                                        CheckInReservationDepositValidation = true;
                                                    }

                                                    if (!recvm.IsGuestIdentityCompulsoryOnCheckIn)
                                                    {
                                                        CheckInReservationMemberDocumentValidation = true;
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    decimal CheckInPayment = 0;
                                    ReservationTransaction_CalculateCheckInPayment inputCheckInPayment = new ReservationTransaction_CalculateCheckInPayment();
                                    inputCheckInPayment.ReservationID = ReservationDetails.Reservation.ReservationID;
                                    inputCheckInPayment.IsForCheckIn = true;
                                    inputCheckInPayment.CheckInDate = ReservationDetails.Reservation.CheckInDate.Value;
                                    inputCheckInPayment.CompanyID = clsCommon.GetCompanyId(userIdentity);
                                    inputCheckInPayment.PropertyID = clsCommon.GetPropertyId(userIdentity);
                                    var CheckInPaymentData = await ReservationTransactionRepository.CalculateCheckInPayment(inputCheckInPayment);
                                    if (CheckInPaymentData != null)
                                    {
                                        if (CheckInPaymentData.Success)
                                        {
                                            if (CheckInPaymentData.Data != null)
                                            {
                                                if (CheckInPaymentData.Data.GetType().GetProperty("Amt").GetValue(CheckInPaymentData.Data, null) != null)
                                                {
                                                    CheckInPayment = CheckInPaymentData.Data.GetType().GetProperty("Amt").GetValue(CheckInPaymentData.Data, null);
                                                }
                                            }
                                        }
                                    }

                                    if (
                                            !string.IsNullOrEmpty(ReservationDetails.Reservation.RoomID) &&
                                            CheckInReservationDepositValidation &&
                                             CheckInReservationMemberBankDetailsValidation &&
                                            ReservationDetails.Reservation.FolioBalance != null && ReservationDetails.Reservation.FolioBalance > 0 &&
                                            ReservationDetails.Reservation.CheckInDate.Value.Date == DateTime.Now.Date &&
                                            CheckInReservationMemberDocumentValidation &&
                                             ReservationDetails.Reservation.FolioBalance >= CheckInPayment
                                       )
                                    {
                                        input.UpdateLog = ReservationDetails.Reservation.UpdateLog;
                                        var CheckInResponce = await ReservationRepository.CheckInReservation(input);
                                        if (CheckInResponce != null)
                                        {
                                            if (CheckInResponce.Success)
                                            {
                                                #region Generate Invoice

                                                List<dynamic> folioDetail = new List<dynamic>();
                                                SearchFolioAllTransactioVM folioModal = new SearchFolioAllTransactioVM()
                                                {
                                                    CompanyID = input.CompanyID,
                                                    PropertyID = input.PropertyID,
                                                    ReservationID = input.ReservationID,
                                                    FolioID = ReservationDetails.Reservation.MemberFolioID,
                                                };
                                                var folioResult = await FolioRepository.GetFolioDetail(folioModal);
                                                folioDetail = folioResult.Data as List<dynamic>;

                                                List<ViewFolioViewModel> transactionList = new List<ViewFolioViewModel>();
                                                List<dynamic> invoiceDetail = new List<dynamic>();
                                                SearchFolioAllTransactioVM transactionModal = new SearchFolioAllTransactioVM()
                                                {
                                                    CompanyID = input.CompanyID,
                                                    PropertyID = input.PropertyID,
                                                    ReservationID = input.ReservationID,
                                                    FolioID = ReservationDetails.Reservation.MemberFolioID,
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
                                                            AdjustmentType_Term = string.IsNullOrEmpty(transactionList[k].AdjustmentType_Term) ? null : transactionList[k].AdjustmentType_Term,
                                                            AdjustmentAmt = 0,
                                                        };
                                                        invoiceDetail.Add(transaction);
                                                        // await ReservationTransactionRepository.PostServiceCharge(postservice);
                                                    }

                                                    var dueAmt = transactionList.Sum(x => x.Charge) - transactionList.Sum(x => x.Payment);
                                                    FolioInvoiceModel invoiceData = new FolioInvoiceModel()
                                                    {
                                                        CompanyID = input.CompanyID,
                                                        PropertyID = input.PropertyID,
                                                        MemberID = ReservationDetails.Reservation.MemberID,
                                                        BillTo_Term = "Member",
                                                        BillAmt = transactionList.Sum(x => Convert.ToInt32(x.Charge)),
                                                        ReceivedAmt = transactionList.Sum(x => Convert.ToInt32(x.Payment)),
                                                        DueAmt = dueAmt,
                                                        TAX = transactionList.Sum(x => Convert.ToInt32(x.TAX)),
                                                        BillingLocation_Term = "frontdesk",
                                                        ReservationID = input.ReservationID,
                                                        AssociationID = ReservationDetails.Reservation.MemberFolioID,
                                                        FolioID = ReservationDetails.Reservation.MemberFolioID,
                                                        PeriodStartDate = DateTime.Now,
                                                        PeriodEndDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, 1).AddDays(-1),
                                                        TotalNights = folioDetail[0].NoOfStay,
                                                        InvoiceDetail = JsonConvert.SerializeObject(invoiceDetail),
                                                        IsEmail = true,
                                                        UserID = input.UserID,
                                                        BalanceAmt = folioDetail[0].Balance
                                                    };

                                                    var generatedInvoice = await FolioRepository.InsertFolioInvoice(invoiceData);
                                                    if (generatedInvoice.Success && generatedInvoice.Data != null)
                                                    {
                                                        #region Invoice Payment Insert
                                                        List<dynamic> invoicePayment = invoiceDetail.Where(c => c.Status_Term == "Amount Received").ToList();
                                                        if (invoicePayment.Count > 0)
                                                        {
                                                            for (var j = 0; j < invoicePayment.Count; j++)
                                                            {
                                                                FolioInvoicePayment invoicePaymentInput = new FolioInvoicePayment()
                                                                {
                                                                    CompanyID = input.CompanyID,
                                                                    PropertyID = input.PropertyID,
                                                                    InvoiceID = generatedInvoice.Data,
                                                                    ReservationID = input.ReservationID,
                                                                    FolioID = ReservationDetails.Reservation.MemberFolioID,
                                                                    PaymentBookID = invoicePayment[j].BookID,
                                                                    EntryDate = invoicePayment[j].EntryDate,
                                                                    SettleAmt = invoicePayment[j].Rate,
                                                                    NoOfDays = folioDetail[0].NoOfStay
                                                                };

                                                                await FolioRepository.FolioInvoicePaymentReceived(invoicePaymentInput);
                                                            }
                                                        }
                                                        #endregion
                                                        #region Generate PDF
                                                        SearchFolioInvoiceList invoice = new SearchFolioInvoiceList()
                                                        {
                                                            CompanyID = input.CompanyID,
                                                            PropertyID = input.PropertyID,
                                                            ReservationID = input.ReservationID,
                                                            FolioID = ReservationDetails.Reservation.MemberFolioID,
                                                            InvoiceID = generatedInvoice.Data,
                                                        };
                                                        var spResult = await FolioRepository.FolioCheckOutInvoice(invoice);
                                                        if (spResult != null)
                                                        {
                                                            bool isEmailSend = false;
                                                            if (spResult.Success)
                                                            {
                                                                FolioConsolidateInvoiceViewModel folioConsolidateInvoiceViewModel = new FolioConsolidateInvoiceViewModel();
                                                                folioConsolidateInvoiceViewModel = spResult.Data;

                                                                StringBuilder template = new StringBuilder();
                                                                string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
                                                                string emailTemplatePath = string.Format("{0}/{1}", webRootPath, "EmailTemplate");
                                                                string templateFile = string.Empty;

                                                                templateFile = string.Format("{0}/{1}", emailTemplatePath, "Check_In_Invoice.html");

                                                                using (StreamReader reader = System.IO.File.OpenText(templateFile))
                                                                {
                                                                    template.Append(reader.ReadToEnd());
                                                                }

                                                                byte[] pdfArray = GeneratePdf(template, folioConsolidateInvoiceViewModel);

                                                                StringBuilder emailBody = new StringBuilder();
                                                                emailBody.Append("Dear Localites,<br>");
                                                                emailBody.Append("<br>");
                                                                emailBody.Append("Greetings !,<br>");
                                                                emailBody.Append("<br>");
                                                                emailBody.Append("Please find attached the check-in invoice for your stay in LOCL Colive & Work.<br>");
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

                                                                string subject = "Check In Invoice";
                                                                if (pdfArray != null)
                                                                {
                                                                    isEmailSend = await _emailService.SendEmailAsync(toEmail, subject, Convert.ToString(emailBody), null, null, null, null, null, pdfArray);
                                                                    if (isEmailSend)
                                                                    {
                                                                        SearchFolioInvoiceList updateEmail = new SearchFolioInvoiceList()
                                                                        {
                                                                            CompanyID = ReservationDetails.Reservation.CompanyID,
                                                                            PropertyID = ReservationDetails.Reservation.PropertyID,
                                                                            InvoiceID = generatedInvoice.Data
                                                                        };
                                                                        await FolioRepository.FolioInvoiceUpdateEmailField(updateEmail, isEmailSend);

                                                                        result.Success = true;
                                                                        result.Data = new { };
                                                                        result.Message = Constants.CommonErrorMessage.RecordSave;
                                                                    }
                                                                    else
                                                                    {
                                                                        result.Success = false;
                                                                        result.Message = "Check In Email not Send.";
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    result.Success = false;
                                                                    result.Message = "Check In Invoice PDF not Generated.";
                                                                }
                                                            }
                                                        }
                                                        #endregion
                                                    }
                                                    else
                                                    {
                                                        result.Success = false;
                                                        result.Message = generatedInvoice.Message;
                                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckInReservation", CheckInResponce.Message));
                                                    }
                                                }
                                                #endregion
                                            }
                                            else
                                            {
                                                result.Success = false;
                                                result.Message = CheckInResponce.Message;
                                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckInReservation", CheckInResponce.Message));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Message = "Verify all details are valid for checkin reservation ?";
                                    }
                                }
                            }
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckInReservation", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("ReservationMoveRoom")]
        [RoleCheck(MenuName = Constants.MenuName.MoveRoom, ModuleName_Term = Constants.ModuleName.UserAccessRight, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> ReservationMoveRoom(ReservationMoveRoomModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                string UserID = clsCommon.GetLogInUserId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InvalidRequest
                };

                if (
                    !string.IsNullOrEmpty(input.ReservationID) &&
                    !string.IsNullOrEmpty(input.CompanyID) &&
                    !string.IsNullOrEmpty(input.PropertyID) &&
                    !string.IsNullOrEmpty(input.NewRoomID) &&
                    !string.IsNullOrEmpty(input.OldRoomID)
                    )
                {
                    bool IsPaymentDetailsAreValid = true;
                    if (input.PaymentAmount != null && input.PaymentAmount > 0)
                    {
                        if (!string.IsNullOrEmpty(input.PaymentMOP) && !string.IsNullOrEmpty(input.PaymentAcct) && !string.IsNullOrEmpty(input.CounterID))
                        {

                        }
                        else
                        {
                            IsPaymentDetailsAreValid = false;
                            result.Success = false;
                            result.Message = "Payment details are required";
                        }
                    }

                    SearchReservationVM model = new SearchReservationVM();
                    model.CompanyID = input.CompanyID;
                    model.PropertyID = input.PropertyID;
                    model.ReservationID = input.ReservationID;
                    var ReservationCheckData = await ReservationRepository.GetReservationAllDetailsByID(model);

                    if (ReservationCheckData != null && IsPaymentDetailsAreValid)
                    {
                        if (ReservationCheckData.Success)
                        {
                            if (ReservationCheckData.Data != null)
                            {
                                ReservationViewModel ReservationDetails = ReservationCheckData.Data as ReservationViewModel;
                                if (ReservationDetails != null)
                                {
                                    if (ReservationDetails.Reservation.UpdateLog == input.UpdateLog)
                                    {
                                        if (ReservationDetails.Reservation.CheckOutDate > DateTime.Now)
                                        {
                                            var MoveRoomResponce = await ReservationRepository.ReservationMoveRoom(input);
                                            if (MoveRoomResponce != null)
                                            {
                                                if (MoveRoomResponce.Success)
                                                {
                                                    result.Success = true;
                                                    result.Message = Constants.CommonErrorMessage.RecordSave;

                                                    #region Post Accomodation
                                                    List<dynamic> accomodationList = new List<dynamic>();
                                                    SearchDayEndServiceListVM accomodationcharge = new SearchDayEndServiceListVM()
                                                    {
                                                        CompanyID = ReservationDetails.Reservation.CompanyID,
                                                        PropertyID = ReservationDetails.Reservation.PropertyID,
                                                        ReservationID = ReservationDetails.Reservation.ReservationID,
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
                                                                CompanyID = ReservationDetails.Reservation.CompanyID,
                                                                PropertyID = ReservationDetails.Reservation.PropertyID,
                                                                ReservationID = ReservationDetails.Reservation.ReservationID,
                                                                CounterID = input.CounterID,//counterList[0].CounterID,//"e7159825-c219-11eb-9273-1866da8a03e9",
                                                                ResBlockDateRateID = accomodationList[k].ResBlockDateRateID,
                                                                UserID = UserID
                                                            };
                                                            await ReservationTransactionRepository.PostAccommodationCharge(postAccomodation);
                                                        }
                                                    }
                                                    #endregion
                                                    #region Post Service
                                                    List<dynamic> serviceList = new List<dynamic>();
                                                    SearchDayEndServiceListVM servicecharge = new SearchDayEndServiceListVM()
                                                    {
                                                        CompanyID = ReservationDetails.Reservation.CompanyID,
                                                        PropertyID = ReservationDetails.Reservation.PropertyID,
                                                        ReservationID = ReservationDetails.Reservation.ReservationID,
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
                                                                CompanyID = ReservationDetails.Reservation.CompanyID,
                                                                PropertyID = ReservationDetails.Reservation.PropertyID,
                                                                ReservationID = ReservationDetails.Reservation.ReservationID,
                                                                CounterID = input.CounterID,//counterList[0].CounterID,//"e7159825-c219-11eb-9273-1866da8a03e9",
                                                                ResServiceID = serviceList[k].ResServiceID,
                                                                ServiceDate = serviceList[k].ServiceDate,
                                                                UserID = UserID
                                                            };
                                                            await ReservationTransactionRepository.PostServiceCharge(postservice);
                                                        }
                                                    }
                                                    #endregion

                                                    if (input.PaymentAmount != null && input.PaymentAmount > 0)
                                                    {
                                                        ReservationTransactionController obj = new ReservationTransactionController(_httpContextAccessor, _logger, _httpContextAccessor.HttpContext.User, _hostingEnvironment, _configuration, _emailService);

                                                        ReservationTransaction_PaymentReceived inputPR = new ReservationTransaction_PaymentReceived();
                                                        inputPR.Amt = input.PaymentAmount.Value;
                                                        inputPR.CompanyID = input.CompanyID;
                                                        inputPR.CounterID = input.CounterID;
                                                        inputPR.FolioID = ReservationDetails.Reservation.MemberFolioID;
                                                        inputPR.MemberID = ReservationDetails.Member.MemberID;
                                                        inputPR.MOP_Term = input.PaymentMOP;
                                                        inputPR.PaymentAcctID = input.PaymentAcct;
                                                        inputPR.Payment_Note = input.PaymentNotes;
                                                        inputPR.PropertyID = input.PropertyID;
                                                        inputPR.ReservationID = input.ReservationID;
                                                        inputPR.UserID = UserID;
                                                        obj.PaymentReceived(inputPR);
                                                    }
                                                }
                                                else
                                                {
                                                    result.Success = false;
                                                    result.Message = MoveRoomResponce.Message;
                                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReservationMoveRoom", MoveRoomResponce.Message));
                                                }
                                            }
                                        }
                                        else
                                        {
                                            result.Success = false;
                                            result.Message = "After departure date move room operation not possible";
                                        }
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Message = "This infromation was updated by another user";
                                    }
                                }
                            }
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReservationMoveRoom", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        [HttpPost]
        [Route("ExtendReservation")]
        [RoleCheck(MenuName = Constants.MenuName.ExtendReservation, ModuleName_Term = Constants.ModuleName.UserAccessRight, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> ExtendReservation(ExtendReservationRoomModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InvalidRequest
                };

                if (
                    !string.IsNullOrEmpty(input.ReservationID) &&
                    !string.IsNullOrEmpty(input.CompanyID) &&
                    !string.IsNullOrEmpty(input.PropertyID) &&
                    input.NewCheckOutDate != null
                    )
                {
                    SearchReservationVM model = new SearchReservationVM();
                    model.CompanyID = input.CompanyID;
                    model.PropertyID = input.PropertyID;
                    model.ReservationID = input.ReservationID;
                    var ReservationCheckData = await ReservationRepository.GetReservationAllDetailsByID(model);

                    if (ReservationCheckData != null)
                    {
                        if (ReservationCheckData.Success)
                        {
                            if (ReservationCheckData.Data != null)
                            {
                                ReservationViewModel ReservationDetails = ReservationCheckData.Data as ReservationViewModel;
                                if (ReservationDetails != null)
                                {
                                    if (ReservationDetails.Reservation.UpdateLog == input.UpdateLog)
                                    {
                                        if (ReservationDetails.Reservation.CheckOutDate.Value.Date >= DateTime.Now.Date)
                                        {
                                            if (input.NewCheckOutDate > ReservationDetails.Reservation.CheckOutDate)
                                            {
                                                var ExtendReservationResponce = await ReservationRepository.ExtendReservation(input);
                                                if (ExtendReservationResponce != null)
                                                {
                                                    if (ExtendReservationResponce.Success)
                                                    {
                                                        result.Success = true;
                                                        result.Message = Constants.CommonErrorMessage.RecordSave;
                                                    }
                                                    else
                                                    {
                                                        result.Success = false;
                                                        result.Message = ExtendReservationResponce.Message;
                                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ExtendReservationResponce", ExtendReservationResponce.Message));
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                result.Success = false;
                                                result.Message = "New departure date not be less then current departure date";
                                            }
                                        }
                                        else
                                        {
                                            result.Success = false;
                                            result.Message = "After departure date extend reservation operation not possible";
                                        }
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Message = "This infromation was updated by another user";
                                    }
                                }
                            }
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ExtendReservationResponce", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region
        [HttpPost]
        [Route("GetEnquiryList")]
        [RoleCheck(MenuName = Constants.MenuName.Enquiry, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetEnquiryList()
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            SearchReservationEnquiryVM input = new SearchReservationEnquiryVM();
            input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
            input.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            input.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            var draw = Request.Form["draw"].FirstOrDefault();

            if (Request.Form["CheckInDate"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["CheckInDate"].FirstOrDefault()))
                {
                    input.CheckInDate = Convert.ToDateTime(Request.Form["CheckInDate"].FirstOrDefault());
                }
            }
            if (Request.Form["CheckOutDate"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["CheckOutDate"].FirstOrDefault()))
                {
                    input.CheckOutDate = Convert.ToDateTime(Request.Form["CheckOutDate"].FirstOrDefault());
                }
            }
            input.MemberName = Request.Form["MemberName"].FirstOrDefault();
            input.InquiryNo = Request.Form["InquiryNo"].FirstOrDefault();
            input.RoomTypeID = Request.Form["RoomTypeID"].FirstOrDefault();

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await ReservationRepository.GetEnquiryListBySearch(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        RoleCheckModel roleCheck = RoleRightsRepository.GetRoleDataByMenuNameAndRoleID(Constants.ModuleName.Frontdesk, Constants.MenuName.Enquiry, clsCommon.GetRoleIds(userIdentity), clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));

                        result.Success = true;
                        result.Data = new { List = spResult.Data, ExportRole = roleCheck.IsExport };
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEnquiryList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEnquiryList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetReservationEnquiryAllDetailsByID")]
        public async Task<ActionResult<ApiResult>> GetReservationEnquiryAllDetailsByID(SearchReservationEnquiryVM input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ReservationRepository.GetReservationEnquiryAllDetailsByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationEnquiryAllDetailsByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationEnquiryAllDetailsByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [Authorize]
        [HttpPost]
        [Route("ReservationEnquiryAddEdit")]
        [RoleCheck(MenuName = Constants.MenuName.Enquiry, ModuleName_Term = Constants.ModuleName.Frontdesk, ActionType = Constants.ActionType.CreateUpdate)]
        public async Task<ActionResult<ApiResult>> ReservationEnquiryAddEdit([FromForm] ReservationEnquiryViewModel input)
        {
            var result = new ApiResult { };

            if (!string.IsNullOrEmpty(input.ReservationEnquiry.EnquiryID))
            {
                result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };
            }
            else
            {
                result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };
            }


            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.ReservationEnquiry.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.ReservationEnquiry.PropertyID = clsCommon.GetPropertyId(userIdentity);
                var spResult = new ApiResult { };

                if (!string.IsNullOrEmpty(input.ReservationEnquiry.EnquiryID))
                {
                    var spReservation = await ReservationRepository.GetEnquiryByID(input.ReservationEnquiry.EnquiryID);

                    if (spReservation != null)
                    {
                        if (spReservation.Success)
                        {

                            if (spReservation.Data != null)
                            {
                                ReservationEnquiryModel reservationEnquiry = spReservation.Data as ReservationEnquiryModel;
                                if (reservationEnquiry != null && !string.IsNullOrEmpty(reservationEnquiry.EnquiryID))
                                {
                                    reservationEnquiry.CheckInDate = input.ReservationEnquiry.CheckInDate;
                                    reservationEnquiry.RateID = input.ReservationEnquiry.RateID;
                                    reservationEnquiry.StayType_Term = input.ReservationEnquiry.StayType_Term;
                                    reservationEnquiry.NoOfStay = input.ReservationEnquiry.NoOfStay;
                                    reservationEnquiry.CheckOutDate = input.ReservationEnquiry.CheckOutDate;
                                    reservationEnquiry.RoomTypeID = input.ReservationEnquiry.RoomTypeID;
                                    reservationEnquiry.SalesType_Term = input.ReservationEnquiry.SalesType_Term;
                                    reservationEnquiry.SourceOfBusinesss_Term = input.ReservationEnquiry.SourceOfBusinesss_Term;
                                    reservationEnquiry.Title = input.ReservationEnquiry.Title;
                                    reservationEnquiry.FirstName = input.ReservationEnquiry.FirstName;
                                    reservationEnquiry.LastName = input.ReservationEnquiry.LastName;
                                    reservationEnquiry.MobileNo = input.ReservationEnquiry.MobileNo;
                                    reservationEnquiry.Add1 = input.ReservationEnquiry.Add1;
                                    reservationEnquiry.EMail = input.ReservationEnquiry.EMail;
                                    reservationEnquiry.City = input.ReservationEnquiry.City;
                                    reservationEnquiry.State = input.ReservationEnquiry.State;
                                    reservationEnquiry.Country = input.ReservationEnquiry.Country;
                                    reservationEnquiry.TotalAccommodation = input.ReservationEnquiry.TotalAccommodation;
                                    reservationEnquiry.TotalFood = input.ReservationEnquiry.TotalFood;
                                    reservationEnquiry.TotalMaintenace = input.ReservationEnquiry.TotalMaintenace;
                                    reservationEnquiry.TotalCharge = input.ReservationEnquiry.TotalCharge;
                                    input.ReservationEnquiry = reservationEnquiry;
                                }
                            }

                            spResult = await ReservationRepository.EnquiryUpdate(input, clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));
                        }
                    }
                }
                else
                {
                    spResult = await ReservationRepository.EnquiryInsert(input, clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));
                }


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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEnquiry", result.Message));

                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEnquiry", result.Message));
                return Ok(result);
            }
        }

        [Authorize]
        [HttpPost]
        [Route("EnquiryUpdateReservationID")]
        public async Task<ActionResult<ApiResult>> EnquiryUpdateReservationID(string eid, string rid)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (!string.IsNullOrEmpty(eid) && !string.IsNullOrEmpty(rid))
                {
                    var spReservation = await ReservationRepository.GetEnquiryByID(eid);

                    if (spReservation != null)
                    {
                        if (spReservation.Success)
                        {

                            if (spReservation.Data != null)
                            {
                                ReservationEnquiryModel reservationEnquiry = spReservation.Data as ReservationEnquiryModel;
                                if (reservationEnquiry != null && !string.IsNullOrEmpty(reservationEnquiry.EnquiryID))
                                {
                                    ReservationEnquiryViewModel input = new ReservationEnquiryViewModel();
                                    reservationEnquiry.ReservationID = rid;
                                    input.ReservationEnquiry = reservationEnquiry;
                                    var spResult = await ReservationRepository.EnquiryUpdate(input, clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), clsCommon.GetLogInUserId(userIdentity));
                                }
                            }
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "EnquiryUpdateReservationID", result.Message));
                return Ok(result);
            }
        }

        [HttpPost]
        [Route("GetCheckOutReservationData")]
        public async Task<ActionResult<ApiResult>> GetCheckOutReservationData(GetCheckOutReservationDataModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ReservationRepository.GetCheckOutReservationData(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCheckOutReservationData", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCheckOutReservationData", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("ReservationPostAllAccommodation")]
        public async Task<ActionResult<ApiResult>> ReservationPostAllAccommodation(List<ReservationTransaction_PostAccommodationCharge> input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InvalidRequest
                };
                if (input != null && input.Count != 0)
                {
                    List<string> output = new List<string>();
                    for (int i = 0; i < input.Count; i++)
                    {
                        input[i].CompanyID = clsCommon.GetCompanyId(userIdentity);
                        input[i].PropertyID = clsCommon.GetPropertyId(userIdentity);
                        input[i].UserID = clsCommon.GetLogInUserId(userIdentity);

                        if (!string.IsNullOrEmpty(input[i].ReservationID) && !string.IsNullOrEmpty(input[i].CounterID) && !string.IsNullOrEmpty(input[i].ResBlockDateRateID))
                        {
                            var spResult = await ReservationTransactionRepository.PostAccommodationCharge(input[i]);

                            if (spResult != null)
                            {
                                if (spResult.Success)
                                {
                                    result.Success = true;
                                    output.Add(input[i].ResBlockDateRateID);
                                }
                            }
                        }
                    }
                    result.Success = true;
                    result.Data = output;
                    result.Message = Constants.CommonErrorMessage.RecordSave;
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReservationPostAllAccommodation", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        [HttpPost]
        [Route("ReservationPostAllService")]
        public async Task<ActionResult<ApiResult>> ReservationPostAllService(List<ReservationTransaction_PostServiceCharge> input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InvalidRequest
                };
                if (input != null && input.Count != 0)
                {
                    List<string> output = new List<string>();
                    for (int i = 0; i < input.Count; i++)
                    {
                        input[i].CompanyID = clsCommon.GetCompanyId(userIdentity);
                        input[i].PropertyID = clsCommon.GetPropertyId(userIdentity);
                        input[i].UserID = clsCommon.GetLogInUserId(userIdentity);

                        if (!string.IsNullOrEmpty(input[i].CounterID) && !string.IsNullOrEmpty(input[i].ReservationID) && !string.IsNullOrEmpty(input[i].ResServiceID))
                        {
                            var spResult = await ReservationTransactionRepository.PostServiceCharge(input[i]);
                            if (spResult != null)
                            {
                                if (spResult.Success)
                                {
                                    result.Success = true;
                                    output.Add(input[i].ResServiceID);
                                }
                            }
                        }
                    }
                    result.Success = true;
                    result.Data = output;
                    result.Message = Constants.CommonErrorMessage.RecordSave;
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ReservationPostAllService", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("CheckOutReservation")]
        [RoleCheck(MenuName = Constants.MenuName.CheckOut, ModuleName_Term = "Frontdesk", ActionType = "CREATE")]
        public async Task<ActionResult<ApiResult>> CheckOutReservation(ReservationCheckOutReservationModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                input.UserID = clsCommon.GetLogInUserId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InvalidRequest
                };

                if (
                    !string.IsNullOrEmpty(input.ReservationID) &&
                    !string.IsNullOrEmpty(input.CompanyID) &&
                    !string.IsNullOrEmpty(input.PropertyID) &&
                    !string.IsNullOrEmpty(input.UserID) &&
                    !string.IsNullOrEmpty(input.CounterID) &&
                    input.UpdateLog != null
                    )
                {
                    GetCheckOutReservationDataModel model = new GetCheckOutReservationDataModel();
                    model.CompanyID = input.CompanyID;
                    model.PropertyID = input.PropertyID;
                    model.ReservationID = input.ReservationID;
                    model.FolioID = input.FolioID;
                    model.MemberID = input.MemberID;

                    var ReservationCheckData = await ReservationRepository.GetCheckOutReservationData(model);

                    if (ReservationCheckData != null)
                    {
                        if (ReservationCheckData.Success)
                        {
                            if (ReservationCheckData.Data != null)
                            {
                                CheckOutReservationViewModel ReservationDetails = ReservationCheckData.Data as CheckOutReservationViewModel;
                                if (ReservationDetails != null)
                                {
                                    bool IsAccommodationChargesPosted = true;
                                    bool IsServiceChargesPosted = true;
                                    bool IsDepositRefunded = true;
                                    bool IsPaymentDone = true;

                                    if (ReservationDetails.UnPostedAccommodationCharges != null)
                                    {
                                        if (ReservationDetails.UnPostedAccommodationCharges.Count != 0)
                                        {
                                            IsAccommodationChargesPosted = false;
                                        }
                                    }

                                    if (ReservationDetails.UnPostedServiceCharges != null)
                                    {
                                        if (ReservationDetails.UnPostedServiceCharges.Count != 0)
                                        {
                                            IsServiceChargesPosted = false;
                                        }
                                    }

                                    if (ReservationDetails.DepositList != null)
                                    {
                                        if (ReservationDetails.DepositList.Count != 0)
                                        {
                                            decimal TotalAMT = ReservationDetails.DepositList.Sum(item => (decimal)item.Amt);
                                            decimal TotalTransferred = ReservationDetails.DepositList.Sum(item => (decimal)item.Transferred);
                                            decimal TotalRefund = ReservationDetails.DepositList.Sum(item => (decimal)item.Refund);

                                            if (TotalAMT - (TotalTransferred + TotalRefund) > 0)
                                            {
                                                IsDepositRefunded = false;
                                            }
                                        }
                                    }

                                    if (ReservationDetails.Reservation != null)
                                    {
                                        if (ReservationDetails.Reservation.FolioBalance != null && ReservationDetails.Reservation.FolioBalance != 0)
                                        {
                                            IsPaymentDone = false;
                                        }
                                    }

                                    if (IsAccommodationChargesPosted && IsServiceChargesPosted && IsDepositRefunded && IsPaymentDone && ReservationDetails.Reservation.ReservationStatus_Term.ToUpper() == "CHECKIN")
                                    {
                                        var CheckInResponce = await ReservationRepository.CheckOutReservation(input);
                                        if (CheckInResponce != null)
                                        {
                                            if (CheckInResponce.Success)
                                            {
                                                #region Generate Invoice

                                                List<dynamic> folioDetail = new List<dynamic>();
                                                SearchFolioAllTransactioVM folioModal = new SearchFolioAllTransactioVM()
                                                {
                                                    CompanyID = input.CompanyID,
                                                    PropertyID = input.PropertyID,
                                                    ReservationID = input.ReservationID,
                                                    FolioID = input.FolioID,
                                                };
                                                var folioResult = await FolioRepository.GetFolioDetail(folioModal);
                                                folioDetail = folioResult.Data as List<dynamic>;

                                                List<ViewFolioViewModel> transactionList = new List<ViewFolioViewModel>();
                                                List<dynamic> invoiceDetail = new List<dynamic>();
                                                SearchFolioAllTransactioVM transactionModal = new SearchFolioAllTransactioVM()
                                                {
                                                    CompanyID = input.CompanyID,
                                                    PropertyID = input.PropertyID,
                                                    ReservationID = input.ReservationID,
                                                    FolioID = input.FolioID,
                                                };
                                                var transactionResult = await FolioRepository.GetUnbilledTransactionListForFolio(transactionModal);
                                                var generatedInvoice = new ApiResult();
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
                                                        CompanyID = input.CompanyID,
                                                        PropertyID = input.PropertyID,
                                                        MemberID = input.MemberID,
                                                        BillTo_Term = "Member",
                                                        BillAmt = transactionList.Sum(x => Convert.ToInt32(x.Charge)),
                                                        ReceivedAmt = transactionList.Sum(x => Convert.ToInt32(x.Payment)),
                                                        DueAmt = dueAmt,
                                                        TAX = transactionList.Sum(x => Convert.ToInt32(x.TAX)),
                                                        BillingLocation_Term = "frontdesk",
                                                        ReservationID = input.ReservationID,
                                                        AssociationID = input.FolioID,
                                                        FolioID = input.FolioID,
                                                        PeriodStartDate = DateTime.Now,
                                                        PeriodEndDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, 1).AddDays(-1),
                                                        TotalNights = folioDetail[0].NoOfStay,
                                                        InvoiceDetail = JsonConvert.SerializeObject(invoiceDetail),
                                                        IsEmail = true,
                                                        UserID = input.UserID,
                                                        BalanceAmt = folioDetail[0].Balance
                                                    };

                                                    generatedInvoice = await FolioRepository.InsertFolioInvoice(invoiceData);
                                                }
                                                #endregion

                                                #region Invoice Payment Insert
                                                List<dynamic> invoicePayment = invoiceDetail.Where(c => c.Status_Term == "Amount Received").ToList();
                                                if (invoicePayment.Count > 0)
                                                {
                                                    for (var j = 0; j < invoicePayment.Count; j++)
                                                    {
                                                        FolioInvoicePayment invoicePaymentInput = new FolioInvoicePayment()
                                                        {
                                                            CompanyID = input.CompanyID,
                                                            PropertyID = input.PropertyID,
                                                            InvoiceID = generatedInvoice.Data,
                                                            ReservationID = input.ReservationID,
                                                            FolioID = ReservationDetails.Reservation.MemberFolioID,
                                                            PaymentBookID = invoicePayment[j].BookID,
                                                            EntryDate = invoicePayment[j].EntryDate,
                                                            SettleAmt = invoicePayment[j].Rate,
                                                            NoOfDays = folioDetail[0].NoOfStay
                                                        };

                                                        await FolioRepository.FolioInvoicePaymentReceived(invoicePaymentInput);
                                                    }
                                                }
                                                #endregion


                                                #region Generate PDF
                                                SearchFolioInvoiceList invoice = new SearchFolioInvoiceList()
                                                {
                                                    CompanyID = input.CompanyID,
                                                    PropertyID = input.PropertyID,
                                                    ReservationID = input.ReservationID,
                                                    FolioID = input.FolioID,
                                                    InvoiceID = null,
                                                };
                                                var spResult = await FolioRepository.FolioCheckOutInvoice(invoice);
                                                if (spResult != null)
                                                {
                                                    bool isEmailSend = false;
                                                    if (spResult.Success)
                                                    {
                                                        FolioConsolidateInvoiceViewModel folioConsolidateInvoiceViewModel = new FolioConsolidateInvoiceViewModel();
                                                        folioConsolidateInvoiceViewModel = spResult.Data;

                                                        StringBuilder template = new StringBuilder();
                                                        string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
                                                        string emailTemplatePath = string.Format("{0}/{1}", webRootPath, "EmailTemplate");
                                                        string templateFile = string.Empty;

                                                        templateFile = string.Format("{0}/{1}", emailTemplatePath, "Check_Out_Invoice.html");

                                                        using (StreamReader reader = System.IO.File.OpenText(templateFile))
                                                        {
                                                            template.Append(reader.ReadToEnd());
                                                        }

                                                        byte[] pdfArray = GeneratePdf(template, folioConsolidateInvoiceViewModel);

                                                        StringBuilder emailBody = new StringBuilder();
                                                        emailBody.Append("Dear Localites,<br>");
                                                        emailBody.Append("<br>");
                                                        emailBody.Append("Greetings !,<br>");
                                                        emailBody.Append("<br>");
                                                        emailBody.Append("Please find attached the check out invoice for your stay in LOCL Colive & Work.<br>");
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


                                                        string subject = "Check Out Invoice";
                                                        if (pdfArray != null)
                                                        {
                                                            isEmailSend = await _emailService.SendEmailAsync(toEmail, subject, Convert.ToString(emailBody), null, null, null, null, null, pdfArray);
                                                            if (isEmailSend)
                                                            {
                                                                SearchFolioInvoiceList updateEmail = new SearchFolioInvoiceList()
                                                                {
                                                                    CompanyID = input.CompanyID,
                                                                    PropertyID = input.PropertyID,
                                                                    InvoiceID = generatedInvoice.Data
                                                                };
                                                                await FolioRepository.FolioInvoiceUpdateEmailField(updateEmail, isEmailSend);

                                                                result.Success = true;
                                                                result.Data = pdfArray;
                                                                result.Message = Constants.CommonErrorMessage.RecordSave;
                                                            }
                                                            else
                                                            {
                                                                result.Success = false;
                                                                result.Message = "Check Out Email not Send.";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            result.Success = false;
                                                            result.Message = "Check Out Invoice PDF not Generated.";
                                                        }
                                                    }
                                                }
                                                #endregion
                                            }
                                            else
                                            {
                                                result.Success = false;
                                                result.Message = CheckInResponce.Message;
                                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckOutReservation", CheckInResponce.Message));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Message = "Verify all details are valid for checkout reservation ?";
                                    }
                                }
                            }
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CheckOutReservation", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("CancelReservationDepositChargeAndDepositTransfer")]
        public async Task<ActionResult<ApiResult>> CancelReservationDepositChargeAndDepositTransfer(CancelReservationDepositChargeAndDepositTransferModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                string CompanyID = clsCommon.GetCompanyId(userIdentity);
                string PropertyID = clsCommon.GetPropertyId(userIdentity);
                string UserID = clsCommon.GetLogInUserId(userIdentity);

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InvalidRequest
                };

                if (input.QuickPostInAccount != null && input.DepositTransferred != null)
                {
                    if (input.QuickPostInAccount.Count != 0 && input.DepositTransferred.Count != 0)
                    {
                        if (!string.IsNullOrEmpty(input.QuickPostInAccount[0].CounterID) && !string.IsNullOrEmpty(input.QuickPostInAccount[0].PostingAcctID))
                        {
                            int TotalDoneCount = 0;
                            foreach (var item in input.QuickPostInAccount)
                            {
                                item.CompanyID = CompanyID;
                                item.PropertyID = PropertyID;
                                item.UserID = UserID;
                                var spResult = await ReservationTransactionRepository.QuickPostInAccount(item);

                                if (spResult != null)
                                {
                                    if (spResult.Success)
                                    {
                                        TotalDoneCount++;
                                    }
                                }
                            }
                            foreach (var item in input.DepositTransferred)
                            {
                                item.CompanyID = CompanyID;
                                item.PropertyID = PropertyID;
                                item.UserID = UserID;
                                var spResult = await ReservationTransactionRepository.DepositTransferred(item);
                                if (spResult != null)
                                {
                                    if (spResult.Success)
                                    {
                                        TotalDoneCount++;
                                    }
                                }
                            }
                            result.Success = true;
                            result.Data = new
                            {
                                TotalCount = input.QuickPostInAccount.Count + input.DepositTransferred.Count,
                                TotalDoneCount = TotalDoneCount
                            };
                            result.Message = Constants.CommonErrorMessage.RecordSave;
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CancelReservationDepositChargeAndDepositTransfer", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }


        [HttpPost]
        [Route("CancelReservation")]
        [RoleCheck(MenuName = Constants.MenuName.CaneclReservation, ModuleName_Term = Constants.ModuleName.UserAccessRight, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> CancelReservation(ReservationCancelReservationModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                input.UserID = clsCommon.GetLogInUserId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.InvalidRequest
                };

                if (
                    !string.IsNullOrEmpty(input.ReservationID) &&
                    !string.IsNullOrEmpty(input.CompanyID) &&
                    !string.IsNullOrEmpty(input.PropertyID) &&
                    !string.IsNullOrEmpty(input.UserID) &&
                    !string.IsNullOrEmpty(input.CounterID) &&
                    input.UpdateLog != null
                    )
                {
                    ReservationTransaction_GetCancelReservationCharges CRCinput = new ReservationTransaction_GetCancelReservationCharges();
                    CRCinput.ReservationID = input.ReservationID;
                    CRCinput.CompanyID = input.CompanyID;
                    CRCinput.PropertyID = input.PropertyID;

                    var ReservationCheckData = await ReservationTransactionRepository.GetCancelReservationCharges(CRCinput);

                    if (ReservationCheckData != null)
                    {
                        if (ReservationCheckData.Success)
                        {
                            if (ReservationCheckData.Data != null)
                            {
                                CancelReservationChargesAndDepositListModel ReservationDetails = ReservationCheckData.Data as CancelReservationChargesAndDepositListModel;
                                if (ReservationDetails != null)
                                {
                                    bool IsDepositCharge = true;
                                    bool IsDepositRefund = true;

                                    if (ReservationDetails.DepositCharge != 0)
                                    {
                                        IsDepositCharge = false;
                                    }

                                    if (ReservationDetails.DepositList != null)
                                    {
                                        if (ReservationDetails.DepositList.Count != 0)
                                        {
                                            decimal TotalAMT = ReservationDetails.DepositList.Sum(item => (decimal)item.Amt);
                                            decimal TotalTransferred = ReservationDetails.DepositList.Sum(item => (decimal)item.Transferred);
                                            decimal TotalRefund = ReservationDetails.DepositList.Sum(item => (decimal)item.Refund);

                                            if (TotalAMT - (TotalTransferred + TotalRefund) > 0)
                                            {
                                                IsDepositRefund = false;
                                            }
                                        }
                                    }

                                    if (IsDepositCharge && IsDepositRefund)
                                    {
                                        var CheckInResponce = await ReservationRepository.CancelReservation(input);
                                        if (CheckInResponce != null)
                                        {
                                            if (CheckInResponce.Success)
                                            {
                                                result.Success = true;
                                                result.Data = CheckInResponce.Data;
                                                result.Message = Constants.CommonErrorMessage.RecordSave;
                                            }
                                            else
                                            {
                                                result.Success = false;
                                                result.Message = CheckInResponce.Message;
                                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CancelReservation", CheckInResponce.Message));
                                            }
                                        }
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Message = "Verify all details are valid for cancel reservation ?";
                                    }
                                }
                            }
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "CancelReservation", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region No-Show Reservation
        [HttpPost]
        [Route("NoShowReservation")]
        public async Task<ActionResult<ApiResult>> NoShowReservation(NoShowReservation input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoShowMessage
                };

                if (!string.IsNullOrEmpty(input.ReservationID) && !string.IsNullOrEmpty(input.CompanyID) && !string.IsNullOrEmpty(input.PropertyID))
                {
                    var spResult = await ReservationRepository.NoShowReservation(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Message = Constants.CommonErrorMessage.NoShowMessage;
                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "NoShowReservation", Constants.CommonErrorMessage.NoShowMessage));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "NoShowReservation", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Non-Arrival Reservation
        [HttpPost]
        [Route("NonArrivalReservation")]
        public async Task<ActionResult<ApiResult>> NonArrivalReservation(NonArrivalReservation input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NonArrivalMessage
                };

                if (!string.IsNullOrEmpty(input.ReservationID) && !string.IsNullOrEmpty(input.CompanyID) && !string.IsNullOrEmpty(input.PropertyID))
                {
                    var spResult = await ReservationRepository.NonArrivalReservation(input);

                    if (spResult != null)
                    {
                        if (spResult.Success)
                        {
                            result.Success = true;
                            result.Message = Constants.CommonErrorMessage.NonArrivalMessage;
                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult.Message;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "NonArrivalReservation", Constants.CommonErrorMessage.NonArrivalMessage));
                        }
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "NonArrivalReservation", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Send Conformation Letter
        [HttpGet]
        [Route("SendConformationLetter")]
        public async Task<ActionResult<ApiResult>> SendConformationLetter(string reservationId)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                var CompanyID = clsCommon.GetCompanyId(userIdentity);
                var PropertyID = clsCommon.GetPropertyId(userIdentity);

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NonArrivalMessage
                };
                SearchReservationVM searchReservation = new SearchReservationVM()
                {
                    ReservationID = reservationId,
                    CompanyID = CompanyID,
                    PropertyID = PropertyID
                };
                var spResult = await ReservationRepository.ReservationConformationMail(searchReservation);
                var reservationDetail = spResult.Data as ReservationConformationMailViewModel;

                SearchEmailTempleteVM searchEmailTemplate = new SearchEmailTempleteVM()
                {
                    OperationType_Term = "Confirmation Email",
                    CompanyID = CompanyID,
                    PageNum = 1,
                    PageSize = 100
                };
                var templateResult = await EmailTemplateRepository.GetEmailTemplateByID(searchEmailTemplate);
                var emailTemplate = templateResult.Data as EmailTemplateResultVM;

                SearchEmailConfigVM searchConfig = new SearchEmailConfigVM()
                {
                    EMailAccountID = emailTemplate.EMailAccountID,
                    CompanyID = CompanyID,
                    PageNum = 1,
                    PageSize = 100
                };
                var emailConfigResult = await EmailConfigRepository.GetEmailConfigByID(searchConfig);
                var emailConfig = emailConfigResult.Data as EmailConfigResultVm;

                if (!String.IsNullOrEmpty(reservationDetail.memberDetail[0].EMail))
                {
                    var toEmail = reservationDetail.memberDetail[0].EMail;


                    string Tempalete = emailTemplate.EMailBody;
                    Tempalete = Tempalete.Replace("$DisplayName$", reservationDetail.reservationDetail[0].MemberName);
                    Tempalete = Tempalete.Replace("$CompanyName$", reservationDetail.roomTypeRate[0].CompanyName);
                    Tempalete = Tempalete.Replace("$CheckInDate$", reservationDetail.reservationDetail[0].CheckInDate.ToString());
                    Tempalete = Tempalete.Replace("$CheckOutDate$", reservationDetail.reservationDetail[0].CheckOutDate.ToString());
                    Tempalete = Tempalete.Replace("$RoomTypeName$", reservationDetail.reservationDetail[0].RoomTypeName);
                    Tempalete = Tempalete.Replace("$RoomRate$", reservationDetail.roomTypeRate[0].TotalAmt.ToString());
                    Tempalete = Tempalete = Tempalete.Replace("$DepositAmt$", reservationDetail.reservationDetail[0].TotalDeposit.ToString());
                    Tempalete = Tempalete.Replace("$ServicesName$", reservationDetail.serviceDeatail[0].ItemName);
                    string subject = "Reservation Conformation Email";

                    bool isEmailSend = await _emailService.SendEmailAsync(toEmail, subject, Tempalete, null, emailConfig.EMail, emailConfig.Password, emailConfig.OutgoingMailServer, emailConfig.PortNo);
                    if (isEmailSend)
                    {
                        result.Success = true;
                        result.Message = "Conformation Mail Send Successfully";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = "Conformation Mail Send Fail Please Try Again";
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendConformationLetter", Constants.CommonErrorMessage.NonArrivalMessage));
                    }

                }
                else
                {
                    result.Success = false;
                    result.Message = "Guest has no Email Address for Send Email";
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendConformationLetter", Constants.CommonErrorMessage.NonArrivalMessage));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendConformationLetter", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Send Cancelaltion Email
        [HttpGet]
        [Route("SendCancelaltionEmail")]
        public async Task<ActionResult<ApiResult>> SendCancelaltionEmail(string reservationId)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                var CompanyID = clsCommon.GetCompanyId(userIdentity);
                var PropertyID = clsCommon.GetPropertyId(userIdentity);
                //var CompanyID = "c64492ec-b9ff-11eb-9273-1866da8a03e9";
                //var PropertyID = "e7159825-c219-11eb-9273-1866da8a03e9";

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NonArrivalMessage
                };
                SearchReservationVM searchReservation = new SearchReservationVM()
                {
                    ReservationID = reservationId,
                    CompanyID = CompanyID,
                    PropertyID = PropertyID
                };
                var spResult = await ReservationRepository.ReservationConformationMail(searchReservation);
                var reservationDetail = spResult.Data as ReservationConformationMailViewModel;

                SearchEmailTempleteVM searchEmailTemplate = new SearchEmailTempleteVM()
                {
                    OperationType_Term = "Cancel Reservation Email",
                    CompanyID = CompanyID,
                    PageNum = 1,
                    PageSize = 100
                };
                var templateResult = await EmailTemplateRepository.GetEmailTemplateByID(searchEmailTemplate);
                var emailTemplate = templateResult.Data as EmailTemplateResultVM;

                SearchEmailConfigVM searchConfig = new SearchEmailConfigVM()
                {
                    EMailAccountID = emailTemplate.EMailAccountID,
                    CompanyID = CompanyID,
                    PageNum = 1,
                    PageSize = 100
                };
                var emailConfigResult = await EmailConfigRepository.GetEmailConfigByID(searchConfig);
                var emailConfig = emailConfigResult.Data as EmailConfigResultVm;

                if (!String.IsNullOrEmpty(reservationDetail.memberDetail[0].EMail))
                {
                    var toEmail = reservationDetail.memberDetail[0].EMail;

                    string Tempalete = emailTemplate.EMailBody;
                    Tempalete = Tempalete.Replace("$Line$", "<hr size='8' width='100%' color='#01136e'>");
                    Tempalete = Tempalete.Replace("$Date$", "<p align='right'><b>" + DateTime.Now.ToString("dd MMM yyy") + "</b></p>");
                    string subject = "Reservation Cancel Email";

                    bool isEmailSend = await _emailService.SendEmailAsync(toEmail, subject, Tempalete, null, emailConfig.EMail, emailConfig.Password, emailConfig.OutgoingMailServer, emailConfig.PortNo);
                    if (isEmailSend)
                    {
                        result.Success = true;
                        result.Message = "Cancelation Mail Send Successfully";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = "Cancelation Mail Send Fail Please Try Again";
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendCancelaltionEmail", Constants.CommonErrorMessage.NonArrivalMessage));
                    }

                }
                else
                {
                    result.Success = false;
                    result.Message = "Guest has no Email Address for Send Email";
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendCancelaltionEmail", Constants.CommonErrorMessage.NonArrivalMessage));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendCancelaltionEmail", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Send Welcome Email
        [HttpGet]
        [Route("SendWelcomeEmail")]
        public async Task<ActionResult<ApiResult>> SendWelcomeEmail(string reservationId)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                var CompanyID = clsCommon.GetCompanyId(userIdentity);
                var PropertyID = clsCommon.GetPropertyId(userIdentity);
                //var CompanyID = "c64492ec-b9ff-11eb-9273-1866da8a03e9";
                //var PropertyID = "e7159825-c219-11eb-9273-1866da8a03e9";

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NonArrivalMessage
                };
                SearchReservationVM searchReservation = new SearchReservationVM()
                {
                    ReservationID = reservationId,
                    CompanyID = CompanyID,
                    PropertyID = PropertyID
                };
                var spResult = await ReservationRepository.ReservationConformationMail(searchReservation);
                var reservationDetail = spResult.Data as ReservationConformationMailViewModel;

                SearchEmailTempleteVM searchEmailTemplate = new SearchEmailTempleteVM()
                {
                    OperationType_Term = "Welcome Letter",
                    CompanyID = CompanyID,
                    PageNum = 1,
                    PageSize = 100
                };
                var templateResult = await EmailTemplateRepository.GetEmailTemplateByID(searchEmailTemplate);
                var emailTemplate = templateResult.Data as EmailTemplateResultVM;

                SearchEmailConfigVM searchConfig = new SearchEmailConfigVM()
                {
                    EMailAccountID = emailTemplate.EMailAccountID,
                    CompanyID = CompanyID,
                    PageNum = 1,
                    PageSize = 100
                };
                var emailConfigResult = await EmailConfigRepository.GetEmailConfigByID(searchConfig);
                var emailConfig = emailConfigResult.Data as EmailConfigResultVm;

                if (!String.IsNullOrEmpty(reservationDetail.memberDetail[0].EMail))
                {
                    var toEmail = reservationDetail.memberDetail[0].EMail;

                    string Tempalete = emailTemplate.EMailBody;
                    Tempalete = Tempalete.Replace("$Line$", "<hr size='8' width='100%' color='#01136e'>");
                    Tempalete = Tempalete.Replace("$Date$", "<p align='right'><b>" + DateTime.Now.ToString("dd MMM yyy") + "</b></p>");
                    string subject = "Reservation Welcome Email";

                    bool isEmailSend = await _emailService.SendEmailAsync(toEmail, subject, Tempalete, null, emailConfig.EMail, emailConfig.Password, emailConfig.OutgoingMailServer, emailConfig.PortNo);
                    if (isEmailSend)
                    {
                        result.Success = true;
                        result.Message = "Welcome Mail Send Successfully";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = "Welcome Mail Send Fail Please Try Again";
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendWelcomeEmail", Constants.CommonErrorMessage.NonArrivalMessage));
                    }

                }
                else
                {
                    result.Success = false;
                    result.Message = "Guest has no Email Address for Send Email";
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendWelcomeEmail", Constants.CommonErrorMessage.NonArrivalMessage));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SendWelcomeEmail", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Private Function
        private byte[] GeneratePdf(StringBuilder template, FolioConsolidateInvoiceViewModel folioConsolidateInvoiceViewModel)
        {

            //template.Replace("$INVOICENO$", folioConsolidateInvoiceViewModel.InvoiceDetail.InvoiceNo);
            template.Replace("$INVOICEDATE$", Convert.ToString(DateTime.Now));
            template.Replace("$ROOMNO$", folioConsolidateInvoiceViewModel.InvoiceDetail.RoomNo);
            template.Replace("$ROOMTYPE$", folioConsolidateInvoiceViewModel.InvoiceDetail.RoomTypeName);
            template.Replace("$ARRIVALDATE$", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.ActualCheckInDate));
            template.Replace("$DEPATUREDATE$", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.ActualCheckOutDate));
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
            var chargeTotal = 0.00m;
            var creditTotal = 0.00m;
            decimal balance = 0.00m;

            for (var j = 0; j < folioConsolidateInvoiceViewModel.AmtDetail.Count; j++)
            {
                invoiceData.Append("<tr>");
                invoiceData.Append("<td width='60%' class='left-margin'>" + folioConsolidateInvoiceViewModel.AmtDetail[j].Status_Term + "</td>");
                invoiceData.Append("<td width='20%' class='text-right'>" + (folioConsolidateInvoiceViewModel.AmtDetail[j].Charge != null ? folioConsolidateInvoiceViewModel.AmtDetail[j].Charge : "") + "</td>");
                invoiceData.Append("<td width='20%' class='text-right'>" + (folioConsolidateInvoiceViewModel.AmtDetail[j].Credit != null ? folioConsolidateInvoiceViewModel.AmtDetail[j].Credit : "") + "</td>");
                invoiceData.Append("</tr>");
                chargeTotal = Convert.ToDecimal(chargeTotal) + Convert.ToDecimal(folioConsolidateInvoiceViewModel.AmtDetail[j].Charge != null ? folioConsolidateInvoiceViewModel.AmtDetail[j].Charge : 0.00);
                creditTotal = Convert.ToDecimal(creditTotal) + Convert.ToDecimal(folioConsolidateInvoiceViewModel.AmtDetail[j].Credit != null ? folioConsolidateInvoiceViewModel.AmtDetail[j].Credit : 0.00);
            }
            balance = chargeTotal - creditTotal;
            template.Replace("$INVOICEDATA$", Convert.ToString(invoiceData));
            template.Replace("$CHARGETOTAL$", Convert.ToString(chargeTotal));
            template.Replace("$CREDITTOTAL$", Convert.ToString(creditTotal));
            template.Replace("$BALANCE$", Convert.ToString(balance.ToString("0.00")));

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

            template.Replace("$BANKNAME$", folioConsolidateInvoiceViewModel.InvoiceDetail.ACHolderName);
            template.Replace("$ACCOUNTNO$", folioConsolidateInvoiceViewModel.InvoiceDetail.ACNo);
            template.Replace("$IFSC$", folioConsolidateInvoiceViewModel.InvoiceDetail.ACIFSCCode);
            template.Replace("$BRANCH$", folioConsolidateInvoiceViewModel.InvoiceDetail.ACBranchName);
            template.Replace("$BANK$", folioConsolidateInvoiceViewModel.InvoiceDetail.ACBankName);
            template.Replace("$REFUND$", Convert.ToString(folioConsolidateInvoiceViewModel.InvoiceDetail.RefundAmount));

            var GrandTotal = 0.00;
            GrandTotal = Convert.ToDouble(Convert.ToDecimal(balance)) + Convert.ToDouble(Convert.ToDecimal(taxTotal));

            template.Replace("$GRANDTOTAL$", Convert.ToString(GrandTotal));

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
        #endregion

        #region Extend Stay Reminder
        [AllowAnonymous]
        [HttpGet]
        [Route("ExtendStayReminder")]
        public async Task<ActionResult<ApiResult>> ExtendStayReminder()
        {
            try
            {

                var result = new ApiResult
                {
                    Success = false,
                    Message = "Extend Reminder Email sent Successfully"
                };
                SearchPropertyModel property = new SearchPropertyModel()
                {
                    PageNum = 1,
                    PageSize = 1000
                };
                var propertyResult = await PropertyRepository.GetPropertyList(property);
                var propertyList = propertyResult.Data as List<PropertyResultVM>;
                for (var i = 0; i < propertyList.Count; i++)
                {

                    SearchDepartureVM depatureInput = new SearchDepartureVM()
                    {
                        CompanyID = propertyList[i].CompanyID,
                        PropertyID = propertyList[i].PropertyID,
                        ToDaysDate = DateTime.Today.AddDays(5)
                    };

                    var depatureResult = await WidgetRepository.GetDepartureList(depatureInput);
                    var depatureList = depatureResult.Data as List<dynamic>;
                    for (var j = 0; j < depatureList.Count; j++)
                    {
                        SearchEmailTempleteVM searchEmailTemplate = new SearchEmailTempleteVM()
                        {
                            OperationType_Term = "Extend Stay Reminder",
                            CompanyID = propertyList[i].CompanyID,
                            PageNum = 1,
                            PageSize = 100
                        };
                        var templateResult = await EmailTemplateRepository.GetEmailTemplateByID(searchEmailTemplate);
                        var emailTemplate = templateResult.Data as EmailTemplateResultVM;

                        SearchEmailConfigVM searchConfig = new SearchEmailConfigVM()
                        {
                            EMailAccountID = emailTemplate.EMailAccountID,
                            CompanyID = propertyList[i].CompanyID,
                            PageNum = 1,
                            PageSize = 100
                        };
                        var emailConfigResult = await EmailConfigRepository.GetEmailConfigByID(searchConfig);
                        var emailConfig = emailConfigResult.Data as EmailConfigResultVm;

                        if (!String.IsNullOrEmpty(depatureList[j].EMail))
                        {
                            var toEmail = depatureList[j].EMail;

                            string Tempalete = emailTemplate.EMailBody;
                            Tempalete = Tempalete.Replace("$Line$", "<hr size='8' width='100%' color='#01136e'>");
                            Tempalete = Tempalete.Replace("$Date$", "<p align='right'><b>" + DateTime.Now.ToString("dd MMM yyy") + "</b></p>");
                            string subject = emailTemplate.EMailTitle;

                            bool isEmailSend = await _emailService.SendEmailAsync(toEmail, subject, Tempalete, null, emailConfig.EMail, emailConfig.Password, emailConfig.OutgoingMailServer, emailConfig.PortNo);
                            if (isEmailSend)
                            {
                                result.Success = true;
                                result.Message = "Extend Reminder Mail Send Successfully";
                            }
                            else
                            {
                                result.Success = false;
                                result.Message = "Extend Reminder Mail Send Fail Please Try Again";
                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ExtendStayReminder", Constants.CommonErrorMessage.NonArrivalMessage));
                            }

                        }
                        else
                        {
                            result.Success = false;
                            result.Message = "Guest has no Email Address for Send Email";
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ExtendStayReminder", Constants.CommonErrorMessage.NonArrivalMessage));
                        }
                    }


                }


                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ExtendStayReminder", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}