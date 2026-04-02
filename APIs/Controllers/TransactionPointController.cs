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
    [Route("api/v1/TransactionPoint")]
    [ApiController]
    public class TransactionPointController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public TransactionPointController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region TransactionPoint List 

        [Authorize]
        [HttpPost]
        [Route("GetTransactionPointList")]
        [RoleCheck(MenuName = Constants.MenuName.LocationSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetTransactionPointList(SearchTransactionpointVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await TransactionPointRepository.GetTransactionPointList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<TransactionPointsModel>() : spResult.Data as List<TransactionPointsModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionPointList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionPointList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region TransactionPoint Insert

        [Authorize]
        [HttpPost]
        [Route("InsertTransactionPoint")]
        [RoleCheck(MenuName = Constants.MenuName.LocationSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertTransactionPoint([FromForm] TransactionPointsModel input)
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

                var spResult = await TransactionPointRepository.InsertTransactionPoint(input);

                if (spResult != null)
                {
                    string TransactionPointID;

                    if (spResult.Success)
                    {
                        TransactionPointID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(TransactionPointID))
                        {
                            input.TransactionPointID = TransactionPointID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertTransactionPoint", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertTransactionPoint", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region TransactionPoint Update

        [Authorize]
        [HttpPost]
        [Route("UpdateTransactionPoint")]
        [RoleCheck(MenuName = Constants.MenuName.LocationSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateTransactionPoint([FromForm] TransactionPointsModel inputModel)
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

                var spResult = await TransactionPointRepository.UpdateTransactionPoint(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.TransactionPointID))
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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateTransactionPoint", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateTransactionPoint", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region TransactionPoint Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteTransactionPoint")]
        [RoleCheck(MenuName = Constants.MenuName.LocationSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteTransactionPoint(String TransactionPointId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await TransactionPointRepository.DeleteTransactionPoint(TransactionPointId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteTransactionPoint", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteTransactionPoint", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Get TransactionPoint By Id 

        [Authorize]
        [HttpPost]
        [Route("GetTransactionPointByID")]
        public async Task<ActionResult<ApiResult>> GetTransactionPointByID(SearchTransactionpointVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await TransactionPointRepository.GetTransactionPointByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new TransactionpointViewModel() : spResult.Data as TransactionpointViewModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionPointByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionPointByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
        #region TransactionPoint List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetTransactionPointListDDL")]
        public async Task<ActionResult<ApiResult>> GetTransactionPointListDDL(SearchTransactionpointVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await TransactionPointRepository.GetTransactionPointList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<TransactionPointsModel>() : spResult.Data as List<TransactionPointsModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionPointList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetTransactionPointList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
    }
}