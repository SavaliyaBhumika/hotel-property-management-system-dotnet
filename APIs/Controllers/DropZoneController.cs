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
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace APIs.Controllers
{
    [Route("api/v1/DropZone")]
    [ApiController]
    public class DropZoneController : ControllerBase
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostingEnvironment _hostingEnvironment;
        private ILoggerManager _logger;
        private IAmazonS3Service _amazonS3Service;
        private readonly DocumentUploadPathConfiguration _documentUploadPathConfiguration;

        public DropZoneController(IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnvironment, ILoggerManager logger, IAmazonS3Service amazonS3Service, IOptions<DocumentUploadPathConfiguration> documentUploadPathConfiguration)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _logger = logger;
            _amazonS3Service = amazonS3Service;
            _documentUploadPathConfiguration = documentUploadPathConfiguration.Value;

        }

        #region Image Upload

        [HttpPost]
        [Route("ImageUpload")]
        public async Task<ActionResult<ApiResult>> ImageUpload(string Id,string companyId,string propertyId,string Association)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.NoRecordsFound
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;


                var files = HttpContext.Request.Form.Files;
                foreach (var file in files)
                {
                    DocumentModel document = new DocumentModel();
                    var imageName = file.FileName;

                    var uploadDocumentObject = await _amazonS3Service.FileUploadAsync(file, _documentUploadPathConfiguration.BaseBucket, companyId, propertyId, Association, Id, imageName);
                    var pathToSave = _amazonS3Service.GetFileURLAsync(_documentUploadPathConfiguration.BaseBucket, companyId, propertyId, Association, Id, imageName);

                    var uploadThumbnailDocumentObject = await _amazonS3Service.FileThumbnailUploadAsync(file, _documentUploadPathConfiguration.BaseBucket, companyId, propertyId, Association, Id, imageName);
                    var pathThumbToSave = _amazonS3Service.GetFileThumbURLAsync(_documentUploadPathConfiguration.BaseBucket, companyId, propertyId, Association, Id, imageName);
                    //string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot

                    //var folderName = Path.Combine("Upload", companyId, "Property", propertyId, (Association == clsCommon.GetEnumDescription(Enums.ImageAssociationType.Room)) ? "Room" : "RoomType", Id);

                    //var pathToSave = Path.Combine(webRootPath, folderName);

                    //imageName = SavePropertyImageWithThumbnail(file, companyId, propertyId, Id, imageName, Association, 50,50);

                    document.CompanyID = companyId;
                    document.PropertyID = propertyId;
                    document.AssociattionID = Id;
                    document.AssociationType_Term = Association;
                    document.Status_Term = "Active";
                    document.DocumentType_Term = file.ContentType;
                    document.DocumentTitle = (Association == clsCommon.GetEnumDescription(Enums.ImageAssociationType.Room)) ? "Room Images" : "RoomType Images";
                    document.FileName = imageName;
                    document.DocumentPath = pathToSave;
                    document.Thumbnail = pathThumbToSave;

                    var spResult = await DocumentRepository.InsertDocument(document);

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
                            _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDocumentByID", spResult.Message));
                        }
                    }
                }


                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        #region Image Delete

        [HttpGet]
        [Route("DeleteUploadFile")]
        public async Task<ActionResult<ApiResult>> DeleteUploadFile (string Id, string companyId, string propertyId,string fileName,string documentId,string Association)
        {
            try
            {
                var result = new ApiResult
                {
                    Success = false,
                    Message = Constants.CommonErrorMessage.RecordDelete
                };

                var userIdentity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

                var deletedObject = await _amazonS3Service.FileDeleteAsync(_documentUploadPathConfiguration.BaseBucket, companyId, propertyId, Association, Id, fileName);
                var deletedThumbObject = await _amazonS3Service.FileThumbDeleteAsync(_documentUploadPathConfiguration.BaseBucket, companyId, propertyId, Association, Id, fileName);

                //string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot

                //var folderName = Path.Combine("Upload", companyId, "Property", propertyId, (Association == clsCommon.GetEnumDescription(Enums.ImageAssociationType.Room)) ? "Room" : "RoomType", Id);

                //var pathToDelete = Path.Combine(webRootPath, folderName, fileName);
                //var pathToThumbDelete = Path.Combine(webRootPath, folderName, "thumb", fileName);

                //if (System.IO.File.Exists(pathToDelete))
                //{
                //    System.IO.File.Delete(pathToDelete);
                //}
                //if (System.IO.File.Exists(pathToThumbDelete))
                //{
                //    System.IO.File.Delete(pathToThumbDelete);
                //}

                var spResult = await DocumentRepository.DeleteDocumentByID(documentId);

                if (spResult != null)
                {
                    if (spResult.Success)
                    {
                        result.Success = true;
                        result.Data = spResult.Data;
                        result.Message = Constants.CommonErrorMessage.RecordDelete;
                    }
                    else
                    {
                        result.Success = false;
                        result.Message = spResult.Message;
                        _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDocumentByID", spResult.Message));
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, string.Format("{0} <br/><br/> {1}", Constants.CommonErrorMessage.InternalServerError, ex.Message));
            }
        }

        #endregion

        private string SavePropertyImageWithThumbnail(IFormFile file, string companyID, string propertyID,string roomTypeId, string fileName,string Association, int width = 0, int height = 0)
        {
            string webRootPath = _hostingEnvironment.WebRootPath; // root path with /wwwroot

            var folderName = Path.Combine("Upload", companyID, "Property", propertyID, (Association == clsCommon.GetEnumDescription(Enums.ImageAssociationType.Room)) ? "Room" : "RoomType", roomTypeId);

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

    }
}