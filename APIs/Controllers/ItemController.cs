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
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using DBconnection.Logger;
using APIs.Helpers;
using APIs.Services;
using Microsoft.Extensions.Options;
using System.Drawing;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Item")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly ItemCategoryController _itemCategoryController;
        private readonly ItemTaxJoinController _itemTaxJoinController;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;

        public ItemController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, ItemCategoryController itemCategoryController, ItemTaxJoinController itemTaxJoinController, ILoggerManager logger,
            IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration,
            IAmazonS3Service amazonS3Service)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _itemCategoryController = itemCategoryController;
            _itemTaxJoinController = itemTaxJoinController;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;
        }

        #region Item List 

        [HttpPost]
        [Route("GetItemList")]
        [RoleCheck(MenuName = Constants.MenuName.ItemSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetItemList(SearchItemVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await ItemRepository.GetItemList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetItemList", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetItemList", ex.Message));
            }
            return Ok(result);
        }
        #endregion

        #region Item Insert Detail


        [HttpPost]
        [Route("InsertItemDetail")]
        [RoleCheck(MenuName = Constants.MenuName.ItemSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertItemDetail([FromForm] ItemViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                string apiURLPath = Convert.ToString(Request.Path.Value);

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.itemModel.CreatedBy))
                {
                    input.itemModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.itemModel.CompanyID))
                {
                    input.itemModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.itemModel.PropertyID))
                {
                    input.itemModel.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                if (input.itemModel.ThumbnailImageModel != null)
                {
                    if (input.itemModel.ThumbnailImageModel.ThumbnailImage != null)
                    {
                        input.itemModel.Thumbnail = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input.itemModel.ThumbnailImageModel.ThumbnailImage.ContentDisposition).FileName.Trim('"'));
                    }
                }

                StringBuilder errorMessage = new StringBuilder();
                if (input.itemCategoryList != null)
                {
                    if (input.itemCategoryList.Count == 0)
                    {
                        errorMessage.Append($"Item Category Is Reqired Document No <br/><br/>");
                    }
                }
                else
                {
                    errorMessage.Append($"Item Category Is Reqired Document No <br/><br/>");
                }

                if (errorMessage.Length > 0)
                {
                    result.Success = false;
                    result.Message = Convert.ToString(errorMessage);
                    return Ok(result);
                }

                var spResult = await ItemRepository.InsertItem(input.itemModel);

                if (spResult != null)
                {
                    string ItemID;

                    if (spResult.Success)
                    {
                        ItemID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(ItemID))
                        {
                            input.itemModel.ItemID = ItemID;

                            #region Save THumbnail Image

                            if (input.itemModel.ThumbnailImageModel != null)
                            {   
                                if (input.itemModel.ThumbnailImageModel.ThumbnailImage != null)
                                {
                                    var response = _amazonS3Service.UploadDocumentAsync(input.itemModel.ThumbnailImageModel.ThumbnailImage, _documentUploadPathConfiguration.BaseBucket, input.itemModel.CompanyID, input.itemModel.PropertyID, "ITEM", input.itemModel.ItemID, input.itemModel.Thumbnail);
                                    var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(input.itemModel.ThumbnailImageModel.ThumbnailImage, _documentUploadPathConfiguration.BaseBucket, input.itemModel.CompanyID, input.itemModel.PropertyID, "ITEM", input.itemModel.ItemID, input.itemModel.Thumbnail);
                                } 
                            }
                            #endregion Save THumbnail Image 

                            result.Success = true;
                            result.Data = spResult.Data;
                            if (input.itemCategoryList.Count > 0)
                            {
                                for (var i = 0; i < input.itemCategoryList.Count; i++)
                                {
                                    input.itemCategoryList[i].ItemID = input.itemModel.ItemID;
                                    var spResultForItemCategory = (OkObjectResult)_itemCategoryController.InsertItemCategory(input.itemCategoryList[i]).Result.Result;
                                    var spResultItems = spResultForItemCategory.Value as ApiResult;
                                    if (!spResultItems.Success)
                                    {
                                        result.Success = false;
                                        result.Data = spResultItems.Data;
                                        result.Message = spResultItems.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertItemDetail > InsertItemCategory", result.Message));

                                        return Ok(result);
                                    }
                                }
                            }

                            if (input.taxAccountList.Count > 0)
                            {
                                foreach (var item in input.taxAccountList)
                                {
                                    item.ItemID = input.itemModel.ItemID;
                                    item.PropertyID = input.itemModel.PropertyID;
                                    var insertItemTaxOkObjectResult = (OkObjectResult)_itemTaxJoinController.InsertItemTax(item).Result.Result;
                                    var insertItemTaxApiResult = insertItemTaxOkObjectResult.Value as ApiResult;

                                    if (!insertItemTaxApiResult.Success)
                                    {
                                        result.Success = false;
                                        result.Data = insertItemTaxApiResult.Data;
                                        result.Message = insertItemTaxApiResult.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertItemDetail > InsertItemTax", result.Message));

                                        return Ok(result);
                                    }
                                }
                            }

                            result.Message = Constants.ItemMessage.ItemInsertSuccess;
                        }

                        #region Action Log
                        var actionLogResult = ActionLogRepository.InsertActionLogForAll(input.itemModel.CompanyID, input.itemModel.PropertyID, input.itemModel.CreatedBy, input.itemModel.ItemID, clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.ITEM), clsCommon.GetEnumDescription(Enums.OperationTypeTerm.INSERT), "", null, input.itemModel, "mst_item", apiURLPath, "mst_item_Insert", null);
                        #endregion
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertItemDetail", result.Message));
                    }
                }
            }

            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertItemDetail", ex.Message));
            }
            return Ok(result);
        }

        #endregion

        #region Item Insert Detail

        [HttpPost]
        [Route("UpdateItemDetail")]
        [RoleCheck(MenuName = Constants.MenuName.ItemSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateItemDetail([FromForm] ItemViewModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };
            try
            {
                StringBuilder errorMessage = new StringBuilder();

                if (input.itemCategoryList != null)
                {
                    var totalItemCategory = input.itemCategoryList.Where(c => c.IsTempDelete != true).ToList();
                    if (totalItemCategory.Count == 0)
                    {
                        errorMessage.Append($"Item Category Is Reqired Document No <br/><br/>");
                    }
                }
                else
                {
                    errorMessage.Append($"Item Category Is Reqired Document No <br/><br/>");
                }

                if (errorMessage.Length > 0)
                {
                    result.Success = false;
                    result.Message = Convert.ToString(errorMessage);
                    return Ok(result);
                }

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(input.itemModel.UpdatedBy))
                {
                    input.itemModel.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.itemModel.CompanyID))
                {
                    input.itemModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                if (string.IsNullOrEmpty(input.itemModel.PropertyID))
                {
                    input.itemModel.PropertyID = clsCommon.GetPropertyId(userIdentity);
                }

                string oldItemProfilePic = input.itemModel.Thumbnail;

                if (input.itemModel.ThumbnailImageModel != null)
                {
                    if (input.itemModel.ThumbnailImageModel.ThumbnailImage != null)
                    {
                        input.itemModel.Thumbnail = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input.itemModel.ThumbnailImageModel.ThumbnailImage.ContentDisposition).FileName.Trim('"'));
                    }
                }
                var spResult = await ItemRepository.UpdateItem(input.itemModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        #region Save THumbnail Picture

                        if (input.itemModel.ThumbnailImageModel.ThumbnailImage != null)
                        {
                            var response = _amazonS3Service.UploadDocumentAsync(input.itemModel.ThumbnailImageModel.ThumbnailImage, _documentUploadPathConfiguration.BaseBucket, input.itemModel.CompanyID, input.itemModel.PropertyID, "ITEM", input.itemModel.ItemID, input.itemModel.Thumbnail);
                            var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(input.itemModel.ThumbnailImageModel.ThumbnailImage, _documentUploadPathConfiguration.BaseBucket, input.itemModel.CompanyID, input.itemModel.PropertyID, "ITEM", input.itemModel.ItemID, input.itemModel.Thumbnail);
                        }
                        #endregion

                        #region Delete Item Old THumbnail Picture

                        if (!string.IsNullOrEmpty(oldItemProfilePic) && input.itemModel.ThumbnailImageModel.ThumbnailImage != null)
                        {
                            var deleteItemProfile = await _amazonS3Service.DeleteUploadDocumentAsync(_documentUploadPathConfiguration.BaseBucket, input.itemModel.CompanyID ,input.itemModel.PropertyID, "ITEM", input.itemModel.ItemID, oldItemProfilePic, true);
                        }
                        #endregion old image delete and new add image 

                        

                        result.Success = true;
                        result.Data = spResult.Data;

                        #region ItemCategory 
                        if (input.itemCategoryList.Count > 0)
                        {
                            var insertForItemCategory = input.itemCategoryList.Where(c => string.IsNullOrEmpty(c.ItemCategoryID)).ToList();
                            var updateForItemCategory = input.itemCategoryList.Where(c => !string.IsNullOrEmpty(c.ItemCategoryID) && c.IsTempDelete != true).ToList();
                            var deleteForItemCategory = input.itemCategoryList.Where(c => !string.IsNullOrEmpty(c.ItemCategoryID) && c.IsTempDelete == true).ToList();

                            for (var i = 0; i < insertForItemCategory.Count; i++)
                            {
                                insertForItemCategory[i].ItemID = input.itemModel.ItemID;
                                insertForItemCategory[i].PropertyID = input.itemModel.PropertyID;
                                var spResultForInsertItemCategory = _itemCategoryController.InsertItemCategory(insertForItemCategory[i]).Result;
                                if (spResultForInsertItemCategory != null)
                                {
                                    result.Success = false;
                                    result.Data = spResultForInsertItemCategory.Value.Data;
                                    result.Message = spResultForInsertItemCategory.Value.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItemDetail > InsertItemCategory", result.Message));
                                    return Ok(result);
                                }
                            }

                            for (var i = 0; i < updateForItemCategory.Count; i++)
                            {
                                updateForItemCategory[i].PropertyID = input.itemModel.PropertyID;
                                var spResultForUpdateItemCategory = (OkObjectResult)_itemCategoryController.UpdateItemCategory(updateForItemCategory[i]).Result.Result;
                                var spResultUpdateItemCategory = spResultForUpdateItemCategory.Value as ApiResult;
                                if (!spResultUpdateItemCategory.Success)
                                {
                                    result.Success = false;
                                    result.Data = spResultUpdateItemCategory.Data;
                                    result.Message = spResultUpdateItemCategory.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItemDetail > UpdateItemCategory", result.Message));
                                    return Ok(result);
                                }
                            }

                            for (var i = 0; i < deleteForItemCategory.Count; i++)
                            {
                                SearchItemCategoryVM deleteModel = new SearchItemCategoryVM();
                                deleteModel.ItemCategoryID = deleteForItemCategory[i].ItemCategoryID;
                                deleteModel.ItemID = deleteForItemCategory[i].ItemID;
                                deleteModel.CategoryID = deleteForItemCategory[i].CategoryID;

                                var spResultForDeleteItemCategory = (OkObjectResult)_itemCategoryController.DeleteItemCategory(deleteModel).Result.Result;
                                var spResultDeleteItemCategory = spResultForDeleteItemCategory.Value as ApiResult;

                                if (!spResultDeleteItemCategory.Success)
                                {
                                    result.Success = false;
                                    result.Data = spResultDeleteItemCategory.Data;
                                    result.Message = spResultDeleteItemCategory.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItemDetail > DeleteItemCategory", result.Message));
                                    return Ok(result);
                                }
                            }
                        }
                        #endregion

                        #region item tax
                        if (input.taxAccountList.Count > 0)
                        {
                            var forInsertItemTaxData = input.taxAccountList.Where(c => string.IsNullOrEmpty(c.ItemTaxID)).ToList();
                            var forUpdateItemTaxData = input.taxAccountList.Where(c => !string.IsNullOrEmpty(c.ItemTaxID)).ToList();
                            if (forInsertItemTaxData.Count > 0)
                            {
                                foreach (var item in forInsertItemTaxData)
                                {
                                    item.PropertyID = input.itemModel.PropertyID;
                                    item.ItemID = input.itemModel.ItemID;
                                    var insertItemTaxOkObjectResult = (OkObjectResult)_itemTaxJoinController.InsertItemTax(item).Result.Result;
                                    var insertItemTaxApiResult = insertItemTaxOkObjectResult.Value as ApiResult;

                                    if (!insertItemTaxApiResult.Success)
                                    {
                                        result.Success = false;
                                        result.Data = insertItemTaxApiResult.Data;
                                        result.Message = insertItemTaxApiResult.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItemDetail > InsertItemTax", result.Message));
                                        return Ok(result);
                                    }
                                }
                            }
                            if (forUpdateItemTaxData.Count > 0)
                            {
                                foreach (var item in forUpdateItemTaxData)
                                {
                                    item.PropertyID = input.itemModel.PropertyID;
                                    var updateItemTaxOkObjectResult = (OkObjectResult)_itemTaxJoinController.UpdateItemTaxJoin(item).Result.Result;
                                    var updateItemTaxApiResult = updateItemTaxOkObjectResult.Value as ApiResult;

                                    if (!updateItemTaxApiResult.Success)
                                    {
                                        result.Success = false;
                                        result.Data = updateItemTaxApiResult.Data;
                                        result.Message = updateItemTaxApiResult.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItemDetail > UpdateItemTaxJoin", result.Message));
                                        return Ok(result);
                                    }
                                }
                            }

                        }
                        #endregion

                        result.Message = Constants.ItemMessage.ItemUpdateSuccess;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItemDetail > UpdateItem", result.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItemDetail", ex.Message));
            }
            return Ok(result);
        }

        #endregion

        #region Item Update

        [HttpPost]
        [Route("UpdateItem")]
        [RoleCheck(MenuName = Constants.MenuName.ItemSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateItem([FromForm] ItemModel inputModel)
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

                var spResult = await ItemRepository.UpdateItem(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.ItemID))
                        {
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItem", result.Message));

                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateItem", result.Message));
            }

            return Ok(result);
        }

        #endregion

        #region Item Delete

        [HttpGet]
        [Route("DeleteItem")]
        [RoleCheck(MenuName = Constants.MenuName.ItemSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteItem(String ItemId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {
                var spResult = await ItemRepository.DeleteItem(ItemId, updateLog);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.ItemMessage.ItemDeleteSuccess;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteItem", result.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteItem", ex.Message));
            }

            return Ok(result);

        }

        #endregion

        #region Get Item By Id 

        [HttpPost]
        [Route("GetItemByID")]
        public async Task<ActionResult<ApiResult>> GetItemByID(SearchItemVM input)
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

                var spResult = await ItemRepository.GetItemByID(input);

                if (spResult != null)
                {

                    if (spResult.Success)
                    {
                        result.Success = true;
                        var itemResult = spResult.Data as ItemModel;

                        if (!string.IsNullOrWhiteSpace(itemResult.Thumbnail))
                        {
                            itemResult.ThumbnailImagePath = _amazonS3Service.GetDocumentThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, itemResult.CompanyID, itemResult.PropertyID, "ITEM", itemResult.ItemID, itemResult.Thumbnail);
                        }
                        result.Data = itemResult;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetItemByID", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetItemByID", ex.Message));
            }

            return Ok(result);
        }
        #endregion

        #region Item List Dropdown

        [HttpPost]
        [Route("GetItemListDDL")]
        public async Task<ActionResult<ApiResult>> GetItemListDDL(SearchItemVM input)
        {
            var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
            input.CompanyID = clsCommon.GetCompanyId(userIdentity);
            input.PropertyID = clsCommon.GetPropertyId(userIdentity);

            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await ItemRepository.GetItemList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetItemList", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetItemList", ex.Message));
            }
            return Ok(result);
        }
        #endregion




    }
}