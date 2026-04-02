using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Logger;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APIs.Helpers;

namespace APIs.Controllers
{
    [Route("api/v1/EmailConfig")]
    [ApiController]
    public class EmailConfigController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public EmailConfigController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Email Config List

        [Authorize]
        [HttpPost]
        [Route("GetEmailConfigList")]
        [RoleCheck(MenuName = Constants.MenuName.EMailConfig, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetEmailConfigList(SearchEmailConfigVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await EmailConfigRepository.GetEmailConfigList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<EmailConfigResultVm>() : spResult.Data as List<EmailConfigResultVm>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailConfigList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailConfigList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Email Config Insert

        [Authorize]
        [HttpPost]
        [Route("InsertEmailConfig")]
        [RoleCheck(MenuName = Constants.MenuName.EMailConfig, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertEmailConfig([FromForm] EmailConfigResultVm inputModel)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                StringBuilder errorMessage = new StringBuilder();

                if (errorMessage.Length > 0)
                {
                    result.Success = false;
                    result.Message = Convert.ToString(errorMessage);
                    return Ok(result);
                }

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.CreatedBy))
                {
                    inputModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await EmailConfigRepository.InsertEmailConfig(inputModel);

                if (spResult != null)
                {
                    string emailAccountID;

                    if (spResult.Data != null)
                    {
                        emailAccountID = Convert.ToString(spResult.Data);
                        if (!string.IsNullOrEmpty(emailAccountID))
                        {
                            inputModel.EMailAccountID = emailAccountID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmailConfig", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmailConfig", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Email Config Update

        [Authorize]
        [HttpPost]
        [Route("UpdateEmailConfig")]
        [RoleCheck(MenuName = Constants.MenuName.EMailConfig, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateEmailConfig([FromForm] EmailConfigResultVm inputModel)
        {
            try
            {
                // var input = new PropertyResultVM();
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };
                StringBuilder errorMessage = new StringBuilder();

                if (errorMessage.Length > 0)
                {
                    result.Success = false;
                    result.Message = Convert.ToString(errorMessage);
                    return Ok(result);
                }

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.UpdatedBy))
                {
                    inputModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await EmailConfigRepository.UpdateEmailConfig(inputModel);

                if (spResult != null)
                {
                    if (spResult.Data != null)
                    {
                        result.Success = true;
                        result.Data = spResult.Message;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmailConfig", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmailConfig", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Email Config Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteEmailConfig")]
        [RoleCheck(MenuName = Constants.MenuName.EMailConfig, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]

        public async Task<ActionResult<ApiResult>> DeleteEmailConfig(String emailAccountId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                var spResult = await EmailConfigRepository.DeleteEmailConfig(emailAccountId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteEmailConfig", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteEmailConfig", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Email Config By Id 

        [Authorize]
        [HttpPost]
        [Route("GetEmailConfigByID")]
        public async Task<ActionResult<ApiResult>> GetEmailConfigByID(SearchEmailConfigVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await EmailConfigRepository.GetEmailConfigByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new EmailConfigResultVm() : spResult.Data as EmailConfigResultVm;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailConfigByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailConfigByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Email Config List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetEmailConfigListDDL")]

        public async Task<ActionResult<ApiResult>> GetEmailConfigListDDL(SearchEmailConfigVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await EmailConfigRepository.GetEmailConfigList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<EmailConfigResultVm>() : spResult.Data as List<EmailConfigResultVm>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailConfigList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailConfigList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

    }
}