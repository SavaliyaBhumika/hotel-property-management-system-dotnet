using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace APIs.Controllers
{
    [Route("api/v1/RateService")]
    [ApiController]
    public class RateServiceController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RateServiceController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        #region RateService List 

        //[Authorize]
        [HttpPost]
        [Route("GetRateServiceList")]
        public async Task<ActionResult<ApiResult>> GetRateServiceList(SearchRateServiceVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RateServicesRepository.GetRateServiceList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<RateServicesModel>() : spResult.Data as List<RateServicesModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region RateService Insert

        //[Authorize]
        [HttpPost]
        [Route("InsertRateService")]
        public async Task<ActionResult<ApiResult>> InsertRateService([FromForm] RateServicesModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CreatedBy))
                {
                    input.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RateServicesRepository.InsertRateService(input);

                if (spResult != null)
                {
                    string RateServiceID;

                    if (spResult.Success)
                    {
                        RateServiceID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(RateServiceID))
                        {
                            input.RateServiceID = RateServiceID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region RateService Update

        //  [Authorize]
        [HttpPost]
        [Route("UpdateRateService")]
        public async Task<ActionResult<ApiResult>> UpdateRateService([FromForm] RateServicesModel inputModel)
        {
            try
            {
                // var input = new PropertyResultVM();
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.UpdatedBy))
                {
                    inputModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RateServicesRepository.UpdateRateService(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.RateServiceID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region RateService Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteRateService")]
        public async Task<ActionResult<ApiResult>> DeleteRateService(SearchRateServiceVM model, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await RateServicesRepository.DeleteRateService(model, updateLog);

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
                        // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Get RateService By Id 

        //[Authorize]
        [HttpPost]
        [Route("GetRateServiceByID")]
        public async Task<ActionResult<ApiResult>> GetRateServiceByID(SearchRateServiceVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RateServicesRepository.GetRateServiceByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new RateServicesModel() : spResult.Data as RateServicesModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}