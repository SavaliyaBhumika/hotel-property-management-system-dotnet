using Common.Helpers;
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
using DBconnection.Logger;
using APIs.Helpers;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Attribute")]
    [ApiController]
    public class AttributeController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public AttributeController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Attribute List 

        [HttpPost]
        [Route("GetAttributeList")]
        [RoleCheck(MenuName = Constants.MenuName.AminitiesSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetAttributeList(SearchAttributesVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            try
            { 
                var spResult = await AttributesRepository.GetAttributeList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<AttributesModel>() : spResult.Data as List<AttributesModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", ex.Message));
                return Ok(result); 
            }
        }
        #endregion

        #region Attribute Insert

        
        [HttpPost]
        [Route("InsertAttribute")]
        [RoleCheck(MenuName = Constants.MenuName.AminitiesSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertAttribute([FromForm] AttributesModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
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

                var spResult = await AttributesRepository.InsertAttribute(input);

                if (spResult != null)
                {
                    string AttributeID;

                    if (spResult.Success)
                    {
                        AttributeID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(AttributeID))
                        {
                            input.AttributeID = AttributeID;

                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.AttributeMessage.AttributeInsertSuccess;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Attribute Update

         
        [HttpPost]
        [Route("UpdateAttribute")]
        [RoleCheck(MenuName = Constants.MenuName.AminitiesSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateAttribute([FromForm] AttributesModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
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

                var spResult = await AttributesRepository.UpdateAttribute(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.AttributeID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.AttributeMessage.AttributeUpdateSuccess;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateAttribute", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateAttribute", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Attribute Delete

        [HttpGet]
        [Route("DeleteAttribute")]
        [RoleCheck(MenuName = Constants.MenuName.AminitiesSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteAttribute(String AttributeId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
             
            try
            {
                var spResult = await AttributesRepository.DeleteAttribute(AttributeId, updateLog);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.AttributeMessage.AttributeDeleteSuccess;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteAttribute", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteAttribute", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Get Attribute By Id 
         
        [HttpPost]
        [Route("GetAttributeByID")]
        public async Task<ActionResult<ApiResult>> GetAttributeByID(SearchAttributesVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            { 
                var spResult = await AttributesRepository.GetAttributeByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new AttributesModel() : spResult.Data as AttributesModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeByID", spResult.Message));
                    }
                } 
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeByID", ex.Message));
                return Ok(result);
            }
        }
        #endregion
        #region Attribute List Dropdown

        [HttpPost]
        [Route("GetAttributeListDDL")]
        public async Task<ActionResult<ApiResult>> GetAttributeListDDL(SearchAttributesVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };
            try
            {
                var spResult = await AttributesRepository.GetAttributeList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<AttributesModel>() : spResult.Data as List<AttributesModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetAttributeList", ex.Message));
                return Ok(result);
            }
        }
        #endregion
    }
}