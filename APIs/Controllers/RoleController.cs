using APIs.Helpers;
using Common.Helpers;
using DBconnection.Logger;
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
    [Route("api/v1/Role")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public RoleController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

         

        #region Role List 

        [Authorize]
        [HttpPost]
        [Route("GetRoleList")]
        [RoleCheck(MenuName = Constants.MenuName.RoleSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetRoleList(SearchRoleVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            try
            {
                var spResult = await RoleRepository.GetRoleList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoleList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoleList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        #region Role Insert

        [Authorize]
        [HttpPost]
        [Route("InsertRole")]
        [RoleCheck(MenuName = Constants.MenuName.RoleSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertRole(RoleModel input)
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

                var spResult = await RoleRepository.InsertRole(input);

                if (spResult != null)
                {
                    string RoleID;

                    if (spResult.Success)
                    {
                        RoleID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(RoleID))
                        {
                            input.RoleID = RoleID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRole", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRole", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Role Update

        [Authorize]
        [HttpPost]
        [Route("UpdateRole")]
        [RoleCheck(MenuName = Constants.MenuName.RoleSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateRole([FromForm] RoleModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };
            try
            {  
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.UpdatedBy))
                {
                    inputModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RoleRepository.UpdateRole(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.RoleID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRole", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRole", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Role Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteRole")]
        [RoleCheck(MenuName = Constants.MenuName.RoleSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteRole(String roleId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };
            try
            {
                var spResult = await RoleRepository.DeleteRole(roleId, updateLog);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Message = Constants.RoleMessage.RoleDeleteSuccess;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                         _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteRole", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            { 
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteRole", ex.Message));
                result.Success = false;
                result.Message = ex.Message;
                return Ok(result);
            } 
        }

        #endregion

        #region GetRoleByID

        [Authorize]
        [HttpPost]
        [Route("GetRoleByID")]
        public async Task<ActionResult<ApiResult>> GetRoleByID(SearchRoleVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            try
            { 
                input.PageNum = 1;
                input.PageSize = 1;
                var spResult = await RoleRepository.GetRoleByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoleByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoleByID", ex.Message));
                result.Success = false;
                result.Message = ex.Message;
                return Ok(result);
            }
        }
        #endregion


        #region Role Insert With Detail

        [Authorize]
        [HttpPost]
        [Route("InsertRoleWithRights")]
        [RoleCheck(MenuName = Constants.MenuName.RoleSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertRoleWithRights([FromForm]RoleViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.roleModel.CreatedBy))
                {
                    input.roleModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.roleModel.CompanyID))
                {
                    input.roleModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await RoleRepository.InsertRole(input.roleModel);

                if (spResult != null)
                {
                    string RoleID;

                    if (spResult.Success)
                    {
                        RoleID = Convert.ToString(spResult.Data);
                        if (!string.IsNullOrEmpty(RoleID))
                        {
                            result.Success = true;
                            result.Message = Constants.RoleMessage.RoleInsertSuccess;
                            result.Data = RoleID;

                            input.roleModel.RoleID = RoleID;
                            List<RoleRightModel> lstRoleRight = new List<RoleRightModel>();
                            input.groupRights.ForEach((ele) =>
                            {
                                ele.rightList.ForEach((mainRights) =>
                                {
                                    RoleRightModel model = new RoleRightModel();

                                    model.RoleID = input.roleModel.RoleID;
                                    model.CompanyID = input.roleModel.CompanyID;
                                    model.IsCreate = mainRights.IsCreate;
                                    model.IsUpdate = mainRights.IsUpdate;
                                    model.IsDelete = mainRights.IsDelete;
                                    model.IsExport = mainRights.IsExport;
                                    model.IsView = mainRights.IsView;
                                    model.RightID = mainRights.RightID;
                                    model.UpdatedOn = Utilities.GetUTCDateTime();
                                    model.UpdatedBy = input.roleModel.CreatedBy;
                                    lstRoleRight.Add(model);
                                });
                            });

                            var spResultRoleRight = await RoleRightsRepository.InsertRoleRights(lstRoleRight);

                            if (spResultRoleRight != null)
                            {
                                if (!spResultRoleRight.Success)
                                {
                                    result.Message = spResult.Message;
                                    result.Success = false;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRoleRights > InsertRoleRights", spResult.Message));
                                }
                            }
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRoleWithRights", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRoleWithRights", ex.Message));
                result.Success = false;
                result.Message = ex.Message;
                return Ok(result);
            }
        }

        #endregion

        #region Role Insert With Detail

        [Authorize]
        [HttpPost]
        [Route("UpdateRoleWithRights")]
        [RoleCheck(MenuName = Constants.MenuName.RoleSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateRoleWithRights([FromForm]RoleViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.roleModel.RoleID))
                {
                    result.Message = Constants.RoleMessage.RoleIDRequired;
                    return Ok(result);
                }

                if (string.IsNullOrEmpty(input.roleModel.CreatedBy))
                {
                    input.roleModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.roleModel.CompanyID))
                {
                    input.roleModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.roleModel.UpdatedBy))
                {
                    input.roleModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                var spResult = await RoleRepository.UpdateRole(input.roleModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Message = Constants.RoleMessage.RoleUpdateSuccess;
                        result.Data = input.roleModel.RoleID;

                        List<RoleRightModel> lstRoleRight = new List<RoleRightModel>();
                        input.groupRights.ForEach((ele) =>
                        {
                            ele.rightList.ForEach((mainRights) =>
                            {
                                RoleRightModel model = new RoleRightModel();

                                model.RoleID = input.roleModel.RoleID;
                                model.RoleRightID = mainRights.RoleRightID;
                                model.RightID = mainRights.RightID;
                                model.CompanyID = input.roleModel.CompanyID;
                                model.IsCreate = mainRights.IsCreate;
                                model.IsUpdate = mainRights.IsUpdate;
                                model.IsDelete = mainRights.IsDelete;
                                model.IsExport = mainRights.IsExport;
                                model.IsView = mainRights.IsView;
                                model.UpdatedOn = Utilities.GetUTCDateTime();
                                model.UpdatedBy = input.roleModel.CreatedBy;
                                lstRoleRight.Add(model);
                            });
                        });

                        /// insert new role 
                        var roleRightForInsert = lstRoleRight.Where(c => string.IsNullOrEmpty(c.RoleRightID)).ToList();

                        if (roleRightForInsert.Count > 0)
                        {
                            var spResultInsertRoleRight = await RoleRightsRepository.InsertRoleRights(roleRightForInsert);

                            if (spResultInsertRoleRight != null)
                            {
                                if (!spResultInsertRoleRight.Success)
                                {
                                    result.Message = spResultInsertRoleRight.Message;
                                    result.Success = false;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRoleWithRights > InsertRoleRights", spResult.Message));
                                }
                            }
                        }
                        if (result.Success)
                        {
                            /// update new role 
                            var roleRightForUpdate = lstRoleRight.Where(c => !string.IsNullOrEmpty(c.RoleRightID)).ToList();

                            var spResultUpdateRoleRight = await RoleRightsRepository.UpdateRoleRights(roleRightForUpdate);

                            if (spResultUpdateRoleRight != null)
                            {
                                if (!spResultUpdateRoleRight.Success)
                                {
                                    result.Message = spResultUpdateRoleRight.Message;
                                    result.Success = false;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRoleRights", spResult.Message));
                                }
                            }
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRoleWithRights", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRoleWithRights", ex.Message));
                result.Success = false;
                result.Message = ex.Message;
                return Ok(result);
            }
        }

        #endregion

        #region Role List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetRoleListDDL")]
        public async Task<ActionResult<ApiResult>> GetRoleListDDL(SearchRoleVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            try
            {
                var spResult = await RoleRepository.GetRoleList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoleList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoleList", ex.Message));
                return Ok(result);
            }
        }
        #endregion

    }
}
