using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Logger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;

namespace APIs.Controllers
{
    [Route("api/v1/Department")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger; 

        public DepartmentController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Department List 

        [Authorize]
        [HttpPost]
        [Route("GetDepartmentList")]
        [RoleCheck(MenuName = Constants.MenuName.DepartmentSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetDepartmentList(SearchDepartmentModelVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await DepartmentRepository.GetDepartmentList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<DepartmentModel>() : spResult.Data as List<DepartmentModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDepartmentList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDepartmentList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Department Insert

        [Authorize]
        [HttpPost]
        [Route("InsertDepartment")]
        [RoleCheck(MenuName = Constants.MenuName.DepartmentSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertDepartment([FromForm]DepartmentModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.CreatedBy))
                {
                    input.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await DepartmentRepository.InsertDepartment(input);

                if (spResult != null)
                {
                    string departmentID;

                    if (spResult.Data != null)
                    {
                        departmentID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(departmentID))
                        {
                            input.DepartmentID = departmentID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertDepartment", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertDepartment", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Department Update

        [Authorize]
        [HttpPost]
        [Route("UpdateDepartment")]
        [RoleCheck(MenuName = Constants.MenuName.DepartmentSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateDepartment([FromForm] DepartmentModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };
            try
            {  
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.CreatedBy))
                {
                    inputModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await DepartmentRepository.UpdateDepartment(inputModel);

                if (spResult != null)
                {
                    if (spResult.Data != null)
                    {
                        if (!string.IsNullOrEmpty(inputModel.DepartmentID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateDepartment", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateDepartment", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Department Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteDepartment")]
        [RoleCheck(MenuName = Constants.MenuName.DepartmentSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]

        public async Task<ActionResult<ApiResult>> DeleteDepartment(String departmentId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };
            try
            { 
                var spResult = await DepartmentRepository.DeleteDepartment(departmentId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteDepartment", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            { 
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteDepartment", ex.Message));
                return Ok(result);
            }
        }

        #endregion
        #region Department List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetDepartmentListDDL")]

        public async Task<ActionResult<ApiResult>> GetDepartmentListDDL(SearchDepartmentModelVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await DepartmentRepository.GetDepartmentList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<DepartmentModel>() : spResult.Data as List<DepartmentModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDepartmentList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDepartmentList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Department By Id 

        [Authorize]
        [HttpPost]
        [Route("GetDepartmentByID")]
        public async Task<ActionResult<ApiResult>> GetDepartmentByID(SearchDepartmentModelVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            { 
                var spResult = await DepartmentRepository.GetDepartmentByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new DepartmentModel() : spResult.Data as DepartmentModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                       _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteDepartment", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteDepartment", ex.Message));
                return Ok(result);
            }
        }
        #endregion
    }
}
