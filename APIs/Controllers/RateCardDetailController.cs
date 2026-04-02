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
    [Route("api/v1/RateCardDetail")]
    [ApiController]
    public class RateCardDetailController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RateCardDetailController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        #region RateCardDetail List 

        //[Authorize]
        [HttpPost]
        [Route("GetRateCardDetailList")]
        public async Task<ActionResult<ApiResult>> GetRateCardDetailList(SearchRateCardDetailVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RateCardDetailRepository.GetRateCardDetailList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<RateCardDetailModel>() : spResult.Data as List<RateCardDetailModel>;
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

        #region RateCardDetail Insert

        //[Authorize]
        [HttpPost]
        [Route("InsertRateCardDetail")]
        public async Task<ActionResult<ApiResult>> InsertRateCardDetail([FromForm] RateCardDetailModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                                
                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RateCardDetailRepository.InsertRateCardDetail(input);

                if (spResult != null)
                {
                    string RateDetailID;

                    if (spResult.Success)
                    {
                        RateDetailID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(RateDetailID))
                        {
                            input.RateDetailID = RateDetailID;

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

        #region RateCardDetail Update

        //  [Authorize]
        [HttpPost]
        [Route("UpdateRateCardDetail")]
        public async Task<ActionResult<ApiResult>> UpdateRateCardDetail([FromForm] RateCardDetailModel inputModel)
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

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RateCardDetailRepository.UpdateRateCardDetail(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.RateDetailID))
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

        #region RateCardDetail Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteRateCardDetail")]
        public async Task<ActionResult<ApiResult>> DeleteRateCardDetail(SearchRateCardDetailVM input, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await RateCardDetailRepository.DeleteRateCardDetail(input, updateLog);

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

        #region Get RateCardDetail By Id 

        //[Authorize]
        [HttpPost]
        [Route("GetRateCardDetailByID")]
        public async Task<ActionResult<ApiResult>> GetRateCardDetailByID(SearchRateCardDetailVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RateCardDetailRepository.GetRateCardDetailByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new RateCardDetailModel() : spResult.Data as RateCardDetailModel;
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