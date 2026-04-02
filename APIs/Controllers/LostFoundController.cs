using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/LostFound")]
    [ApiController]
    public class LostFoundController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;

        public LostFoundController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {

            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        [HttpPost]
        [Route("InsertLostFound")]
        [RoleCheck(MenuName = Constants.MenuName.LostFound, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertLostFound([FromForm] LostFoundViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.LostFound.CompanyID))
                {
                    input.LostFound.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.LostFound.PropertyID))
                {
                    input.LostFound.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (!string.IsNullOrEmpty(input.LostFound.WhoLost) && !string.IsNullOrEmpty(input.LostFound.LostContactNo) && !string.IsNullOrEmpty(input.LostFound.WhereLost)) {
                    input.LostFound.Type_Term = "Lost";
                }
                else if (!string.IsNullOrEmpty(input.LostFound.WhoFound) && !string.IsNullOrEmpty(input.LostFound.FoundContactNo) && !string.IsNullOrEmpty(input.LostFound.WhereFound))
                {
                    input.LostFound.Type_Term = "Found";
                }

                var spResult = await LostFoundRepository.InsertLostFound(input, clsCommon.GetLogInUserId(userIdentity));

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertLostFound", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertLostFound", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("UpdateLostFound")]
        [RoleCheck(MenuName = Constants.MenuName.LostFound, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateLostFound([FromForm] LostFoundViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordUpdate
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.LostFound.CompanyID))
                {
                    input.LostFound.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.LostFound.PropertyID))
                {
                    input.LostFound.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (!string.IsNullOrEmpty(input.LostFound.WhoLost) && !string.IsNullOrEmpty(input.LostFound.LostContactNo) && !string.IsNullOrEmpty(input.LostFound.WhereLost))
                {
                    input.LostFound.Type_Term = "Lost";
                }
                else if (!string.IsNullOrEmpty(input.LostFound.WhoFound) && !string.IsNullOrEmpty(input.LostFound.FoundContactNo) && !string.IsNullOrEmpty(input.LostFound.WhereFound))
                {
                    input.LostFound.Type_Term = "Found";
                }

                input.LostFound.IsActive = true;

                var spResult = await LostFoundRepository.UpdateLostFound(input, clsCommon.GetLogInUserId(userIdentity));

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateLostFound", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateLostFound", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpGet]
        [Route("DeleteLostFound")]
        public async Task<ActionResult<ApiResult>> DeleteLostFound(String lostFoundID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await LostFoundRepository.DeleteLostFound(lostFoundID);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteLostFound", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteLostFound", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]
        [Route("GetLostFoundDetailsByID")]
        public async Task<ActionResult<ApiResult>> GetLostFoundDetailsByID(SearchLostFoundVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                if (string.IsNullOrEmpty(input.CompanyID))
                {
                    input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.PropertyID))
                {
                    input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await LostFoundRepository.GetLostFoundDetailsByID(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLostFoundDetailsByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLostFoundDetailsByID", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        [HttpPost]        [Route("GetLostFoundList")]
        [RoleCheck(MenuName = Constants.MenuName.LostFound, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetLostFoundList()        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            SearchLostFoundVM input = new SearchLostFoundVM();
            input.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
            input.PageNum = (int.Parse(Request.Form["start"].FirstOrDefault()) / input.PageSize + 1);
            input.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            input.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var draw = Request.Form["draw"].FirstOrDefault();

            if (Request.Form["ItemType_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["ItemType_Term"].FirstOrDefault()))
                {
                    input.ItemType_Term = Request.Form["ItemType_Term"].FirstOrDefault();
                }
            }
            if (Request.Form["Status_Term"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["Status_Term"].FirstOrDefault()))
                {
                    input.Status_Term = Request.Form["Status_Term"].FirstOrDefault();
                }
            }

            if (Request.Form["ReportedOn"].FirstOrDefault() != null)
            {
                if (!string.IsNullOrEmpty(Request.Form["ReportedOn"].FirstOrDefault()))
                {
                    input.ReportedOn = Convert.ToDateTime(Request.Form["ReportedOn"].FirstOrDefault());
                }
            }

            input.ItemName = string.IsNullOrEmpty(Request.Form["ItemName"].FirstOrDefault()) ? null : Request.Form["ItemName"].FirstOrDefault();
            input.ColorOfItem_Term = string.IsNullOrEmpty(Request.Form["ColorOfItem_Term"].FirstOrDefault()) ? null : Request.Form["ColorOfItem_Term"].FirstOrDefault();
            input.WhereLost = string.IsNullOrEmpty(Request.Form["WhereLost"].FirstOrDefault()) ? null : Request.Form["WhereLost"].FirstOrDefault();
            input.WhereFound = string.IsNullOrEmpty(Request.Form["WhereFound"].FirstOrDefault()) ? null : Request.Form["WhereFound"].FirstOrDefault();

            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };


                var spResult = await LostFoundRepository.GetLostFoundList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLostFoundList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetLostFoundList", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
    }
}