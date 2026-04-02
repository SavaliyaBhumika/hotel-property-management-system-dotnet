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
    [Route("api/v1/ResserviceList")]
    [ApiController]
    public class ResserviceListController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public ResserviceListController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, System.Security.Claims.ClaimsPrincipal principal)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        [HttpPost]
        [Route("GetResserviceListByReservationID")]
        public async Task<ActionResult<ApiResult>> GetResserviceListByReservationID(SearchResserviceListReservationIDVM input)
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


                var spResult = await ResserviceListRepository.GetListByReservationID(input);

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
        [Route("ResserviceListCalculateServiceRates")]
        public async Task<ActionResult<ApiResult>> ResserviceListCalculateServiceRates(ResserviceListCalculate_Service_RatesVM input)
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


                var spResult = await ResserviceListRepository.ResserviceListCalculate_Service_Rates(input);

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

        [HttpPost]
        [Route("GetServicesAndPackages")]
        public async Task<ActionResult<ApiResult>> GetServicesAndPackages(string Type)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await ResserviceListRepository.GetServicesAndPackages(clsCommon.GetCompanyId(userIdentity), clsCommon.GetPropertyId(userIdentity), Type);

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

        [HttpPost]
        [Route("GetServicesAndPackages_GetItemDetails")]
        public async Task<ActionResult<ApiResult>> GetServicesAndPackages_GetItemDetails(SearchServicesAndPackagesItemDetailsVM input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                if (input.QTY <= 0)
                {
                    input.QTY = 1;
                }

                if (input.Type.ToUpper() == "PACKAGES")
                {
                    input.QTY = 1;
                }

                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await ResserviceListRepository.GetServicesAndPackages_GetItemDetails(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetServicesAndPackages_GetItemDetails", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetServicesAndPackages_GetItemDetails", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("InsertBulkByXML")]
        public async Task<ActionResult<ApiResult>> InsertBulkByXML(Reservation_ResServiceBulkSaveModel input)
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
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await ResserviceListRepository.InsertBulkByXML(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = spResult.Message;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertBulkByXML", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertBulkByXML", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
    }
}