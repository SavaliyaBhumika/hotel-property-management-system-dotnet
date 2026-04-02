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
    [Route("api/v1/ResBlockDateRate")]
    [ApiController]
    public class ResBlockDateRateController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public ResBlockDateRateController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, System.Security.Claims.ClaimsPrincipal principal)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        [HttpPost]
        [Route("GetResBlockDateRateListByReservationID")]
        public async Task<ActionResult<ApiResult>> GetResBlockDateRateListByReservationID(SearchResBlockDateRateReservationIDVM input)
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


                var spResult = await ResBlockDateRateRepository.GetListByReservationID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetResBlockDateRateListByReservationID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetResBlockDateRateListByReservationID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetResBlockDateRateCalculateRates")]
        public async Task<ActionResult<ApiResult>> GetResBlockDateRateCalculateRates(ResBlockDateRateCalculate_RatesVM input)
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


                var spResult = await ResBlockDateRateRepository.ResBlockDateRateCalculate_Rates(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ResBlockDateRateCalculate_Rates", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "ResBlockDateRateCalculate_Rates", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
    }
}