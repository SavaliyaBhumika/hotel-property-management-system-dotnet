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
    [Route("api/v1/Category")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private ILoggerManager _logger;
        public CategoryController(IHttpContextAccessor httpContextAccessor, ILoggerManager logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        #region Category List 

        [Authorize]
        [HttpPost]
        [Route("GetCategoryList")]
        [RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetCategoryList(SearchCategoryVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await CategoryRepository.GetCategoryList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data =  spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCategoryList", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCategoryList", result.Message));
            }

            return Ok(result);
        }
        #endregion

        #region Category Insert

        [Authorize]
        [HttpPost]
        [Route("InsertCategory")]
        [RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertCategory([FromForm] CategoryViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CategoryMessage.CategoryInsertSuccess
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

                var locationlist = new List<TransactionPointsModel>();
                locationlist = input.Location.Where(c => c.IsCheckedLocation == true).ToList();

                var spResult = await CategoryRepository.InsertCategory(input);

                if (spResult != null)
                {
                    string CategoryID;

                    if (spResult.Success)
                    {
                        CategoryID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(CategoryID))
                        {
                            input.CategoryID = CategoryID;

                            for (var i = 0; i < locationlist.Count; i++)
                            {
                                var categoryLocation = new CategoryLocationModel();
                                categoryLocation.CompanyID = input.CompanyID;
                                categoryLocation.CategoryID = input.CategoryID;
                                categoryLocation.PropertyID = input.PropertyID;
                                categoryLocation.TransactionPointID = locationlist[i].TransactionPointID;
                                categoryLocation.Location_Term = locationlist[i].TransactionPointName;

                                var clresult = await CategoryLocationRepository.InsertCategoryLocation(categoryLocation);

                                if (clresult != null)
                                {
                                    if (clresult.Success)
                                    {
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Data = clresult.Message;
                                    }
                                }
                            }
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertCategory", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertCategory", result.Message));
            }
            return Ok(result);

        }

        #endregion

        #region Category Update

        [Authorize]
        [HttpPost]
        [Route("UpdateCategory")]
        [RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateCategory([FromForm] CategoryViewModel inputModel)
        { 
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CategoryMessage.CategoryUpdateSuccess
            };
            try
            { 
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.UpdatedBy))
                {
                    inputModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.CompanyID))
                {
                    inputModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var locationlist = new List<TransactionPointsModel>();
                locationlist = inputModel.Location.Where(c => c.IsCheckedLocation == true).ToList();

                var spResult = await CategoryRepository.UpdateCategory(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.CategoryID))
                        {
                            var searchLocation = new SearchCategoryLocationVM();
                            searchLocation.CategoryID = inputModel.CategoryID;

                            var cldresult = await CategoryLocationRepository.DeleteCategoryLocation(searchLocation);

                            for (var i = 0; i < locationlist.Count; i++)
                            {
                                var categoryLocation = new CategoryLocationModel();
                                categoryLocation.CategoryID = inputModel.CategoryID;
                                categoryLocation.CompanyID = inputModel.CompanyID;
                                categoryLocation.PropertyID = inputModel.PropertyID;
                                categoryLocation.TransactionPointID = locationlist[i].TransactionPointID;
                                categoryLocation.Location_Term = locationlist[i].TransactionPointName;

                                var clresult = await CategoryLocationRepository.InsertCategoryLocation(categoryLocation);

                                if (clresult != null)
                                {
                                    if (clresult.Success)
                                    {
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Data = clresult.Message;
                                    }
                                }
                            }
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCategory", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCategory", ex.Message));
            }

            return Ok(result);
        }

        #endregion

        #region Category Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteCategory")]
        [RoleCheck(MenuName = Constants.MenuName.ItemCategorySetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteCategory(String CategoryId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CategoryMessage.CategoryDeleteSuccess
                };


                var spResult = await CategoryRepository.DeleteCategory(CategoryId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteCategory", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteCategory", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Category By Id 

        [Authorize]
        [HttpPost]
        [Route("GetCategoryByID")]
        public async Task<ActionResult<ApiResult>> GetCategoryByID(SearchCategoryVM input)
        {
            try
            {
                var response = new CategoryViewModel();
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await CategoryRepository.GetCategoryByID(input);

                var locationModel = new SearchCategoryLocationVM();
                locationModel.CompanyID = input.CompanyID;
                locationModel.PropertyID = input.PropertyID;
                locationModel.CategoryID = input.CategoryID;
                locationModel.PageNum = 1;
                locationModel.PageSize = 100;

                var spResult1 = await CategoryLocationRepository.GetCategoryLocationList(locationModel);
                response = spResult.Data as CategoryViewModel;
                response.locationCategory = spResult1.Data as List<CategoryLocationModel>;

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = response;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCategoryByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCategoryByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion
        #region Category List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetCategoryListDDL")]
        public async Task<ActionResult<ApiResult>> GetCategoryListDDL(SearchCategoryVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await CategoryRepository.GetCategoryList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCategoryList", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCategoryList", result.Message));
            }

            return Ok(result);
        }
        #endregion
    }
}