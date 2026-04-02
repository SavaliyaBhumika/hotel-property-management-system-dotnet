using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;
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
    [Route("api/v1/Companyconfig")]
    [ApiController]
    public class CompanyconfigController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public CompanyconfigController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }
         

        #region Companyconfig List

        [HttpGet]
        [Route("GetCompanyConfigList")]
        [RoleCheck(MenuName = Constants.MenuName.CompanyConfig, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetCompanyConfigList(string CompanyID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await CompanyconfigRepository.GetCompanyConfigList(CompanyID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<CompanyconfigResultVM>() : spResult.Data as List<CompanyconfigResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Companyconfig Get By ID

        [AllowAnonymous]
        [HttpGet]
        [Route("GetCompanyconfigById")]
        public async Task<ActionResult<ApiResult>> GetCompanyconfigById(string CompanyID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await CompanyconfigRepository.GetCompanyconfigById(CompanyID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new CompanyconfigResultVM() : spResult.Data as CompanyconfigResultVM;
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                         _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCompanyconfigById", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCompanyconfigById", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Companyconfig Insert

        [Authorize]
        [HttpPost]
        [Route("InsertCompanyconfig")]
        [RoleCheck(MenuName = Constants.MenuName.CompanyConfig, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertCompanyconfig([FromForm]CompanyConfigViewModel model)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };
                var input = model.configModel;

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await CompanyconfigRepository.InsertCompanyconfig(input);

                if (spResult != null)
                {
                    result.Success = true;
                    result.Data = spResult.Data;
                    result.Message = Constants.CompanyConfigurationMessage.CompanyConfigurationInsertSuccess;
                }
                else
                {
                    result.Success = false;
                    result.Message = spResult.Message;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertCompanyconfig", spResult.Message));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                  _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertCompanyconfig", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Companyconfig Update

        [Authorize]
        [HttpPut]
        [Route("UpdateCompanyconfig")]
        [RoleCheck(MenuName = Constants.MenuName.CompanyConfig, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateCompanyconfig([FromForm]CompanyConfigViewModel model)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };
                var input = model.configModel;
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await CompanyconfigRepository.UpdateCompanyconfig(input);

                if (spResult.Data != null)
                {
                    result.Success = true;
                    result.Data = spResult.Data;
                    result.Message = Constants.CompanyConfigurationMessage.CompanyConfigurationUpdateSuccess;
                }
                else
                {
                    result.Success = false;
                    result.Message = spResult.Message;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCompanyconfig", result.Message));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCompanyconfig", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Companyconfig Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteCompanyconfig")]
        [RoleCheck(MenuName = Constants.MenuName.CompanyConfig, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]

        public async Task<ActionResult<ApiResult>> DeleteCompanyconfig(String companyId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                var spResult = await CompanyconfigRepository.DeleteCompanyconfig(companyId,updateLog);

                if (spResult != null)
                {
                    result.Success = true;
                    result.Data = spResult.Data;
                    result.Message = Constants.CompanyConfigurationMessage.CompanyConfigurationDeleteSuccess;
                }
                else
                {
                    result.Success = false;
                    result.Message = spResult.Message;
                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteCompanyconfig", result.Message));
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteCompanyconfig", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Companyconfig List

        [HttpGet]
        [Route("GetCompanyConfigDDL")]

        public async Task<ActionResult<ApiResult>> GetCompanyConfigDDL(string CompanyID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await CompanyconfigRepository.GetCompanyConfigList(CompanyID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<CompanyconfigResultVM>() : spResult.Data as List<CompanyconfigResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

    }
}