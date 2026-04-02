using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using APIs.Services;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace APIs.Controllers
{
    [Authorize]
    [Route("api/v1/Document")]
    [ApiController]
    public class DocumentController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;

        public DocumentController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, ILoggerManager logger, IAmazonS3Service amazonS3Service, IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;
        }

        #region Document By Id 

        [HttpPost]
        [Route("GetDocumentByID")]
        public async Task<ActionResult<ApiResult>> GetDocumentByID(SearchDocumentVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.NoRecordsFound
            };

            try
            {
                input.PageSize = 10;
                var spResult = await DocumentRepository.GetDocumentByID(input);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true; 
                        var documentResult = spResult.Data == null ? new List<DocumentResultVM>() : spResult.Data as List<DocumentResultVM>;
                        foreach (var item in documentResult)
                        { 
                            item.OriginalDocumentPath = _amazonS3Service.GetFileURLAsync(_documentUploadPathConfiguration.BaseBucket, item.CompanyID, item.PropertyID, item.AssociationType_Term, item.AssociattionID, item.FileName);
                            item.Thumbnail = _amazonS3Service.GetFileThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, item.CompanyID, item.PropertyID, item.AssociationType_Term, item.AssociattionID, item.FileName);
                        }
                        result.Data = documentResult as List<DocumentResultVM>;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDocumentByID", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDocumentByID", ex.Message));
            }
            return Ok(result);
        }
        #endregion

        #region Document Update

        [HttpPut]
        [Route("UpdateDocument")]
        public async Task<ActionResult<ApiResult>> UpdateDocument([FromForm] List<DocumentModel> input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordUpdate
            };

            try
            {
                for (int i = 0; i < input.Count; i++)
                {

                    string webRootPath = _hostingEnvironment.WebRootPath;
                    string folderName = string.Empty; 

                    folderName = AmazonS3Service.GetDocumentFullPath(_documentUploadPathConfiguration.BaseBucket, input[i].CompanyID, input[i].PropertyID, input[i].AssociationType_Term, input[i].AssociattionID) + @"/Document/";

                    if (!string.IsNullOrEmpty(input[i].FileName) && input[i].DocumentFileObj.DocumentFile != null)
                    {
                        var deletedObject = await _amazonS3Service.FileDeleteAsync(_documentUploadPathConfiguration.BaseBucket, input[i].CompanyID, input[i].PropertyID, input[i].AssociationType_Term, input[i].AssociattionID, input[i].FileName);
                    }

                    if (input[i].DocumentFileObj.DocumentFile != null)
                    {
                        FileInfo fileinfo = new FileInfo(input[i].DocumentFileObj.DocumentFile.FileName);
                        input[i].Thumbnail = fileinfo.Extension;  //default set extension

                        input[i].FileName = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input[i].DocumentFileObj.DocumentFile.ContentDisposition).FileName.Trim('"'));

                        input[i].DocumentPath = Path.Combine(folderName, input[i].FileName);
                        input[i].DocumentType_Term = fileinfo.Extension;
                    }

                    var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                    if (string.IsNullOrEmpty(input[i].CompanyID))
                    {
                        input[i].CompanyID = clsCommon.GetCompanyId(userIdentity);
                    }

                    input[i].UploadedBy = clsCommon.GetLogInUserId(userIdentity);

                    var spResult = await DocumentRepository.UpdateDocument(input[i]);


                    if (spResult != null)
                    {

                        if (spResult.Success)
                        {

                            if (!string.IsNullOrEmpty(input[i].CompanyID))
                            {

                                #region Save File

                                if (input[i].DocumentFileObj.DocumentFile != null)
                                { 
                                    var uploadDocumentObject = await _amazonS3Service.FileUploadAsync(input[i].DocumentFileObj.DocumentFile, _documentUploadPathConfiguration.BaseBucket, input[i].CompanyID, input[i].PropertyID, input[i].AssociationType_Term, input[i].AssociattionID, input[i].FileName);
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
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateDocument", spResult.Message));
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UpdateDocument", ex.Message));
            }
            return Ok(result);
        }

        #endregion

        #region Document Insert


        [HttpPost]
        [Route("InsertDocument")]
        public async Task<ActionResult<ApiResult>> InsertDocument([FromForm] List<DocumentModel> input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordSave
            };

            try
            {

                for (int i = 0; i < input.Count; i++)
                {
                    string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
                    string folderName = string.Empty;
                     
                    folderName = AmazonS3Service.GetDocumentFullPath(_documentUploadPathConfiguration.BaseBucket, input[i].CompanyID, input[i].PropertyID, input[i].AssociationType_Term, input[i].AssociattionID) + @"/Document/";

                    if (input[i].DocumentFileObj.DocumentFile != null)
                    {
                        FileInfo fileinfo = new FileInfo(input[i].DocumentFileObj.DocumentFile.FileName);
                        input[i].Thumbnail = fileinfo.Extension;  //default set extension
                        input[i].FileName = clsCommon.AppendTimeStampToFile(ContentDispositionHeaderValue.Parse(input[i].DocumentFileObj.DocumentFile.ContentDisposition).FileName.Trim('"'));
                        input[i].DocumentPath = Path.Combine(folderName, input[i].FileName);
                        input[i].DocumentType_Term = fileinfo.Extension;
                    }


                    var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                    if (string.IsNullOrEmpty(input[i].CompanyID))
                    {
                        input[i].CompanyID = clsCommon.GetCompanyId(userIdentity);
                    }

                    input[i].UploadedBy = clsCommon.GetLogInUserId(userIdentity);

                    var spResult = await DocumentRepository.InsertDocument(input[i]);


                    if (spResult != null)
                    {
                        string documentID;

                        if (spResult.Success)
                        {
                            documentID = Convert.ToString(spResult.Data);

                            if (!string.IsNullOrEmpty(input[i].CompanyID))
                            {
                                input[i].DocumentID = documentID;

                                #region Save File

                                if (input[i].DocumentFileObj.DocumentFile != null)
                                {
                                    var uploadDocumentObject = await _amazonS3Service.FileUploadAsync(input[i].DocumentFileObj.DocumentFile, _documentUploadPathConfiguration.BaseBucket, input[i].CompanyID, input[i].PropertyID, input[i].AssociationType_Term, input[i].AssociattionID, input[i].FileName);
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
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertDocument", result.Message));
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "InsertDocument", ex.Message));
            }
            return Ok(result);
        }

        #endregion

        #region Delete Document By Id 

        [HttpDelete]
        [Route("DeleteDocumentByID")]
        public async Task<ActionResult<ApiResult>> DeleteDocumentByID(SearchDocumentVM input)
        {
            var result = new ApiResult
            {
                Success = false,
                Message = Constants.CommonErrorMessage.RecordDelete
            };

            try
            {

                var spResult = await DocumentRepository.DeleteDocumentByID(input.DocumentID);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {

                        var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                        var deletedObject = await _amazonS3Service.FileDeleteAsync(_documentUploadPathConfiguration.BaseBucket, input.CompanyID, input.PropertyID, input.AssociationType_Term, input.AssociationID, input.FileName);
                        var deletedThumbObject = await _amazonS3Service.FileThumbDeleteAsync(_documentUploadPathConfiguration.BaseBucket, input.CompanyID, input.PropertyID, input.AssociationType_Term, input.AssociationID, input.FileName);
                        //string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot

                        //var folderName = Path.Combine("Upload", input.CompanyID, "Property", input.PropertyID, (input.AssociationType_Term == clsCommon.GetEnumDescription(Enums.ImageAssociationType.Room)) ? "Room" : "RoomType", input.AssociationID);

                        //var pathToDelete = Path.Combine(webRootPath, folderName, input.FileName);
                        //var pathToThumbDelete = Path.Combine(webRootPath, folderName, "thumb", input.FileName);

                        //if (System.IO.File.Exists(pathToDelete))
                        //{
                        //    System.IO.File.Delete(pathToDelete);
                        //}
                        //if (System.IO.File.Exists(pathToThumbDelete))
                        //{
                        //    System.IO.File.Delete(pathToThumbDelete);
                        //}
                        result.Success = true;
                        result.Data = spResult.Data;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "DeleteDocumentByID", spResult.Message));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDocumentByID", ex.Message));
            }
            return Ok(result);
        }
        #endregion

        #region Private Methods

        private string SaveDocumentWithThumbnail(IFormFile file, string companyID, string propertyID, string fileName, string associationTypeTerm, string associattionID)
        {
            string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot
            string folderName = string.Empty;
            if (associationTypeTerm == clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.COMPANY))
            {
                folderName = Path.Combine("Upload", companyID);
            }
            else if (associationTypeTerm == clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.PROPERTY))
            {
                folderName = Path.Combine("Upload", companyID, "Property", propertyID);
            }
            else if (associationTypeTerm == clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE))
            {
                folderName = Path.Combine("Upload", companyID, "Employee", associattionID);
            }
            else if (associationTypeTerm == clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.ROOMTYPE))
            {
                folderName = Path.Combine("Upload", companyID, "Property", propertyID, "RoomType", associattionID);
            }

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
                }
            }


            return fileName;
        }

        #endregion


    }
}