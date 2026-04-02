using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/HkpWidget")]
    [ApiController]
    public class HkpWidgetController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public HkpWidgetController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Arrival List 

        [HttpPost]
        [Route("GetHkpArrivalList")]
        public async Task<ActionResult<ApiResult>> GetHkpArrivalList(SearchArrivalVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await HkpWidgetRepository.GetHkpArrivalList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<ArrivalModel>() : spResult.Data as List<ArrivalModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHkpArrivalList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHkpArrivalList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion
        #region Departure List 

        [HttpPost]
        [Route("GetHkpDepartureList")]
        public async Task<ActionResult<ApiResult>> GetHkpDepartureList(SearchDepartureVM input)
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

                var spResult = await HkpWidgetRepository.GetHkpDepartureList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHkpDepartureList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetHkpDepartureList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region wid_HouseKeeping_Schedule
        [HttpPost]
        [Route("hkpScheduleHousekeepingRoom")]
        public async Task<ActionResult<ApiResult>> hkpScheduleHousekeepingRoom(SearchHousekeepingRoomComparisionVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {

                var spResult = await HkpWidgetRepository.hkpScheduleHousekeepingRoom(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<dynamic>() : spResult.Data as List<dynamic>;
                        result.Message = Constants.CommonErrorMessage.RecordMessage;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "hkpScheduleHousekeepingRoom", result.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "hkpScheduleHousekeepingRoom", result.Message));
                return Ok(result);
            }
        }
        #endregion

        #region acc_GetVendorsList
        [HttpPost]
        [Route("GetaccountVendorsList")]
        public async Task<ActionResult<ApiResult>> GetaccountVendorsList(SearchVendorsVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await HkpWidgetRepository.GetaccountVendorsList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<Vendors>() : spResult.Data as List<Vendors>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetaccountVendorsList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetaccountVendorsList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region Resrvation HkpRoom List  

        [HttpPost]
        [Route("GetResrvationHkpRoomList")]
        public async Task<ActionResult<ApiResult>> GetResrvationHkpRoomList(SearchManageHousekeepingVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await HkpWidgetRepository.GetResrvationHkpRoomList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetResrvationHkpRoomList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetResrvationHkpRoomList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion





        #region General Bill List 
        [HttpPost]
        [Route("GetMiscExpenseBillList")]
        public async Task<ActionResult<ApiResult>> GetMiscExpenseBillList(SearchMiscExpenseBillVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await HkpWidgetRepository.GetMiscExpenseBillList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<MiscExpenseBill>() : spResult.Data as List<MiscExpenseBill>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMiscExpenseBillList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetMiscExpenseBillList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region  General Bill  Insert

        [Authorize]
        [HttpPost]
        [Route("InsertGeneralBill")]
        public async Task<ActionResult<ApiResult>> InsertGeneralBill([FromForm] MiscExpenseBillViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.misGeneralBil.CreatedBy))
                {
                    input.misGeneralBil.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.misGeneralBil.CompanyID))
                {
                    input.misGeneralBil.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.misGeneralBil.PropertyID))
                {
                    input.misGeneralBil.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await HkpWidgetRepository.InsertGeneralBill(input);

                if (spResult != null)
                {
                    string MiscExpenseBillID;

                    if (spResult.Success)
                    {
                        MiscExpenseBillID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(MiscExpenseBillID))
                        {
                            input.misGeneralBil.MiscExpenseBillID = MiscExpenseBillID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                        foreach (var item in input.GeneraExpensebillDetail)
                        {
                            MiscExpenseBillDetail billdetail = new MiscExpenseBillDetail();
                            billdetail.CompanyID = input.misGeneralBil.CompanyID;
                            billdetail.PropertyID = input.misGeneralBil.PropertyID;
                            billdetail.MiscExpenseBillID = MiscExpenseBillID;
                            billdetail.ItemNarration = item.ItemNarration;
                            billdetail.NetAmt = item.NetAmt;
                            billdetail.GrossAmt = item.GrossAmt;
                            billdetail.TAX = item.TAX;
                            billdetail.Qty = item.Qty;
                            billdetail.Rate = item.Rate;

                            var spResult1 = await HkpWidgetRepository.GeneraExpensebillDetailAdd(billdetail);
                        }

                        MiscExpenseBillPayment BillPayment = new MiscExpenseBillPayment();

                        BillPayment.CompanyID = input.misGeneralBil.CompanyID;
                        BillPayment.PropertyID = input.misGeneralBil.PropertyID;
                        BillPayment.VendorID = input.misGeneralBil.VendorID;
                        BillPayment.AssociationID = input.misGeneralBil.MiscExpenseBillID;
                        BillPayment.UserID = clsCommon.GetLogInUserId(userIdentity);
                        BillPayment.CounterID = input.expensebillpaymen.CounterID;
                        BillPayment.Amt = input.misGeneralBil.BillAmt;
                        BillPayment.TransactionZone_Term = input.expensebillpaymen.TransactionZone_Term;

                        var spResult2 = await HkpWidgetRepository.GeneraExpensebillPosting(BillPayment);

                        if (input.expensebillpaymen.IsPaymentTrue == true)
                        {

                            BillPayment.VendorID = input.misGeneralBil.VendorID;
                            BillPayment.AssociationID = input.misGeneralBil.MiscExpenseBillID;
                            BillPayment.UserID = clsCommon.GetLogInUserId(userIdentity);
                            BillPayment.CounterID = input.expensebillpaymen.CounterID;
                            BillPayment.Amt = input.misGeneralBil.PaidAmt;
                            BillPayment.TransactionZone_Term = input.expensebillpaymen.TransactionZone_Term;


                            BillPayment.CompanyID = input.misGeneralBil.CompanyID;
                            BillPayment.PropertyID = input.misGeneralBil.PropertyID;
                            BillPayment.MiscExpenseBillID = MiscExpenseBillID;
                            BillPayment.SettleAmt = input.misGeneralBil.PaidAmt;
                            BillPayment.PaymentAcctID = input.expensebillpaymen.PaymentAcctID;
                            BillPayment.MOP_Term = input.expensebillpaymen.MOP_Term;

                            var spResult3 = await HkpWidgetRepository.GeneraBillPaymentAdd(BillPayment);
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertGeneralBill", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertGeneralBill", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion
        #region  General Bill  Update

        [Authorize]
        [HttpPost]
        [Route("UpdateGeneralBill")]
        public async Task<ActionResult<ApiResult>> UpdateGeneralBill([FromForm] MiscExpenseBillViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.misGeneralBil.CreatedBy))
                {
                    input.misGeneralBil.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.misGeneralBil.CompanyID))
                {
                    input.misGeneralBil.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.misGeneralBil.PropertyID))
                {
                    input.misGeneralBil.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                MiscExpenseBillPayment BillPayment = new MiscExpenseBillPayment();
                if (input.expensebillpaymen.IsPaymentTrue == true)
                {
                    BillPayment.VendorID = input.misGeneralBil.VendorID;
                    BillPayment.AssociationID = input.misGeneralBil.MiscExpenseBillID;
                    BillPayment.UserID = clsCommon.GetLogInUserId(userIdentity);
                    BillPayment.CounterID = input.expensebillpaymen.CounterID;
                    BillPayment.Amt = input.misGeneralBil.PaidAmt;
                    BillPayment.TransactionZone_Term = input.expensebillpaymen.TransactionZone_Term;


                    BillPayment.CompanyID = input.misGeneralBil.CompanyID;
                    BillPayment.PropertyID = input.misGeneralBil.PropertyID;
                    BillPayment.MiscExpenseBillID = input.misGeneralBil.MiscExpenseBillID;
                    BillPayment.SettleAmt = input.misGeneralBil.PaidAmt;
                    BillPayment.MOP_Term = input.expensebillpaymen.MOP_Term;
                    BillPayment.PaymentAcctID = input.expensebillpaymen.PaymentAcctID;


                    var spResult3 = await HkpWidgetRepository.GeneraBillPaymentAdd(BillPayment);
                    if (spResult3 != null)
                    {
                        if (spResult3.Success)
                        {
                            result.Success = true;
                            result.Data = spResult3.Data;
                        }
                        else
                        {
                            result.Success = false;
                            result.Message = spResult3.Message;
                            result.StatusValueCode = spResult3.StatusValueCode;
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateGeneralBill", spResult3.Message));
                        }
                    }

                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateGeneralBill", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion



        //#region  General Bill  Update

        //[Authorize]
        //[HttpPost]
        //[Route("UpdateGeneralBill")]
        //public async Task<ActionResult<ApiResult>> UpdateGeneralBill([FromForm] MiscExpenseBillViewModel input)
        //{
        //    try
        //    {
        //        var result = new ApiResult
        //        {
        //            Success = false,
        //            Message = Constants.CommonErrorMessage.RecordSave
        //        };

        //        var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

        //        if (string.IsNullOrEmpty(input.misGeneralBil.CreatedBy))
        //        {
        //            input.misGeneralBil.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
        //        }

        //        if (string.IsNullOrEmpty(input.misGeneralBil.CompanyID))
        //        {
        //            input.misGeneralBil.CompanyID = clsCommon.GetCompanyId(userIdentity);
        //        }
        //        if (string.IsNullOrEmpty(input.misGeneralBil.PropertyID))
        //        {
        //            input.misGeneralBil.PropertyID = clsCommon.GetPropertyId(userIdentity);
        //        }

        //        var spResult = await HkpWidgetRepository.UpdateGeneralBill(input);

        //        if (spResult != null)
        //        {
        //            if (spResult.Success)
        //            {


        //                if (!string.IsNullOrEmpty(input.misGeneralBil.MiscExpenseBillID))
        //                {
        //                    result.Success = true;
        //                    result.Data = spResult.Data;
        //                    //var wfdresult = await AccountRepository.DeleteAccountTax(null, inputModel.account.AcctID, inputModel.account.UpdateLog);

        //                }

        //                foreach (var item in input.GeneraExpensebillDetail)
        //                {
        //                    MiscExpenseBillDetail billdetail = new MiscExpenseBillDetail();
        //                    billdetail.CompanyID = input.misGeneralBil.CompanyID;
        //                    billdetail.PropertyID = input.misGeneralBil.PropertyID;
        //                    billdetail.MiscExpenseBillID = input.misGeneralBil.MiscExpenseBillID;
        //                    billdetail.ItemNarration = item.ItemNarration;
        //                    billdetail.NetAmt = item.NetAmt;
        //                    billdetail.GrossAmt = item.GrossAmt;
        //                    billdetail.TAX = item.TAX;
        //                    billdetail.Qty = item.Qty;
        //                    billdetail.Rate = item.Rate;
        //                    var spResult1 = await HkpWidgetRepository.GeneraExpensebillDetailAdd(billdetail);
        //                }


        //                MiscExpenseBillPayment BillPayment = new MiscExpenseBillPayment();

        //                BillPayment.CompanyID = input.misGeneralBil.CompanyID;
        //                BillPayment.PropertyID = input.misGeneralBil.PropertyID;
        //                BillPayment.VendorID = input.misGeneralBil.VendorID;
        //                BillPayment.AssociationID = input.misGeneralBil.MiscExpenseBillID;
        //                BillPayment.UserID = clsCommon.GetLogInUserId(userIdentity);
        //                BillPayment.CounterID = input.expensebillpaymen.CounterID;
        //                BillPayment.Amt = input.misGeneralBil.BillAmt;
        //                BillPayment.TransactionZone_Term = input.expensebillpaymen.TransactionZone_Term;

        //                var spResult2 = await HkpWidgetRepository.GeneraExpensebillPosting(BillPayment);


        //                if (input.expensebillpaymen.IsPaymentTrue == true)
        //                {
        //                    BillPayment.VendorID = input.misGeneralBil.VendorID;
        //                    BillPayment.AssociationID = input.misGeneralBil.MiscExpenseBillID;
        //                    BillPayment.UserID = clsCommon.GetLogInUserId(userIdentity);
        //                    BillPayment.CounterID = input.expensebillpaymen.CounterID;
        //                    BillPayment.Amt = input.misGeneralBil.PaidAmt;
        //                    BillPayment.TransactionZone_Term = input.expensebillpaymen.TransactionZone_Term;


        //                    BillPayment.CompanyID = input.misGeneralBil.CompanyID;
        //                    BillPayment.PropertyID = input.misGeneralBil.PropertyID;
        //                    BillPayment.MiscExpenseBillID = input.misGeneralBil.MiscExpenseBillID;
        //                    BillPayment.SettleAmt = input.misGeneralBil.PaidAmt;
        //                    BillPayment.MOP_Term = input.expensebillpaymen.MOP_Term;
        //                    BillPayment.PaymentAcctID = input.expensebillpaymen.PaymentAcctID;


        //                    var spResult3 = await HkpWidgetRepository.GeneraBillPaymentAdd(BillPayment);
        //                }
        //            }
        //            else
        //            {
        //                result.Success = false;
        //                result.Message = spResult.Message;
        //                result.StatusValueCode = spResult.StatusValueCode;
        //                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertGeneralBill", spResult.Message));
        //            }
        //        }
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertGeneralBill", ex.Message));

        //        return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
        //    }
        //}

        //#endregion

        #region MiscExpenseBill_GetbyId
        [HttpPost]
        [Route("GetByMiscExpenseBillId")]
        public async Task<ActionResult<ApiResult>> GetByMiscExpenseBillId(SearchMiscExpenseBillVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await HkpWidgetRepository.GetByMiscExpenseBillId(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByMiscExpenseBillId", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetByMiscExpenseBillId", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region General Bill Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteGeneralBill")]
        public async Task<ActionResult<ApiResult>> DeleteGeneralBill(string miscExpenseBillID, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {
                //var wfdresult = await AccountRepository.DeleteAccountTax(null, AccountId, updateLog);
                var spResult = await HkpWidgetRepository.DeleteGeneralBill(miscExpenseBillID, updateLog);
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteGeneralBill", result.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteGeneralBill", result.Message));
                return Ok(result);
            }
        }

        #endregion
    }
}