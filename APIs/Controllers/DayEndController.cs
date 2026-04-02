using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DBconnection.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace APIs.Controllers
{
    [Route("api/v1/DayEnd")]
    [ApiController]
    public class DayEndController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public DayEndController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Get Day End List 
        [Authorize]
        [HttpGet]
        [Route("GetDayEndList")]
        public async Task<ActionResult<ApiResult>> GetDayEndList()
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            var companyID = clsCommon.GetCompanyId(userIdentity);
            var propertyID = clsCommon.GetPropertyId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await DayEndRepository.GetDayEndList(companyID, propertyID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        DayEndListModal dayEndList = new DayEndListModal();
                        DayEndListViewModal dayEndViewList = new DayEndListViewModal();
                        dayEndViewList = spResult.Data as DayEndListViewModal;
                        dayEndList.isCheckIn = (dayEndViewList.checkIn.Count > 0 ? false : true);
                        dayEndList.isCheckOut = (dayEndViewList.checkOut.Count > 0 ? false : true);
                        dayEndList.isAccomodation = (dayEndViewList.accomodation.Count > 0 ? false : true);
                        dayEndList.isService = (dayEndViewList.service.Count > 0 ? false : true);
                        dayEndList.isOpenCounter = (dayEndViewList.counter.Count > 0 ? false : true);
                        dayEndList.isBalance = ((dayEndViewList.balance.TotalCredit - dayEndViewList.balance.TotalDebit) != 0 ? false : true);
                        result.Success = true;
                        result.Data = dayEndList;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationStatusList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUnPostedAcomodationChargesList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Get Day End UnPosted Acomodation Charges List 
        [Authorize]
        [HttpPost]
        [Route("GetDayEndUnPostedAcomodationCharges")]
        public async Task<ActionResult<ApiResult>> GetDayEndUnPostedAcomodationCharges(SearchDayEndServiceListVM input)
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

                var spResult = await DayEndRepository.GetDayEndUnPostedAcomodationCharges(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationStatusList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUnPostedAcomodationChargesList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Get Day End UnPosted Service Charges List 
        [Authorize]
        [HttpPost]
        [Route("GetDayEndUnPostedserviceCharges")]
        public async Task<ActionResult<ApiResult>> GetDayEndUnPostedserviceCharges(SearchDayEndServiceListVM input)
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

                var spResult = await DayEndRepository.GetDayEndUnPostedserviceCharges(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationStatusList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUnPostedAcomodationChargesList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Save Day End 
        [Authorize]
        [HttpGet]
        [Route("SaveDayEnd")]
        public async Task<ActionResult<ApiResult>> SaveDayEnd(string note)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            var companyID = clsCommon.GetCompanyId(userIdentity);
            var propertyID = clsCommon.GetPropertyId(userIdentity);
            var userID = clsCommon.GetLogInUserId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };
                DayEndListModal dayEndList = new DayEndListModal();
                DayEndListViewModal dayEndViewList = new DayEndListViewModal();
                var dayEndSPList = await DayEndRepository.GetDayEndList(companyID, propertyID);
                if (dayEndSPList != null)
                {
                    if (dayEndSPList.Success)
                    {
                        dayEndViewList = dayEndSPList.Data as DayEndListViewModal;
                        dayEndList.isCheckIn = (dayEndViewList.checkIn.Count > 0 ? false : true);
                        dayEndList.isCheckOut = (dayEndViewList.checkOut.Count > 0 ? false : true);
                        dayEndList.isAccomodation = (dayEndViewList.accomodation.Count > 0 ? false : true);
                        dayEndList.isService = (dayEndViewList.service.Count > 0 ? false : true);
                        dayEndList.isOpenCounter = (dayEndViewList.counter.Count > 0 ? false : true);
                        dayEndList.isBalance = ((dayEndViewList.balance.TotalCredit - dayEndViewList.balance.TotalDebit) != 0 ? false : true);
                    }
                }

                if (dayEndList.isCheckIn && dayEndList.isCheckOut && dayEndList.isAccomodation && dayEndList.isService && dayEndList.isOpenCounter && dayEndList.isBalance)
                {
                    var spResult = await DayEndRepository.SaveDayEnd(companyID, propertyID, userID, note);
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
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationStatusList", spResult.Message));
                        }
                    }

                }
                else
                {

                    result.Success = false;
                    result.Message = "Please Check Something is Pending";
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUnPostedAcomodationChargesList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Day End History
        [Authorize]
        [HttpGet]
        [Route("DayEndHistory")]
        public async Task<ActionResult<ApiResult>> DayEndHistory()
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            var companyID = clsCommon.GetCompanyId(userIdentity);
            var propertyID = clsCommon.GetPropertyId(userIdentity);

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var spResult = await DayEndRepository.DayEndHistory(companyID, propertyID);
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetReservationStatusList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUnPostedAcomodationChargesList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion
    }
}