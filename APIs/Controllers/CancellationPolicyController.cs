using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DBconnection.Logger;
using System.Security.Claims;
using APIs.Helpers;

namespace APIs.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CancellationPolicyController : ControllerBase
    {
        private ILoggerManager _logger;
        public CancellationPolicyController(ILoggerManager logger)
        {
            _logger = logger;
        }

        [HttpPost]
        [Route("GetCancellationPolicyList")]
        [RoleCheck(MenuName = Constants.MenuName.CancellationPolicy, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetCancellationPolicyList(SearchCancellationPolicyVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await CancellationPolicyRepository.GetCancellationPolicyList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<CancellationPolicyModel>() : spResult.Data as List<CancellationPolicyModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCancellationPolicyList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCancellationPolicyList", ex.Message));
                return Ok(result);
            }

        }



        #region Cancellation Policy Insert


        [HttpPost]
        [Route("InsertCancellationPolicy")]
        [RoleCheck(MenuName = Constants.MenuName.CancellationPolicy, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertCancellationPolicy([FromForm] CancellationPolicyModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CancellationPolicyMessage.CancellationPolicyInsertSuccess
            };

            try
            {
                var userIdentity = HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.UpdatedBy))
                {
                    input.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await CancellationPolicyRepository.InsertCancellationPolicy(input);

                if (spResult != null)
                {
                    string CancellationPolicyID;

                    if (spResult.Success)
                    {
                        CancellationPolicyID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(CancellationPolicyID))
                        {
                            input.CancellationPolicyID = CancellationPolicyID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertCancellationPolicy", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertCancellationPolicy", ex.Message));
                return Ok(result);
            }
        }

        #endregion
        #region CancellationPolicy Update

        [HttpPost]
        [Route("UpdateCancellationPolicy")]
        [RoleCheck(MenuName = Constants.MenuName.CancellationPolicy, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateCancellationPolicy([FromForm] CancellationPolicyModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CancellationPolicyMessage.CancellationPolicyUpdateSuccess
            };
            try
            {
                var userIdentity = HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.UpdatedBy))
                {
                    inputModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await CancellationPolicyRepository.UpdateCancellationPolicy(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.CancellationPolicyID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCancellationPolicy", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCancellationPolicy", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region CancellationPolicy Delete


        [HttpGet]
        [Route("DeleteCancellationPolicy")]
        [RoleCheck(MenuName = Constants.MenuName.CancellationPolicy, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteCancellationPolicy(String CancellationPolicyID, DateTime updateLog)
        {
    var result = new ApiResult
    {
        Success = false,
        Message = Constants.CancellationPolicyMessage.CancellationPolicyDeleteSuccess
            };

            try
            {
                var spResult = await CancellationPolicyRepository.DeleteCancellationPolicy(CancellationPolicyID, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteCancellationPolicy", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteCancellationPolicy", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Cancellation Policy By ID


        [HttpPost]
        [Route("GetCancellationPolicyByID")]
        public async Task<ActionResult<ApiResult>> GetCancellationPolicyByID(SearchCancellationPolicyVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await CancellationPolicyRepository.GetCancellationPolicyByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new CancellationPolicyModel() : spResult.Data as CancellationPolicyModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCancellationPolicyByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCancellationPolicyByID", ex.Message));
                return Ok(result);
            }
        }
        #endregion

        [HttpPost]
        [Route("GetCancellationPolicyListDDL")]
        public async Task<ActionResult<ApiResult>> GetCancellationPolicyListDDL(SearchCancellationPolicyVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await CancellationPolicyRepository.GetCancellationPolicyList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<CancellationPolicyModel>() : spResult.Data as List<CancellationPolicyModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCancellationPolicyList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCancellationPolicyList", ex.Message));
                return Ok(result);
            }

        }
    }
}