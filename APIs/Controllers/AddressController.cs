using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{

    [Authorize]
    [Route("api/v1/Address")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public AddressController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Address By Id 


        [HttpPost]
        [Route("GetAddressByID")]
        public async Task<ActionResult<ApiResult>> GetAddressByID(SearchAddressVM input)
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
              

                var spResult = await AddressRepository.GetAddressByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data as AddressResultVM;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAddressByID", result.Message));
                    }
                } 
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAddressByID", result.Message));
                return Ok(result);
            }
        }
        #endregion


        #region Address By Id 

        [HttpPost]
        [Route("GetCompanyAddressByID")]
        public async Task<ActionResult<ApiResult>> GetCompanyAddressByID(SearchAddressVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await AddressRepository.GetCompanyAddressByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<AddressResultVM>() : spResult.Data as List<AddressResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCompanyAddressByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCompanyAddressByID", result.Message));
                return Ok(result);
            }
        }

        #endregion
        #region Address Insert

        [HttpPost]
        [Route("InsertAddress")]
        public async Task<ActionResult<ApiResult>> InsertAddress(AddressModel input)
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

                var spResult = await AddressRepository.InsertAddress(input);

                if (spResult != null)
                {
                    result.Success = true;
                    result.Data = spResult.Data;
                }
                else
                {
                    result.Success = false;
                    result.Data = spResult.Message;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAddress", spResult.Message));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAddress", result.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Address Update

        [HttpPut]
        [Route("UpdateAddress")]
        public async Task<ActionResult<ApiResult>> UpdateAddress(AddressModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await AddressRepository.UpdateAddress(input);

                if (spResult != null)
                {
                    result.Success = true;
                    result.Data = spResult.Data;
                }
                else
                {
                    result.Success = false;
                    result.Data = spResult.Message;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateAddress", spResult.Message));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateAddress", result.Message));
                return Ok(result);
            }
        }

        #endregion
    }
}