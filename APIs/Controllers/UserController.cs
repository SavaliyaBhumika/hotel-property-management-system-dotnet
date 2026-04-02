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
    [Authorize]
    [Route("api/v1/User")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public UserController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region User List 

        [Authorize]
        [HttpPost]
        [Route("GetUserList")]
        [RoleCheck(MenuName = Constants.MenuName.UserSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetUserList(SearchUserVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await UserRepository.GetUserList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserList", spResult.Message));
                    }
                }

                return Ok(result);
            }

            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserList", ex.Message));

            }
            return Ok(result);
        }
        #endregion

        #region User Insert
        [Authorize]
        [HttpPost]
        [Route("InsertUser")]
        [RoleCheck(MenuName = Constants.MenuName.UserSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertUser([FromForm] UserModel input)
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
                if (input.Password != input.ConfirmPassword)
                {
                    result.Message = Constants.CommonErrorMessage.ConfirmPasswordNotMatch;
                    return Ok(result);
                }
                input.Password = Utilities.Encrypt(input.Password, Constants.EncryptionKey);

                var spResult = await UserRepository.InsertUser(input);

                if (spResult != null)
                {
                    string userID;

                    if (spResult.Success)
                    {
                        userID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(userID))
                        {
                            input.UserID = userID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertUser", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertUser", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region User Update
        [Authorize]
        [HttpPost]
        [Route("UpdateUser")]
        [RoleCheck(MenuName = Constants.MenuName.UserSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateUser([FromForm] UserModel inputModel)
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

                var spResult = await UserRepository.UpdateUser(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.UserID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateUser", spResult.Message));
                    }
                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateUser", ex.Message));

            }
            return Ok(result);
        }

        #endregion

        #region User Delete
        [Authorize]
        [HttpGet]
        [Route("DeleteUser")]
        [RoleCheck(MenuName = Constants.MenuName.UserSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteUser(String UserId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {
                var spResult = await UserRepository.DeleteUser(UserId, updateLog);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Message = Constants.UserMessage.UserDeleteSuccess;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteUser", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteUser", ex.Message));
            }
            return Ok(result);
        }

        #endregion

        #region Get User By Id 
        [Authorize]
        [HttpPost]
        [Route("GetUserByID")]
        public async Task<ActionResult<ApiResult>> GetUserByID(SearchUserVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            try
            {
                var spResult = await UserRepository.GetUserByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        spResult.Data.Password = Utilities.Decrypt(spResult.Data.Password, Constants.EncryptionKey);
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserByID", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserByID", ex.Message));

            }
            return Ok(result);
        }
        #endregion


        [Authorize]
        [HttpPost]
        [Route("UpdateUserWithRolePropertyDetail")]
        [RoleCheck(MenuName = Constants.MenuName.UserSetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateUserWithRolePropertyDetail([FromForm] UserViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.UserModel.UpdatedBy))
                {
                    input.UserModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.UserModel.CompanyID))
                {
                    input.UserModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (!string.IsNullOrEmpty(input.UserModel.Password))
                {
                    input.UserModel.Password = Utilities.Encrypt(input.UserModel.Password, Constants.EncryptionKey);
                }

                var spResult = await UserRepository.UpdateUser(input.UserModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(input.UserModel.UserID))
                        {
                            var inserUserRoleItems = input.AssignPropertyWithRole.UserRoleList.Where(c => string.IsNullOrEmpty(c.UserRoleID)).ToList();
                            var updateUserRoleItems = input.AssignPropertyWithRole.UserRoleList.Where(c => !string.IsNullOrEmpty(c.UserRoleID) && c.IsDeletedUserRole != true).ToList();
                            var deleteUserRoleItems = input.AssignPropertyWithRole.UserRoleList.Where(c => c.IsDeletedUserRole == true && (!string.IsNullOrEmpty(c.UserRoleID))).ToList();

                            if (deleteUserRoleItems.Count > 0)
                            {
                                var deletedUserRoleSpResult = UserRoleRepository.DeleteUserRoleWithProperty(deleteUserRoleItems).Result;
                                if (!deletedUserRoleSpResult.Success)
                                {
                                    result.Success = false;
                                    result.Data = spResult.Data;
                                    result.Message = deletedUserRoleSpResult.Message;
                                }
                                else
                                {
                                    result.Success = true;
                                    result.Message = Constants.UserRoleMessage.UserRoleDeleteSuccess;
                                    result.Data = spResult.Data;
                                }
                            }

                            if (inserUserRoleItems.Count > 0)
                            {
                                var insertedUserRoleSpResult = UserRoleRepository.InsertUserRoleWithProperty(inserUserRoleItems).Result;
                                if (!insertedUserRoleSpResult.Success)
                                {
                                    result.Success = false;
                                    result.Data = spResult.Data;
                                    result.Message = insertedUserRoleSpResult.Message;
                                }
                                else
                                {
                                    result.Success = true;
                                    result.Message = Constants.UserRoleMessage.UserRoleInsertSuccess;
                                    result.Data = spResult.Data;
                                }
                            }
                            if (updateUserRoleItems.Count > 0)
                            {
                                var updatedUserRoleSpResult = UserRoleRepository.UpdateUserRoleWithProperty(updateUserRoleItems).Result;
                                if (!updatedUserRoleSpResult.Success)
                                {
                                    result.Success = false;
                                    result.Data = spResult.Data;
                                    result.Message = updatedUserRoleSpResult.Message;
                                }
                                else
                                {
                                    result.Success = true;
                                    result.Message = Constants.UserRoleMessage.UserRoleUpdateSuccess;
                                    result.Data = spResult.Data;
                                }
                            }
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateUserWithRolePropertyDetail", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateUserWithRolePropertyDetail", ex.Message));
            }
            return Ok(result);
        }
        #region User List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetUserListDDL")]

        public async Task<ActionResult<ApiResult>> GetUserListDDL(SearchUserVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await UserRepository.GetUserList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserList", spResult.Message));
                    }
                }

                return Ok(result);
            }

            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserList", ex.Message));

            }
            return Ok(result);
        }
        #endregion

        #region User Access Right List

        [Authorize]
        [HttpGet]
        [Route("GetUserAccessRightList")]

        public async Task<ActionResult<ApiResult>> GetUserAccessRightList(string accessRightId)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            var CompanyID = clsCommon.GetCompanyId(userIdentity);
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await UserRepository.GetUserAccessRightList(CompanyID, accessRightId);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserAccessRightList", spResult.Message));
                    }
                }

                return Ok(result);
            }

            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserAccessRightList", ex.Message));

            }
            return Ok(result);
        }
        #endregion

        #region User Access Right Insert

        [Authorize]
        [HttpPost]
        [Route("GetUserAccessRightInsert")]

        public async Task<ActionResult<ApiResult>> GetUserAccessRightInsert(List<UserAccessRightModel> input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var deleteResult = await UserRepository.DeleteUserAccessRight(input[0].UserID, input[0].PropertyID);
                if (deleteResult.Success)
                {
                    for (var i = 0; i < input.Count; i++)
                    {
                        input[i].CompanyID = clsCommon.GetCompanyId(userIdentity);

                        var spResult = await UserRepository.GetUserAccessRightInsert(input[i]);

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
                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserAccessRightList", spResult.Message));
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
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetUserAccessRightList", ex.Message));

            }
            return Ok(result);
        }
        #endregion

        #region User Selected Access Right List

        [Authorize]
        [HttpGet]
        [Route("selectedUserAccessRightList")]

        public async Task<ActionResult<ApiResult>> selectedUserAccessRightList(string accessRightId, string propertyId, string userId)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            var CompanyID = clsCommon.GetCompanyId(userIdentity);
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await UserRepository.selectedUserAccessRightList(CompanyID, accessRightId, propertyId, userId);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "selectedUserAccessRightList", spResult.Message));
                    }
                }

                return Ok(result);
            }

            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "selectedUserAccessRightList", ex.Message));

            }
            return Ok(result);
        }
        #endregion

        #region User Access Ridht Delete
        [Authorize]
        [HttpGet]
        [Route("DeleteUserAccessRight")]
        public async Task<ActionResult<ApiResult>> DeleteUserAccessRight(string UserId,string propertyId)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                var spResult = await UserRepository.DeleteUserAccessRight(UserId, propertyId);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteUserAccessRight", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteUserAccessRight", ex.Message));
            }
            return Ok(result);
        }

        #endregion

    }
}
