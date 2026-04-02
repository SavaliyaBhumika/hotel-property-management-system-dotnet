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
    [Route("api/v1/ProjectTerm")]
    [ApiController]
    public class ProjectTermController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public ProjectTermController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }
        #region Project Term List 


        [HttpPost]
        [Route("GetProjectTermList")]
       [RoleCheck(MenuName = Constants.MenuName.InfillSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetProjectTermList(SearchProjectTermVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Data = null,
                    Message = string.Empty
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await ProjectTermRepository.GetProjectTermList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = "Project Term data fatched successfully!";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region ProjectTerm Insert


        [HttpPost]
        [Route("InsertProjectTerm")]
        [RoleCheck(MenuName = Constants.MenuName.InfillSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertProjectTerm([FromForm]ProjectTermModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);


                var spResult = await ProjectTermRepository.InsertProjectTerm(input);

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
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertProjectTerm", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region ProjectTerm Update

        [HttpPost]
        [Route("UpdateProjectTerm")]
        [RoleCheck(MenuName = Constants.MenuName.InfillSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateProjectTerm([FromForm]ProjectTermModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };
                 
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await ProjectTermRepository.UpdateProjectTerm(input);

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
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProjectTerm", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region ProjectTerm Delete

        [HttpGet]
        [Route("DeleteProjectTerm")]
        [RoleCheck(MenuName = Constants.MenuName.InfillSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]

        public async Task<ActionResult<ApiResult>> DeleteProjectTerm(String termId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                var spResult = await ProjectTermRepository.DeleteProjectTerm(termId, updateLog);

                if (spResult != null)
                {
                    result.Success = true;
                    result.Data = spResult.Data;
                }
                else
                {
                    result.Success = false;
                    result.Data = spResult.Message;
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteProjectTerm", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Project Term List Dropdown


        [HttpPost]
        [Route("GetProjectTermListDDL")]

        public async Task<ActionResult<ApiResult>> GetProjectTermListDDL(SearchProjectTermVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Data = null,
                    Message = string.Empty
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await ProjectTermRepository.GetProjectTermList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = "Project Term data fatched successfully!";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region ProjectTerm By Id 

        [Authorize]
        [HttpPost]
        [Route("GetProjectTermByID")]
        public async Task<ActionResult<ApiResult>> GetProjectTermByID(SearchProjectTermVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await ProjectTermRepository.GetProjectTermByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new ProjectTermResultVM() : spResult.Data as ProjectTermResultVM;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region Project Term List 


        [HttpPost]
        [Route("GetProjectTermDDL")] 
        public async Task<ActionResult<ApiResult>> GetProjectTermDDL(SearchProjectTermVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Data = null,
                    Message = string.Empty
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await ProjectTermRepository.GetProjectTermList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = "Project Term data fatched successfully!";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermDDL", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetProjectTermDDL", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}