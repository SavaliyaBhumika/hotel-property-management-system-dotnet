using Common.Helpers;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Logger;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Helpers;
using APIs.Services;
using Microsoft.Extensions.Options;

namespace APIs.Controllers
{
    [Route("api/v1/RoomType")]
    [ApiController]
    public class RoomTypeController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private DocumentController _documentController;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;

        public RoomTypeController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, DocumentController documentController, ILoggerManager logger, IAmazonS3Service amazonS3Service, IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _documentController = documentController;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;
        }

        #region RoomType List 

        [Authorize]
        [HttpPost]
        [Route("GetRoomTypeList")]
        [RoleCheck(MenuName = Constants.MenuName.RoomTypeSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetRoomTypeList(SearchRoomTypeModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RoomTypesRepository.GetRoomTypesList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<RoomTypesModel>() : spResult.Data as List<RoomTypesModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomTypeList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomTypeList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        #region RoomType Insert

        [Authorize]
        [HttpPost]
        [Route("InsertRoomType")]
        [RoleCheck(MenuName = Constants.MenuName.RoomTypeSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertRoomType([FromForm] RoomTypeViewModel input)
        {
            try
            {
                var file = HttpContext.Request.Form.Files;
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

                if (input.roomTypeImageModel != null)
                    if (input.roomTypeImageModel.ThumbnailImage != null)
                    {
                        {
                            input.Thumbnail = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input.roomTypeImageModel.ThumbnailImage.ContentDisposition).FileName.Trim('"'));
                        }
                    }
                var depositList = new List<DepositModel>();
                depositList = input.Deposit.Where(c => c.IsDepositChecked == true).ToList();
                var spResult = await RoomTypesRepository.InsertRoomTypes(input);

                if (spResult != null)
                {
                    string RoomTypeID;

                    if (spResult.Success)
                    {
                        RoomTypeID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(RoomTypeID))
                        {
                            input.RoomTypeID = RoomTypeID;
                            #region Save THumbnail Image

                            if (input.roomTypeImageModel != null)
                            {
                                if (input.roomTypeImageModel.ThumbnailImage != null)
                                {
                                    var response = _amazonS3Service.UploadDocumentAsync(input.roomTypeImageModel.ThumbnailImage, _documentUploadPathConfiguration.BaseBucket, input.CompanyID, input.PropertyID, "ROOMTYPE", input.RoomTypeID, input.Thumbnail);
                                    var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(input.roomTypeImageModel.ThumbnailImage, _documentUploadPathConfiguration.BaseBucket, input.CompanyID, input.PropertyID, "ROOMTYPE", input.RoomTypeID, input.Thumbnail);
                                }
                            }
                            #endregion Save THumbnail Image 

                            for (var i = 0; i < depositList.Count; i++)
                            {
                                var roomTypeDeposit = new RoomTypeDepositModel();
                                roomTypeDeposit.CompanyID = input.CompanyID;
                                roomTypeDeposit.PropertyID = input.PropertyID;
                                roomTypeDeposit.RoomTypeID = input.RoomTypeID;
                                roomTypeDeposit.DepositID = input.Deposit[i].DepositID;
                                roomTypeDeposit.DepositAmt = input.Deposit[i].DepositAmount;
                                roomTypeDeposit.IsDepositAmtFlat = input.Deposit[i].IsDepositFlat;
                                roomTypeDeposit.UpdatedBy = input.CreatedBy;

                                var wfresult = await RoomTypeDepositRepository.InsertRoomTypeDeposit(roomTypeDeposit);

                                if (wfresult != null)
                                {
                                    if (wfresult.Success)
                                    {
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Data = wfresult.Message;
                                    }
                                }
                            }
                            //GenerateDocument(file, input);
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRoomType", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertRoomType", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region RoomType Update

        [Authorize]
        [HttpPost]
        [Route("UpdateRoomType")]
        [RoleCheck(MenuName = Constants.MenuName.RoomTypeSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateRoomType([FromForm] RoomTypeViewModel inputModel)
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

                var depositList = new List<DepositModel>();
                depositList = inputModel.Deposit.Where(c => c.IsDepositChecked == true).ToList();

                string oldItemProfilePic = inputModel.Thumbnail;

                if (inputModel.roomTypeImageModel != null)
                {
                    if (inputModel.roomTypeImageModel.ThumbnailImage != null)
                    {
                        inputModel.Thumbnail = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(inputModel.roomTypeImageModel.ThumbnailImage.ContentDisposition).FileName.Trim('"'));
                    }
                }

                var spResult = await RoomTypesRepository.UpdateRoomTypes(inputModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        #region Save THumbnail Picture

                        if (inputModel.roomTypeImageModel.ThumbnailImage != null)
                        {
                            var response = _amazonS3Service.UploadDocumentAsync(inputModel.roomTypeImageModel.ThumbnailImage, _documentUploadPathConfiguration.BaseBucket, inputModel.CompanyID, inputModel.PropertyID, "ROOMTYPE", inputModel.RoomTypeID, inputModel.Thumbnail);
                            var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(inputModel.roomTypeImageModel.ThumbnailImage, _documentUploadPathConfiguration.BaseBucket, inputModel.CompanyID, inputModel.PropertyID, "ROOMTYPE", inputModel.RoomTypeID, inputModel.Thumbnail);
                        }
                        #endregion

                        #region Delete Item Old THumbnail Picture

                        if (!string.IsNullOrEmpty(oldItemProfilePic) && inputModel.roomTypeImageModel.ThumbnailImage != null)
                        {
                            var deleteItemProfile = await _amazonS3Service.DeleteUploadDocumentAsync(_documentUploadPathConfiguration.BaseBucket, inputModel.CompanyID, inputModel.PropertyID, "ROOMTYPE", inputModel.RoomTypeID, oldItemProfilePic, true);
                        }
                        #endregion old image delete and new add image 

                        if (!string.IsNullOrEmpty(inputModel.RoomTypeID))
                        {

                            var wfdresult = await RoomTypeDepositRepository.DeleteRoomTypeDeposit(inputModel.RoomTypeID, null);

                            for (var i = 0; i < depositList.Count; i++)
                            {
                                var roomTypeDeposit = new RoomTypeDepositModel();
                                roomTypeDeposit.CompanyID = inputModel.CompanyID;
                                roomTypeDeposit.PropertyID = inputModel.PropertyID;
                                roomTypeDeposit.RoomTypeID = inputModel.RoomTypeID;
                                roomTypeDeposit.DepositID = depositList[i].DepositID;
                                roomTypeDeposit.DepositAmt = depositList[i].DepositAmount;
                                roomTypeDeposit.IsDepositAmtFlat = depositList[i].IsDepositFlat;
                                roomTypeDeposit.UpdatedBy = inputModel.UpdatedBy;


                                var wfresult = await RoomTypeDepositRepository.InsertRoomTypeDeposit(roomTypeDeposit);

                                if (wfresult != null)
                                {
                                    if (wfresult.Success)
                                    {
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.Success = false;
                                        result.Data = wfresult.Message;
                                    }
                                }
                            }
                            //GenerateDocument(file, input);
                            //if (inputModel.roomTypeImageModel != null && inputModel.roomTypeImageModel.ThumbnailImage != null)
                            //{
                            //    inputModel.Thumbnail = SavePropertyImageWithThumbnail(inputModel.roomTypeImageModel.ThumbnailImage, inputModel.CompanyID, inputModel.Thumbnail, inputModel.RoomTypeID, 220, 110);
                            //}
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRoomType", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateRoomType", ex.Message));
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region RoomType Delete

        [Authorize]
        [HttpGet]
        [Route("DeleteRoomType")]
        [RoleCheck(MenuName = Constants.MenuName.RoomTypeSetUp, ModuleName_Term = Constants.ModuleName.PropertyAdmin, ActionType = Constants.ActionType.Delete)]
        public async Task<ActionResult<ApiResult>> DeleteRoomType(string RoomTypeId, DateTime updateLog)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                var spResult = await RoomTypesRepository.DeleteRoomTypes(RoomTypeId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteRoomType", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteRoomType", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Get RoomType By Id 

        [Authorize]
        [HttpPost]
        [Route("GetRoomTypeByID")]
        public async Task<ActionResult<ApiResult>> GetRoomTypeByID(SearchRoomTypeModel input)
        {
            try
            {
                var response = new RoomTypeViewModel();
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var spResult = await RoomTypesRepository.GetRoomTypeByID(input);

                var roomTypeDeposit = new RoomTypeDepositVM();
                roomTypeDeposit.CompanyID = input.CompanyID;
                roomTypeDeposit.PropertyID = input.PropertyID;
                roomTypeDeposit.RoomTypeID = input.RoomTypeID;
                roomTypeDeposit.PageNum = 1;
                roomTypeDeposit.PageSize = 100;

                var spResult1 = await RoomTypeDepositRepository.GetRoomTypeDepositList(roomTypeDeposit);
                response = spResult.Data as RoomTypeViewModel;
                response.DepositList = spResult1.Data as List<RoomTypeDepositModel>;

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;

                        var itemResult = spResult.Data == null ? new RoomTypeViewModel() : spResult.Data as RoomTypeViewModel;

                        if (!string.IsNullOrWhiteSpace(itemResult.Thumbnail))
                        {
                            itemResult.ThumbnailImagePath = _amazonS3Service.GetDocumentThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, itemResult.CompanyID, itemResult.PropertyID, "ROOMTYPE", itemResult.RoomTypeID, itemResult.Thumbnail);
                        }
                        result.Data = itemResult;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomTypeByID", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomTypeByID", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        //#region Private Methods

        private string GenerateDocument(IFormFileCollection file, RoomTypeViewModel input)
        {
            string sucess = "";
            List<DocumentModel> document = new List<DocumentModel>();
            DocumentFileModel documentFile = new DocumentFileModel();
            for (var i = 0; i < file.Count; i++)
            {
                document[i].CompanyID = input.CompanyID;
                document[i].AssociattionID = input.RoomTypeID;
                documentFile.DocumentFile = file[i];
                document[i].DocumentFileObj = documentFile;
            }
            var spResultUpdateDocument = _documentController.InsertDocument(document).Result.Value as ApiResult;

            return sucess;
        }

        private string SavePropertyImageWithThumbnail(IFormFile file, string companyID, string fileName, string roomTypeID, int width = 0, int height = 0)
        {
            string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot

            var folderName = Path.Combine("Upload", "Company", companyID, "RoomType", roomTypeID);

            var pathToSave = Path.Combine(webRootPath, folderName);

            if (file.Length > 0)
            {
                if (!Directory.Exists(pathToSave))
                {
                    Directory.CreateDirectory(pathToSave);
                }

                var fullPath = Path.Combine(pathToSave, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);

                    #region Create Thumbnail

                    if (width > 0 && height > 0)
                    {
                        var thumbFolderName = Path.Combine("Upload", "Company", Convert.ToString(companyID), "RoomType", roomTypeID, "thumb");

                        var thumbFolderPathToSave = Path.Combine(webRootPath, thumbFolderName);

                        if (!Directory.Exists(thumbFolderPathToSave))
                        {
                            Directory.CreateDirectory(thumbFolderPathToSave);
                        }

                        var thumbImageFullPath = Path.Combine(thumbFolderPathToSave, fileName);

                        //Generate Thumb Image
                        clsCommon.GenerateThumbImage(width, height, stream, thumbImageFullPath);
                    }

                    #endregion Create Thumbnail
                }
            }


            return fileName;
        }

        //#endregion
        #region RoomType List Dropdown

        [Authorize]
        [HttpPost]
        [Route("GetRoomTypeListDDL")]
        public async Task<ActionResult<ApiResult>> GetRoomTypeListDDL(SearchRoomTypeModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);


                var spResult = await RoomTypesRepository.GetRoomTypesList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<RoomTypesModel>() : spResult.Data as List<RoomTypesModel>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomTypeList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomTypeList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
        #endregion

        [Authorize]
        [HttpPost]
        [Route("GetRoomTypeDepositList")]
        public async Task<ActionResult<ApiResult>> GetRoomTypeDepositList(RoomTypeDepositVM input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;
                input.CompanyID = clsCommon.GetCompanyId(userIdentity);
                input.PropertyID = clsCommon.GetPropertyId(userIdentity);
                var spResult = await RoomTypeDepositRepository.GetRoomTypeDepositDynamicList(input);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomTypeDepositList", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetRoomTypeDepositList", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }
    }
}