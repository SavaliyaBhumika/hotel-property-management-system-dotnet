using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using DBconnection.Logger;
using Microsoft.AspNetCore.Authorization;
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
    [Route("api/v1/LatePaymentPolicy")]
    [ApiController]
    public class LatePaymentPolicyController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public LatePaymentPolicyController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region LatePayment Policy List
        [Authorize]
        [HttpPost]
        [Route("GetLatePaymentPolicyList")]
        [RoleCheck(MenuName = Constants.MenuName.LatePaymentPolicy, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetLatePaymentPolicyList(LatePaymentPolicyVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await LatePaymentPolicyRepository.GetLatePyamentPolicyList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<LatePaymentPolicyModel>() : spResult.Data as List<LatePaymentPolicyModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLatePaymentPolicyList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLatePaymentPolicyList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
        #region LatePayment Policy Insert

        [Authorize]
        [HttpPost]
        [Route("InsertLatePaymentPolicy")]
        [RoleCheck(MenuName = Constants.MenuName.LatePaymentPolicy, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertLatePaymentPolicy([FromForm] LatePaymentPolicyModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.UpdatedBy))
                {
                    input.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await LatePaymentPolicyRepository.InsertLatePaymentPolicy(input);

                if (spResult != null)
                {
                    string LatePaymentID;

                    if (spResult.Success)
                    {
                        LatePaymentID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(LatePaymentID))
                        {
                            input.LatePaymentID = LatePaymentID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertLatePaymentPolicy", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertLatePaymentPolicy", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion
        #region LatePaymentPolicy Update

        [Authorize]
        [HttpPost]
        [Route("UpdateLatePaymentPolicy")]
        [RoleCheck(MenuName = Constants.MenuName.LatePaymentPolicy, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateCancellationPolicy([FromForm] LatePaymentPolicyModel inputModel)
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

                var spResult = await LatePaymentPolicyRepository.UpdateLatePaymentPolicy(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.LatePaymentID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCancellationPolicy", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCancellationPolicy", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region LatePaymentPolicy Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteLatePaymentPolicy")]
        [RoleCheck(MenuName = Constants.MenuName.LatePaymentPolicy, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteLatePaymentPolicy(String LatePaymentID, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await LatePaymentPolicyRepository.DeleteLatePaymentPolicy(LatePaymentID, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteLatePaymentPolicy", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteLatePaymentPolicy", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region LatePayment Policy ByID
        [Authorize]
        [HttpPost]
        [Route("GetLatePaymentPolicyByID")]
        public async Task<ActionResult<ApiResult>> GetLatePaymentPolicyByID(LatePaymentPolicyVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await LatePaymentPolicyRepository.GetLatePyamentPolicyByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new LatePaymentPolicyModel() : spResult.Data as LatePaymentPolicyModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLatePaymentPolicyByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLatePaymentPolicyByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
        #region LatePayment Policy List Dropdown
        [Authorize]
        [HttpPost]
        [Route("GetLatePaymentPolicyListDDL")]
        public async Task<ActionResult<ApiResult>> GetLatePaymentPolicyListDDL(LatePaymentPolicyVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await LatePaymentPolicyRepository.GetLatePyamentPolicyList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<LatePaymentPolicyModel>() : spResult.Data as List<LatePaymentPolicyModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLatePaymentPolicyList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLatePaymentPolicyList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}