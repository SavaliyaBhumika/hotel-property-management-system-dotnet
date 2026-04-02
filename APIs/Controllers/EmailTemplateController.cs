using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Repository;
using DBconnection.Logger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APIs.Helpers;

namespace APIs.Controllers
{
    [Route("api/v1/EmailTemplate")]
    [ApiController]
    public class EmailTemplateController : ControllerBase
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        private EmailConfigController _emailconfigController;
        private ILoggerManager _logger;
        public EmailTemplateController(IHttpContextAccessor httpContextAccessor, EmailConfigController emailconfigcontroller, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _emailconfigController = emailconfigcontroller;
            _logger = logger;
        }

        #region Email Template List

        [Authorize]
        [HttpPost]
        [Route("GetEmailTemplateList")]
        [RoleCheck(MenuName = Constants.MenuName.EMailTemplate, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetEmailTemplateList(SearchEmailTempleteVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await EmailTemplateRepository.GetEmailTemplateList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<EmailTemplateResultVM>() : spResult.Data as List<EmailTemplateResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailTemplateList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailTemplateList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Email Template By Id 

        [Authorize]
        [HttpPost]
        [Route("GetEmailTemplateByID")]
        public async Task<ActionResult<ApiResult>> GetEmailTemplateByID(SearchEmailTempleteVM input)
        {
            SearchEmailConfigVM model = new SearchEmailConfigVM();
            EmailTemplateResultVM eamilTemplate = new EmailTemplateResultVM();
            model.CompanyID = input.CompanyID;
            model.PageNum = input.PageNum;
            model.PageSize = input.PageSize;

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await EmailTemplateRepository.GetEmailTemplateByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new EmailTemplateResultVM() : spResult.Data as EmailTemplateResultVM;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailTemplateByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailTemplateByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region Email Template Insert
    
        [Authorize]
        [HttpPost]
        [Route("InsertEmailTemplate")]
        [RoleCheck(MenuName = Constants.MenuName.Company, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertEmailTemplate([FromForm]EmailtemplateModel input)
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

                var spResult = await EmailTemplateRepository.InsertEmailTemplate(input);


                if (spResult != null)
                {
                    if (spResult.Data != null)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmailTemplate", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertEmailTemplate", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Email Template Update

        [Authorize]
        [HttpPut]
        [Route("UpdateEmailTemplate")]
        [RoleCheck(MenuName = Constants.MenuName.Company, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateEmailTemplate([FromForm]EmailtemplateModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate

                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await EmailTemplateRepository.UpdateEmailTemplate(input);

                if (spResult != null)
                {
                    if (spResult.Data != null)
                    {
                       result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmailTemplate", spResult.Message));
                    }
                }
              
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateEmailTemplate", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Email Template Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteEmailTemplate")]
        [RoleCheck(MenuName = Constants.MenuName.Company, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]

        public async Task<ActionResult<ApiResult>> DeleteEmailTemplate(String templateId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                var spResult = await EmailTemplateRepository.DeleteEmailTemplate(templateId, updateLog);


                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Message = result.Message;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteEmailTemplate", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteEmailTemplate", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Email Template List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetEmailTemplateListDDL")]

        public async Task<ActionResult<ApiResult>> GetEmailTemplateListDDL(SearchEmailTempleteVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await EmailTemplateRepository.GetEmailTemplateList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<EmailTemplateResultVM>() : spResult.Data as List<EmailTemplateResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailTemplateList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetEmailTemplateList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}