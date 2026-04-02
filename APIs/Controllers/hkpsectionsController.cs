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
    [Route("api/v1/hkpsections")]
    [ApiController]
    public class hkpsectionsController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public hkpsectionsController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }


        #region hkpsections List 

        [HttpPost]
        [Route("GethkpsectionsList")]
        [RoleCheck(MenuName = Constants.MenuName.HKPTeam, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GethkpsectionsList(SearchhkpsectionsVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await hkpsectionsRepository.GethkpsectionsList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<hkpsections>() : spResult.Data as List<hkpsections>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDepositList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDepositList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region hkpsections Insert

        [HttpPost]
        [Route("Inserthkpsections")]
        [RoleCheck(MenuName = Constants.MenuName.HKPTeam, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> Inserthkpsections([FromForm] hkpsectionsViewModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.hkpsectionsmodel.CreatedBy))
                {
                    input.hkpsectionsmodel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.hkpsectionsmodel.CompanyID))
                {
                    input.hkpsectionsmodel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(input.hkpsectionsmodel.PropertyID))
                {
                    input.hkpsectionsmodel.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await hkpsectionsRepository.Inserthkpsections(input);

                if (spResult != null)
                {
                    string HKPSectionID;

                    if (spResult.Success)
                    {
                        HKPSectionID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(HKPSectionID))
                        {
                            input.hkpsectionsmodel.HKPSectionID = HKPSectionID;

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "Inserthkpsections", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "Inserthkpsections", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region hkpsections Update

        [HttpPost]
        [Route("Updatehkpsections")]
        [RoleCheck(MenuName = Constants.MenuName.HKPTeam, ModuleName_Term = Constants.ModuleName.Housekeeping, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> Updatehkpsections([FromForm] hkpsectionsViewModel inputModel)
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

                if (string.IsNullOrEmpty(inputModel.hkpsectionsmodel.UpdatedBy))
                {
                    inputModel.hkpsectionsmodel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.hkpsectionsmodel.CompanyID))
                {
                    inputModel.hkpsectionsmodel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (string.IsNullOrEmpty(inputModel.hkpsectionsmodel.PropertyID))
                {
                    inputModel.hkpsectionsmodel.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                var spResult = await hkpsectionsRepository.Updatehkpsections(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.hkpsectionsmodel.HKPSectionID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "Updatehkpsections", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "Updatehkpsections", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region hkpsections Delete

        [HttpGet]
        [Route("Deletehkpsections")]
        
        public async Task<ActionResult<ApiResult>> Deletehkpsections(String HKPSectionID, DateTime UpdateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };


                var spResult = await hkpsectionsRepository.Deletehkpsections(HKPSectionID, UpdateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteFloor", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteFloor", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region hkpsections Get by id 

        [HttpPost]
        [Route("GethkpsectionsGetbyid")]

        public async Task<ActionResult<ApiResult>> GethkpsectionsGetbyid(SearchhkpsectionsVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await hkpsectionsRepository.GethkpsectionsGetbyid(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new hkpsections() : spResult.Data as hkpsections;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GethkpsectionsGetbyid", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GethkpsectionsGetbyid", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region hkpsections List Dropdown


        [HttpPost]
        [Route("GethkpsectionsDropdown")]

        public async Task<ActionResult<ApiResult>> GethkpsectionsDropdown(hkpsectionsDropdownVM input)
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
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);

                var spResult = await hkpsectionsRepository.GethkpsectionsDropdown(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = "hkpsectionsDropdown data fatched successfully!";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GethkpsectionsDropdown", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GethkpsectionsDropdown", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion


        #region hkpsectionsRoom List Dropdown

        [HttpPost]
        [Route("GethkpsectionroommappingDropdown")]

        public async Task<ActionResult<ApiResult>> GethkpsectionroommappingDropdown(hkpsectionroommappingDropdownVM input)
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
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);

                var spResult = await hkpsectionsRepository.GethkpsectionroommappingDropdown(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = "hkpsectionsDropdown data fatched successfully!";
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GethkpsectionsDropdown", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GethkpsectionsDropdown", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
#endregion


    }
}