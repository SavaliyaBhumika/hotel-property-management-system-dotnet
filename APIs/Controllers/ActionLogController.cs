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
using DBconnection.Logger;

namespace APIs.Controllers
{
 
    [Authorize]
    [Route("api/v1/ActionLog")]
    [ApiController]
    public class ActionLogController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public ActionLogController (IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        #region ActionLog List 
        [HttpPost]
        [Route("GetActionLogList")]
        public async Task<ActionResult<ApiResult>> GetActionLogList(ActionLogVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ActionLogRepository.GetActionLogList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetActionLogList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetActionLogList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));

            }
        }
        #endregion

        #region ActionLog Insert


        [HttpPost]
        [Route("InsertActionLog")]
        public async Task<ActionResult<ApiResult>> InsertActionLog(ActionLogModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.UserID))
                {
                    input.UserID = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                

                var spResult = await ActionLogRepository.InsertActionLog(input);

                if (spResult != null)
                {
                    string ActionLogID;

                    if (spResult.Success)
                    {
                        ActionLogID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(ActionLogID))
                        {
                            input.ActionLogID = ActionLogID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertActionLog", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                 _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertActionLog", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        

        #region Get ActionLog Id 
         
        [HttpPost]
        [Route("GetActionLogByID")]
        public async Task<ActionResult<ApiResult>> GetActionLogByID(ActionLogVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await ActionLogRepository.GetActionLogByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetActionLogByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                 _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetActionLogByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

    }
}