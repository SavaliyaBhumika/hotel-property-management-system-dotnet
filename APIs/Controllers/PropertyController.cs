using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DBconnection.Repository;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Net.Http.Headers;
using System.Text;
using DBconnection.Logger;
using APIs.Helpers;
using APIs.Services;
using Microsoft.Extensions.Options;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Property")]
    [ApiController]
    public class PropertyController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private AddressController _addressController;
        private DocumentController _documentController;
        private ContactController _contactController;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;

        public PropertyController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, AddressController addressController, DocumentController documentController, ContactController contactController, ILoggerManager logger,
             IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration,
            IAmazonS3Service amazonS3Service)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _addressController = addressController;
            _documentController = documentController;
            _contactController = contactController;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;
        }


        #region Property List 

        [HttpPost]
        [Route("GetPropertyList")]
        [RoleCheck(MenuName = Constants.MenuName.PropertySetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]

        public async Task<ActionResult<ApiResult>> GetPropertyList(SearchPropertyModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                input.CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await PropertyRepository.GetPropertyList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<PropertyResultVM>() : spResult.Data as List<PropertyResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPropertyList", spResult.Message));
                    }
                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPropertyList", ex.Message));
            }

            return Ok(result);
        }
        #endregion

        #region Property Insert


        [HttpPost]
        [Route("InsertProperty")]
        [RoleCheck(MenuName = Constants.MenuName.PropertySetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]

        public async Task<ActionResult<ApiResult>> InsertProperty([FromForm]PropertyViewModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {
                StringBuilder errorMessage = new StringBuilder();

                if (inputModel.propertyDocuments != null)
                {
                    foreach (var item in inputModel.propertyDocuments)
                    {
                        if (item.DocumentFileObj.DocumentFile != null && string.IsNullOrEmpty(item.DocumentNo) ||
                            item.DocumentFileObj.DocumentFile == null && !string.IsNullOrEmpty(item.DocumentNo))
                        {
                            if (string.IsNullOrEmpty(item.DocumentNo))
                            {
                                errorMessage.Append($"{item.DocumentTitle} Reqired Document No <br/><br/>");
                            }

                            if (item.DocumentFileObj.DocumentFile == null)
                            {
                                errorMessage.Append($"{item.DocumentTitle} Reqired Document File<br/><br/>");
                            }
                        }
                    }

                }

                if (errorMessage.Length > 0)
                {
                    result.Success = false;
                    result.Message = Convert.ToString(errorMessage);
                    return Ok(result);
                }

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.proprtyModel.CreatedBy))
                {
                    inputModel.proprtyModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.proprtyModel.ActivatedBy))
                {
                    inputModel.proprtyModel.ActivatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.proprtyModel.CompanyID))
                {
                    inputModel.proprtyModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }
                if (inputModel.proprtyModel.LogoImageFile != null)
                {
                    inputModel.proprtyModel.Logo = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(inputModel.proprtyModel.LogoImageFile.ContentDisposition).FileName.Trim('"'));
                    inputModel.proprtyModel.Thumbnail = inputModel.proprtyModel.Logo;
                }
                string defaultStatusTerm = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);

                inputModel.proprtyModel.Status_Term = defaultStatusTerm;


                var spResult = await PropertyRepository.InsertProprety(inputModel.proprtyModel);

                if (spResult != null)
                {
                    string propertyID;

                    if (spResult.Success)
                    {
                        propertyID = Convert.ToString(spResult.Data);
                        if (!string.IsNullOrEmpty(propertyID))
                        {
                            inputModel.proprtyModel.PropertyID = propertyID;

                            #region Save Logo Image

                            if (inputModel.proprtyModel.LogoImageFile != null)
                            {
                                var response = _amazonS3Service.UploadDocumentAsync(inputModel.proprtyModel.LogoImageFile, _documentUploadPathConfiguration.BaseBucket, inputModel.proprtyModel.CompanyID, string.Empty, "PROPERTY", inputModel.proprtyModel.PropertyID, inputModel.proprtyModel.Thumbnail);
                                var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(inputModel.proprtyModel.LogoImageFile, _documentUploadPathConfiguration.BaseBucket, inputModel.proprtyModel.CompanyID, string.Empty, "PROPERTY", inputModel.proprtyModel.PropertyID, inputModel.proprtyModel.Thumbnail);
                            }

                            #endregion Save Logo Image

                            #region Contact Detail 
                            inputModel.propertyContactDetail.AssociationType_Tern = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY);
                            inputModel.propertyContactDetail.CompanyID = inputModel.proprtyModel.CompanyID;
                            inputModel.propertyContactDetail.PropertyID = inputModel.proprtyModel.PropertyID;
                            inputModel.propertyContactDetail.AssociationID = inputModel.proprtyModel.PropertyID;
                            inputModel.propertyContactDetail.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                            var spResultInsertContact = await ContactRepository.InsertContact(inputModel.propertyContactDetail);
                            if (spResultInsertContact != null)
                            {
                                if (!spResultInsertContact.Success)
                                {
                                    result.Data = null;
                                    result.Message = spResultInsertContact.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertProperty > InsertContact", spResult.Message));
                                    return Ok(result);
                                }
                            }
                            #endregion Contact Detail  

                            #region Property Address 

                            inputModel.propertyAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.OfficeAddress);
                            inputModel.propertyAddress.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY);
                            inputModel.propertyAddress.CompanyID = inputModel.proprtyModel.CompanyID;
                            inputModel.propertyAddress.PropertyID = inputModel.proprtyModel.PropertyID;
                            inputModel.propertyAddress.AssociationID = inputModel.proprtyModel.PropertyID;

                            var spResultInsertAddress = await AddressRepository.InsertAddress(inputModel.propertyAddress);
                            if (spResultInsertAddress != null)
                            {
                                if (!spResultInsertAddress.Success)
                                {
                                    result.Data = null;
                                    result.Message = spResultInsertAddress.Message;
                                    _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertProperty > InsertAddress", spResult.Message));
                                    return Ok(result);
                                }
                            }
                            #endregion Property Address

                            #region Property Document
                            if (inputModel.propertyDocuments != null)
                            {
                                foreach (var item in inputModel.propertyDocuments)
                                {
                                    item.PropertyID = propertyID;
                                    item.CompanyID = inputModel.proprtyModel.CompanyID;
                                    item.AssociattionID = propertyID;
                                    item.Status_Term = defaultStatusTerm;
                                    item.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY);
                                }

                                // apply for insert document
                                var insertDocument = inputModel.propertyDocuments.Where(c => c.DocumentFileObj.DocumentFile != null && !string.IsNullOrEmpty(c.DocumentNo)).ToList() as List<DocumentModel>;
                                if (insertDocument != null)
                                {
                                    var spResultUpdateDocument = _documentController.InsertDocument(insertDocument).Result.Value as ApiResult;

                                    if (spResultUpdateDocument != null)
                                    {
                                        if (!spResultUpdateDocument.Success)
                                        {
                                            result.Data = null;
                                            result.Message = spResultUpdateDocument.Message;
                                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertProperty > InsertDocument", spResult.Message));
                                            return Ok(result);
                                        }
                                    }
                                }
                            }
                            #endregion Property Document 

                            result.Message = Constants.PropertyMessage.PropertyInsertSuccess;
                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertProperty", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertProperty", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Property Update


        [HttpPost]
        [Route("UpdateProperty")]
        [RoleCheck(MenuName = Constants.MenuName.PropertySetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]

        public async Task<ActionResult<ApiResult>> UpdateProperty([FromForm]PropertyViewModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };

            try
            {
                StringBuilder errorMessage = new StringBuilder();

                if (inputModel.propertyDocuments != null)
                {
                    foreach (var item in inputModel.propertyDocuments)
                    {
                        if (item.DocumentFileObj.DocumentFile != null && string.IsNullOrEmpty(item.DocumentNo) ||
                            item.DocumentFileObj.DocumentFile == null && !string.IsNullOrEmpty(item.DocumentNo))
                        {
                            if (string.IsNullOrEmpty(item.DocumentNo))
                            {
                                errorMessage.Append($"{item.DocumentTitle} Reqired Document No <br/><br/>");
                            }

                            if (item.DocumentFileObj.DocumentFile == null && string.IsNullOrEmpty(item.FileName))
                            {
                                errorMessage.Append($"{item.DocumentTitle} Reqired Document File<br/><br/>");
                            }
                        }
                    }

                }
                if (errorMessage.Length > 0)
                {
                    result.Success = false;
                    result.Message = Convert.ToString(errorMessage);
                    return Ok(result);
                }

                //if (!string.IsNullOrEmpty(inputModel.proprtyModel.Logo) && inputModel.proprtyModel.LogoImageFile != null)
                //{
                //    string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
                //    var folderName = Path.Combine("Upload", inputModel.proprtyModel.CompanyID, "Property", inputModel.proprtyModel.PropertyID);
                //    var pathToDelete = Path.Combine(webRootPath, folderName, inputModel.proprtyModel.Logo);
                //    var pathToThumbDelete = Path.Combine(webRootPath, folderName, "thumb", inputModel.proprtyModel.Logo);

                //    if (System.IO.File.Exists(pathToDelete))
                //    {
                //        System.IO.File.Delete(pathToDelete);
                //    }
                //    if (System.IO.File.Exists(pathToThumbDelete))
                //    {
                //        System.IO.File.Delete(pathToThumbDelete);
                //    }
                //}
                string oldPropertyProfilePic = inputModel.proprtyModel.Thumbnail;

                if (inputModel.proprtyModel.LogoImageFile != null)
                {
                    inputModel.proprtyModel.Logo = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(inputModel.proprtyModel.LogoImageFile.ContentDisposition).FileName.Trim('"'));
                    inputModel.proprtyModel.Thumbnail = inputModel.proprtyModel.Logo;
                }

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.proprtyModel.CreatedBy))
                {
                    inputModel.proprtyModel.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.proprtyModel.ActivatedBy))
                {
                    inputModel.proprtyModel.ActivatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.proprtyModel.CompanyID))
                {
                    inputModel.proprtyModel.CompanyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await PropertyRepository.UpdateProprety(inputModel.proprtyModel);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.proprtyModel.PropertyID))
                        {
                            #region Save THumbnail Picture

                            if (inputModel.proprtyModel.LogoImageFile != null)
                            {
                                var response = _amazonS3Service.UploadDocumentAsync(inputModel.proprtyModel.LogoImageFile, _documentUploadPathConfiguration.BaseBucket, inputModel.proprtyModel.CompanyID, string.Empty, "PROPERTY", inputModel.proprtyModel.PropertyID, inputModel.proprtyModel.Thumbnail);
                                var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(inputModel.proprtyModel.LogoImageFile, _documentUploadPathConfiguration.BaseBucket, inputModel.proprtyModel.CompanyID, string.Empty, "PROPERTY", inputModel.proprtyModel.PropertyID, inputModel.proprtyModel.Thumbnail);
                            }
                            #endregion

                            #region Delete Property Old THumbnail Picture

                            if (!string.IsNullOrEmpty(oldPropertyProfilePic) && inputModel.proprtyModel.LogoImageFile != null)
                            {
                                var deleteItemProfile = await _amazonS3Service.DeleteUploadDocumentAsync(_documentUploadPathConfiguration.BaseBucket, inputModel.proprtyModel.CompanyID, "", "PROPERTY", inputModel.proprtyModel.PropertyID, oldPropertyProfilePic, true);
                            }
                            #endregion old image delete and new add image 

                            //#region Save Logo Image

                            //if (inputModel.proprtyModel.LogoImageFile != null)
                            //{
                            //    inputModel.proprtyModel.Logo = SavePropertyImageWithThumbnail(inputModel.proprtyModel.LogoImageFile, inputModel.proprtyModel.CompanyID, inputModel.proprtyModel.PropertyID, inputModel.proprtyModel.Logo, 220, 110);
                            //}

                            //#endregion Save Logo Image 

                            #region Contact Detail 
                            if (!string.IsNullOrEmpty(inputModel.proprtyModel.PrimaryContactID) && !string.IsNullOrEmpty(inputModel.propertyContactDetail.ContactID))
                            {
                                var spResultUpdateContact = await ContactRepository.UpdateContact(inputModel.propertyContactDetail);
                                if (spResultUpdateContact != null)
                                {
                                    if (!spResultUpdateContact.Success)
                                    {
                                        result.Data = null;
                                        result.Message = spResultUpdateContact.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProperty > UpdateContact", result.Message));
                                        return Ok(result);
                                    }
                                }
                            }
                            else
                            {
                                var spResultInsertContact = await ContactRepository.InsertContact(inputModel.propertyContactDetail);
                                if (spResultInsertContact != null)
                                {
                                    if (!spResultInsertContact.Success)
                                    {
                                        result.Data = null;
                                        result.Message = spResultInsertContact.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProperty > InsertContact", result.Message));
                                        return Ok(result);
                                    }
                                }
                            }
                            #endregion Contact Detail  

                            #region Property Address 
                            if (!string.IsNullOrEmpty(inputModel.proprtyModel.AddressID) && !string.IsNullOrEmpty(inputModel.propertyAddress.AddressID))
                            {
                                var spResultUpdateAddress = await AddressRepository.UpdateAddress(inputModel.propertyAddress);
                                if (spResultUpdateAddress != null)
                                {
                                    if (!spResultUpdateAddress.Success)
                                    {
                                        result.Data = null;
                                        result.Message = spResultUpdateAddress.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProperty > UpdateAddress", result.Message));
                                        return Ok(result);
                                    }
                                }
                            }
                            else
                            {
                                inputModel.propertyAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.OfficeAddress);
                                inputModel.propertyAddress.AssociationID = inputModel.proprtyModel.PropertyID;
                                inputModel.propertyAddress.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY);
                                inputModel.propertyAddress.PropertyID = inputModel.proprtyModel.PropertyID;
                                inputModel.propertyAddress.CompanyID = inputModel.proprtyModel.CompanyID;
                                var spResultInsertAddress = await AddressRepository.InsertAddress(inputModel.propertyAddress);
                                if (spResultInsertAddress != null)
                                {
                                    if (!spResultInsertAddress.Success)
                                    {
                                        result.Data = null;
                                        result.Message = spResultInsertAddress.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProperty > InsertAddress", result.Message));
                                        return Ok(result);

                                    }
                                }

                            }
                            #endregion Property Address

                            #region Property Document
                            if (inputModel.propertyDocuments != null)
                            {
                                var insertDocument = inputModel.propertyDocuments.Where(c => c.DocumentFileObj.DocumentFile != null && !string.IsNullOrEmpty(c.DocumentNo) && string.IsNullOrEmpty(c.DocumentID)).ToList() as List<DocumentModel>;
                                if (insertDocument.Count > 0)
                                {
                                    var spResultInsertPropertyDocument = _documentController.InsertDocument(insertDocument).Result.Value as ApiResult;

                                    if (spResultInsertPropertyDocument != null)
                                    {
                                        if (!spResultInsertPropertyDocument.Success)
                                        {
                                            result.Data = null;
                                            result.Message = spResultInsertPropertyDocument.Message;
                                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProperty > InsertDocument", result.Message));
                                            return Ok(result);
                                        }
                                    }
                                }

                                /// update document
                                var updateDocument = inputModel.propertyDocuments.Where(c => !string.IsNullOrEmpty(c.DocumentID) && !string.IsNullOrEmpty(c.DocumentNo)).ToList() as List<DocumentModel>;
                                if (updateDocument.Count > 0)
                                {
                                    var spResultUpdateDocument = _documentController.UpdateDocument(updateDocument).Result.Value as ApiResult;

                                    if (spResultUpdateDocument != null)
                                    {
                                        if (!spResultUpdateDocument.Success)
                                        {
                                            result.Data = null;
                                            result.Message = spResultUpdateDocument.Message;
                                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProperty > UpdateDocument", result.Message));
                                            return Ok(result);
                                        }
                                    }
                                }
                            }
                            #endregion Property Document 

                            result.Success = true;
                            result.Message = Constants.PropertyMessage.PropertyUpdateSuccess;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProperty", result.Message));

                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateProperty", ex.Message));
                return Ok(result);
            }
        }

        #endregion

        #region Property Delete

        [HttpGet]
        [Route("DeleteProperty")]
        [RoleCheck(MenuName = Constants.MenuName.PropertySetUp, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Delete)]

        public async Task<ActionResult<ApiResult>> DeleteProperty(String propertyId, DateTime updateLog)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };
            try
            {
                var spResult = await PropertyRepository.DeleteProprety(propertyId, updateLog);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteProperty", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteProperty", ex.Message));
            }
            return Ok(result);
        }

        #endregion

        #region Property By Id 
        [HttpPost]
        [Route("GetPropertyByID")]
        public async Task<ActionResult<ApiResult>> GetPropertyByID(SearchPropertyModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var spResult = await PropertyRepository.GetPropertyByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;

                        var itemResult = spResult.Data == null ? new PropertyResultVM() : spResult.Data as PropertyResultVM;

                        if (!string.IsNullOrWhiteSpace(itemResult.Thumbnail))
                        {
                            itemResult.PropertyLogoPath = _amazonS3Service.GetDocumentThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, itemResult.CompanyID, itemResult.PropertyID, "PROPERTY", itemResult.PropertyID, itemResult.Thumbnail);
                        }
                        result.Data = itemResult;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPropertyByID", spResult.Message));
                    }
                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteProperty", ex.Message));
            }
            return Ok(result);
        }
        #endregion


        [HttpGet]
        [Route("GetPropertyByNameWithCode")]
        public async Task<ActionResult<ApiResult>> GetPropertyByNameWithCode(string companyID, string propertyName, string propertyCode, string propertyID)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var inputModel = new SearchPropertyModel();
                var spResult = await PropertyRepository.GetPropertyByNameWithCode(inputModel);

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
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPropertyByNameWithCode", result.Message));

                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPropertyByNameWithCode", ex.Message));
            }
            return Ok(result);
        }

        #region Property List Dropdown

        [HttpPost]
        [Route("GetPropertyListDDL")]

        public async Task<ActionResult<ApiResult>> GetPropertyListDDL(SearchPropertyModel input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                input.CompanyID = clsCommon.GetCompanyId(userIdentity);

                var spResult = await PropertyRepository.GetPropertyList(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data == null ? new List<PropertyResultVM>() : spResult.Data as List<PropertyResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPropertyList", spResult.Message));
                    }
                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetPropertyList", ex.Message));
            }

            return Ok(result);
        }
        #endregion

        #region Private Methods

        private string SavePropertyImageWithThumbnail(IFormFile file, string companyID, string propertyID, string fileName, int width = 0, int height = 0)
        {
            string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot

            var folderName = Path.Combine("Upload", companyID, "Property", propertyID);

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
                        var thumbFolderName = Path.Combine(folderName, "thumb");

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

        #endregion
    }
}