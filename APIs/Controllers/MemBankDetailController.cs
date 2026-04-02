using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;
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
    [Route("api/v1/MemBankDetail")]
    [ApiController]
    public class MemBankDetailController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public MemBankDetailController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger, System.Security.Claims.ClaimsPrincipal principal)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }
        [HttpPost]
        [Route("AddEdit")]
        public async Task<ActionResult<ApiResult>> AddEdit([FromForm] MemBankDetailModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.InternalServerError
            };

            try
            {
                if (!string.IsNullOrEmpty(input.MemberID))
                {
                    var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                    input.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                    input.UpdatedOn = DateTime.Now;

                    if (string.IsNullOrEmpty(input.MemBankDetailID))
                    {
                        var spResult = await MemBankDetailRepository.Insert(input);

                        if (spResult != null)
                        {
                            if (spResult.Success)
                            {
                                if (!string.IsNullOrEmpty(spResult.Data))
                                {
                                    input.MemBankDetailID = spResult.Data;
                                }
                                result.Success = true;
                                result.Data = input;
                                result.Message = Constants.CommonErrorMessage.RecordSave;
                            }
                            else
                            {
                                result.Success = false;
                                result.Message = spResult.Message;
                                result.StatusValueCode = spResult.StatusValueCode;
                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "AddEdit", spResult.Message));
                            }
                        }
                    }
                    else
                    {
                        var spResult = await MemBankDetailRepository.Update(input);

                        if (spResult != null)
                        {
                            if (spResult.Success)
                            {
                                result.Success = true;
                                result.Data = input;
                                result.Message = Constants.CommonErrorMessage.RecordUpdate;
                            }
                            else
                            {
                                result.Success = false;
                                result.Message = spResult.Message;
                                result.StatusValueCode = spResult.StatusValueCode;
                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", spResult.Message));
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
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", ex.Message));
                return Ok(result);
            }
        }

        [HttpPost]
        [Route("GetByID")]
        public async Task<ActionResult<ApiResult>> GetMemBankDetailByID(MemBankDetailModel input)
        {
            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await MemBankDetailRepository.GetByID(input.MemberID);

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

    }
}
