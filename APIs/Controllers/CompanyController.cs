using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Common.Helpers;
using DBconnection.Model;
using DBconnection.Repository;
using DBconnection.Logger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APIs.Helpers;
using APIs.Services;
using Microsoft.Extensions.Options;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Company")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private AddressController _addressController;
        private DocumentController _documentController;
        private ContactController _contactController;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;


        public CompanyController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, AddressController addressController, DocumentController documentController, ContactController contactController, ILoggerManager logger, IAmazonS3Service amazonS3Service, IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration)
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

        [HttpGet]
        [Route("GetCompanyById")]
        [RoleCheck(MenuName = Constants.MenuName.Company, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.View)]
        public async Task<ActionResult<ApiResult>> GetCompanyById(string companyID)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };
                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (!string.IsNullOrEmpty(companyID))
                {
                    companyID = clsCommon.GetCompanyId(userIdentity);
                }

                var spResult = await CompanyRepository.GetCompanyById(companyID);

                if (spResult != null)
                {
                    //if (!string.IsNullOrWhiteSpace(spResult.Data.CompanyLogo))
                    //{
                    //    spResult.Data.CompanyLogoImagePath = _amazonS3Service.GetFileURLAsync(_documentUploadPathConfiguration.CompanyProfileBucketName, _documentUploadPathConfiguration.CompanyProfilePath, Convert.ToString(await CompanyRepository.GetCompanyById(companyID)), spResult.Data.CompanyLogo);
                    //}
                    if (spResult.Success)
                    {
                        result.Success = true;

                        var CompanyResult = spResult.Data as CompanyModel;

                        if (!string.IsNullOrWhiteSpace(CompanyResult.Thumbnail))
                        {
                            CompanyResult.CompanyLogoImagePath = _amazonS3Service.GetDocumentThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, CompanyResult.CompanyID, string.Empty, "COMPANY", string.Empty, CompanyResult.Thumbnail);
                        }
                        result.Data = CompanyResult;

                        //result.Data = spResult.Data as CompanyModel;
                    }
                    else
                    {
                        result.Success = false;
                        result.Data = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCompanyById", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetCompanyById", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #region Company Insert

        [HttpPost]
        [Route("InsertCompany")]
        [RoleCheck(MenuName = Constants.MenuName.Company, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Create)]
        public async Task<ActionResult<ApiResult>> InsertCompany([FromForm] CompanyModel input)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordSave
                };
                if (input.LogoFile != null)
                {
                    input.CompanyLogo = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input.LogoFile.ContentDisposition).FileName.Trim('"'));
                    input.Thumbnail = input.CompanyLogo;
                }


                var spResult = await CompanyRepository.InsertCompany(input);

                if (spResult != null)
                {
                    string companyID;

                    if (spResult.Success)
                    {
                        companyID = Convert.ToString(spResult.Data);

                        if (!string.IsNullOrEmpty(companyID))
                        {
                            input.CompanyID = companyID;

                            #region Save Logo Image

                            if (input.LogoFile != null)
                            {
                                input.CompanyLogo = SavePropertyImageWithThumbnail(input.LogoFile, companyID, input.CompanyLogo, 220, 110);
                            }

                            #endregion Save Logo Image

                            result.Success = true;
                            result.Data = spResult.Data;
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertCompany", spResult.Message));
                    }
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertCompany", ex.Message));

                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Company Update

        //public async Task<ActionResult<ApiResult>> UpdateCompanyTest([FromForm] CompanyModel input)
        //{
        //    try
        //    {
        //        var result = new ApiResult
        //        {
        //            Success = false,
        //            Message = Constants.CommonErrorMessage.RecordUpdate
        //        };

        //        if (!string.IsNullOrEmpty(input.CompanyLogo) && input.LogoFile != null)
        //        {
        //            string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
        //            var folderName = Path.Combine("Upload",  input.CompanyID);
        //            var pathToDelete = Path.Combine(webRootPath, folderName, input.CompanyLogo);
        //            var pathToThumbDelete = Path.Combine(webRootPath, folderName, "thumb", input.CompanyLogo);

        //            System.IO.File.Delete(pathToDelete);
        //            System.IO.File.Delete(pathToThumbDelete);
        //        }

        //        if (input.LogoFile != null)
        //        {
        //            input.CompanyLogo = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input.LogoFile.ContentDisposition).FileName.Trim('"'));
        //            input.Thumbnail = input.CompanyLogo;
        //        }


        //        var spResult = await CompanyRepository.UpdateCompany(input);

        //        if (spResult != null)
        //        {

        //            if (spResult.Success)
        //            {

        //                if (!string.IsNullOrEmpty(input.CompanyID))
        //                {

        //                    #region Save Logo Image

        //                    if (input.LogoFile != null)
        //                    {
        //                        input.CompanyLogo = SavePropertyImageWithThumbnail(input.LogoFile, input.CompanyID, input.CompanyLogo, 220, 110);

        //                        //Update LogoImage Name.
        //                        // var updateLessonCoverImageSPResult = await _repository.Lesson.UpdateLessonCoverImage(propertyID, input.LogoImageFile, GetUserId());

        //                    }

        //                    #endregion Save Logo Image



        //                    result.Success = true;
        //                    result.Data = spResult.Data;
        //                }
        //            }
        //            else
        //            {
        //                result.Success = false;
        //                result.Message = spResult.Message;
        //                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", spResult.Message));
        //            }
        //        }

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SearchLesson", ex.Message));

        //        return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
        //    }
        //}


        [HttpPost]
        [Route("UpdateCompany")]
        [RoleCheck(MenuName = Constants.MenuName.Company, ModuleName_Term = Constants.ModuleName.CompanyAdmin, ActionType = Constants.ActionType.Update)]
        public async Task<ActionResult<ApiResult>> UpdateCompany([FromForm]CompanyViewModel inputModel)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };
            try
            {

                StringBuilder errorMessage = new StringBuilder();

                if (inputModel.companyDocuments != null)
                {
                    foreach (var item in inputModel.companyDocuments)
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

                string oldcompanyProfilePic = inputModel.company.CompanyLogo;
                if (inputModel.company.LogoFile != null)
                {
                    inputModel.company.CompanyLogo = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(inputModel.company.LogoFile.ContentDisposition).FileName.Trim('"'));
                    inputModel.company.Thumbnail = inputModel.company.CompanyLogo;
                }

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                if (string.IsNullOrEmpty(inputModel.company.CreatedBy))
                {
                    inputModel.company.CreatedBy = clsCommon.GetLogInUserId(userIdentity);
                }

                if (string.IsNullOrEmpty(inputModel.company.UpdatedBy))
                {
                    inputModel.company.UpdatedBy = clsCommon.GetLogInUserId(userIdentity);
                }


                var spResult = await CompanyRepository.UpdateCompany(inputModel.company);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        if (!string.IsNullOrEmpty(inputModel.company.CompanyID))
                        {

                                #region Save ProfilePic Picture

                                if (inputModel.company.LogoFile != null)
                                {
                                var response = _amazonS3Service.UploadDocumentAsync(inputModel.company.LogoFile, _documentUploadPathConfiguration.BaseBucket, inputModel.company.CompanyID, string.Empty, "COMPANY", inputModel.company.CompanyID, inputModel.company.Thumbnail);
                                var thumbnailImage = _amazonS3Service.UploadThumbnailDocumentAsync(inputModel.company.LogoFile, _documentUploadPathConfiguration.BaseBucket, inputModel.company.CompanyID, string.Empty, "COMPANY", inputModel.company.CompanyID, inputModel.company.Thumbnail);
                                }
                                #endregion

                                #region Delete Employee Old Profile Picture
                                if (!string.IsNullOrEmpty(oldcompanyProfilePic) && inputModel.company.LogoFile != null)
                                {
                                var deletecompanyProfile = await _amazonS3Service.DeleteUploadDocumentAsync(_documentUploadPathConfiguration.BaseBucket, inputModel.company.CompanyID, string.Empty, "COMPANY", inputModel.company.CompanyID, oldcompanyProfilePic, true);
                                }
                                #endregion old image delete and new add image 

                            #region Contact Detail 
                            if (!string.IsNullOrEmpty(inputModel.company.PrimaryContactID) )
                            {
                                var spResultUpdateContact = await ContactRepository.UpdateContact(inputModel.companyContactDetail);
                                if (spResultUpdateContact != null)
                                {
                                    if (!spResultUpdateContact.Success)
                                    {
                                        result.Data = null;
                                        result.Message = spResultUpdateContact.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateContact", spResultUpdateContact.Message));
                                        return Ok(result);
                                    } 
                                }
                            }
                            else
                            {
                                inputModel.companyContactDetail.AssociationType_Tern = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.COMPANY);
                                inputModel.companyContactDetail.CompanyID = inputModel.company.CompanyID;
                                inputModel.companyContactDetail.AssociationID = inputModel.company.CompanyID;
                                inputModel.companyContactDetail.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                                var spResultInsertContact = await ContactRepository.InsertContact(inputModel.companyContactDetail);
                                if (spResultInsertContact != null)
                                {
                                    if (!spResultInsertContact.Success)
                                    {
                                        result.Data = null;
                                        result.Message = spResultInsertContact.Message;
                                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateContact", result.Message));
                                        return Ok(result);
                                    } 
                                }
                            }
                            #endregion Contact Detail  

                            #region Company Address 
                            if (inputModel.companyAddress != null)
                            {
                                foreach (var item in inputModel.companyAddress)
                                {
                                    if (!string.IsNullOrEmpty(item.AddressID))
                                    {
                                        var spResultUpdateAddress = await AddressRepository.UpdateAddress(item);
                                        if (spResultUpdateAddress != null)
                                        {
                                            if (!spResultUpdateAddress.Success)
                                            {
                                                result.Data = null;
                                                result.Message = spResultUpdateAddress.Message;
                                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateAddress", spResultUpdateAddress.Message));
                                                return Ok(result);
                                            } 
                                        }
                                    }
                                    else
                                    {
                                        var spResultInsertAddress = await AddressRepository.InsertAddress(item);
                                        if (spResultInsertAddress != null)
                                        {
                                            if (!spResultInsertAddress.Success)
                                            {
                                                result.Data = null;
                                                result.Message = spResultInsertAddress.Message;
                                                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertAddress", result.Message));
                                                return Ok(result);
                                            } 
                                        }
                                    }
                                }
                            } 
                            #endregion Company Address

                            #region Company Document
                            if (inputModel.companyDocuments != null)
                            {
                                // apply for insert document
                                /// insert document
                                var insertDocument = inputModel.companyDocuments.Where(c => c.DocumentFileObj.DocumentFile != null && !string.IsNullOrEmpty(c.DocumentNo) && string.IsNullOrEmpty(c.DocumentID)).ToList() as List<DocumentModel>;
                                if (insertDocument.Count > 0)
                                {
                                    var spResultInsertDocument = _documentController.InsertDocument(insertDocument).Result.Value as ApiResult;

                                    if (spResultInsertDocument != null)
                                    {
                                        if (!spResultInsertDocument.Success)
                                        {
                                            result.Data = null;
                                            result.Message = spResultInsertDocument.Message;
                                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertDocument", spResultInsertDocument.Message));
                                            return Ok(result);
                                        } 
                                    }
                                }
                                /// update document
                                var updateDocument = inputModel.companyDocuments.Where(c => !string.IsNullOrEmpty(c.DocumentID) && !string.IsNullOrEmpty(c.DocumentNo)).ToList() as List<DocumentModel>;
                                if (updateDocument.Count > 0)
                                {
                                    var spResultUpdateDocument = _documentController.UpdateDocument(updateDocument).Result.Value as ApiResult;

                                    if (spResultUpdateDocument != null)
                                    {
                                        if (!spResultUpdateDocument.Success)
                                        {
                                            result.Data = null;
                                            result.Message = spResultUpdateDocument.Message;
                                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateDocument", spResultUpdateDocument.Message));
                                            return Ok(result);
                                        }
                                    }
                                }
                            }
                            #endregion Company Document 

                            result.Success = true;
                            result.Data = spResult.Data;
                            result.Message = Constants.CompanyMessage.CompanyUpdateSuccess;
                            return Ok(result);
                        }
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        result.StatusValueCode = spResult.StatusValueCode;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCompany", spResult.Message));
                    
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateCompany", ex.Message));
                return Ok(result);
            }
            return Ok(result);
        }


        #endregion

        #region Private Methods

        private string SavePropertyImageWithThumbnail(IFormFile file, string companyID, string fileName, int width = 0, int height = 0)
        {
            try
            {
                string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot

                var folderName = Path.Combine("Upload",  companyID);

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
                            var thumbFolderName = Path.Combine("Upload", Convert.ToString(companyID), "thumb");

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
            catch (Exception ex)
            {
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "SavePropertyImageWithThumbnail", ex.Message));
                return fileName;
                //return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }

        }

        #endregion

    }
}