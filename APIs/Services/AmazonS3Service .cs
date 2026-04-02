using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Common.Helpers;
using DBconnection.Logger;
using DBconnection.Model;
using DBconnection.Model.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace APIs.Services
{
    public class AmazonS3Service : IAmazonS3Service
    {
        private string awsAccessKeyId;
        private string awsSecretAccessKey;
        private ILoggerManager _logger;

        private readonly IAmazonS3 s3Client;

        public AmazonS3Service(IOptions<AmazonS3Configuration> amazonS3Configuration, ILoggerManager logger)
        {
            //_service = service;
            _logger = logger;
            this.awsAccessKeyId = amazonS3Configuration.Value.AwsAccessKeyId;
            this.awsSecretAccessKey = amazonS3Configuration.Value.AwsSecretAccessKey;

            //this.awsAccessKeyId = _service.Configuration.GetConfigurationValue(Enums.Configuration.AwsAccessKeyId).Result;
            //this.awsSecretAccessKey = _service.Configuration.GetConfigurationValue(Enums.Configuration.AwsSecretAccessKey).Result;

            this.s3Client = new AmazonS3Client(this.awsAccessKeyId, this.awsSecretAccessKey, Amazon.RegionEndpoint.APSouth1);
        }

        public async Task<AmazonS3Response> UploadDocumentAsync(IFormFile file, string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            var response = new AmazonS3Response
            {
                Success = false,
                Message = string.Empty
            };

            try
            {
                byte[] fileBytes = new Byte[file.Length];
                file.OpenReadStream().Read(fileBytes, 0, Int32.Parse(file.Length.ToString()));

                PutObjectResponse putObjectResponse = null;

                using (var stream = new MemoryStream(fileBytes))
                {
                    var request = new PutObjectRequest();


                    request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID);
                    request.Key = fileName;
                    request.InputStream = stream;
                    request.ContentType = file.ContentType;
                    request.Metadata.Add("fileID", associationID);
                    request.Metadata.Add("fileName", fileName);
                    putObjectResponse = await s3Client.PutObjectAsync(request);
                };

                if (putObjectResponse != null && putObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    response.Success = true;
                    response.Message = Constants.AmazonS3Message.FileUploadedSuccess;
                }
                else
                {
                    response.Success = false;
                    response.Message = Constants.CommonErrorMessage.SomethingWentWrongInsideAction;
                }
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UploadDocumentAsync", ex.StackTrace.ToString(), true));

                #endregion

                response.Success = false;
                response.Message = Convert.ToString(ex.Message);
            }

            return response;
        }

        public async Task<AmazonS3Response> UploadThumbnailDocumentAsync(IFormFile file, string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            var response = new AmazonS3Response
            {
                Success = false,
                Message = string.Empty
            };

            try
            {
                PutObjectResponse putObjectResponse = null;

                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    Image fullsizThumbImage = Image.FromStream(ms);
                    Bitmap fullSizeBitmap = new Bitmap(fullsizThumbImage, new Size(200, 200));
                    MemoryStream resultStream = new MemoryStream();

                    fullSizeBitmap.Save(resultStream, fullsizThumbImage.RawFormat);
                    var request = new PutObjectRequest();
                    request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/thumb";
                    request.Key = fileName;
                    request.InputStream = resultStream;
                    request.ContentType = file.ContentType;
                    request.Metadata.Add("fileID", associationID);
                    request.Metadata.Add("fileName", fileName);
                    putObjectResponse = await s3Client.PutObjectAsync(request);
                    resultStream.Dispose();
                    resultStream.Close();
                }


                if (putObjectResponse != null && putObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    response.Success = true;
                    response.Message = Constants.AmazonS3Message.FileUploadedSuccess;
                }
                else
                {
                    response.Success = false;
                    response.Message = Constants.CommonErrorMessage.SomethingWentWrongInsideAction;
                }
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FileUploadAsync", ex.StackTrace.ToString(), true));

                #endregion

                response.Success = false;
                response.Message = Convert.ToString(ex.Message);
            }

            return response;
        }

        public async Task<AmazonS3Response> DeleteUploadDocumentAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName, bool isHaveThumb)
        {
            var response = new AmazonS3Response
            {
                Success = false,
                Message = string.Empty
            };

            try
            {
                if (await AmazonS3Util.DoesS3BucketExistV2Async(s3Client, bucketName))
                {
                    DeleteObjectResponse deleteObjectResponse = null;
                    DeleteObjectResponse deleteThumbObjectResponse = null;

                    var request = new DeleteObjectRequest();
                    request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID);
                    request.Key = fileName;

                    deleteObjectResponse = await s3Client.DeleteObjectAsync(request);

                    // for thumb image delete
                    if (isHaveThumb)
                    {
                        request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/thumb";
                        request.Key = fileName;
                        deleteThumbObjectResponse = await s3Client.DeleteObjectAsync(request);
                    }

                    if (deleteObjectResponse != null && deleteObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
                    {
                        response.Success = true;
                        response.Message = Constants.AmazonS3Message.FileDeletedSuccess;
                    }
                    else
                    {
                        response.Success = false;
                        response.Message = Constants.CommonErrorMessage.SomethingWentWrongInsideAction;
                    }
                }
                else
                {
                    response.Success = false;
                    response.Message = Constants.AmazonS3Message.FileDoesNotExists;
                }
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "UploadDocumentDeleteAsync", ex.StackTrace.ToString(), true));

                #endregion

                response.Success = false;
                response.Message = Convert.ToString(ex.Message);
            }

            return response;
        }

        public string GetDocumentThumbURLAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            string bucketLocation = string.Empty;

            try
            {
                var request = new GetPreSignedUrlRequest()
                {
                    BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/thumb",
                    Key = fileName,
                    Expires = DateTime.Now.AddDays(1)
                };

                bucketLocation = s3Client.GetPreSignedURL(request);
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetDocumentThumbURLAsync", ex.StackTrace.ToString(), true));

                #endregion
            }

            return bucketLocation;
        }

        public static string GetDocumentFullPath(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID)
        {

            string storePath = bucketName + @"/" + companyID;

            if (associationTypeTerm == "PROPERTY")
            {
                storePath = storePath + @"/" + associationID.ToString();
            }

            if (associationTypeTerm == "ITEM")
            {
                storePath = storePath + @"/" + propertyID + @"/" + associationTypeTerm + @"/" + associationID.ToString();
            }

            if (associationTypeTerm == "ROOMTYPE")
            {
                storePath = storePath + @"/" + propertyID + @"/" + associationTypeTerm + @"/" + associationID.ToString();
            }

            if (associationTypeTerm == "EMPLOYEE")
            {
                storePath = storePath + @"/" + associationTypeTerm + @"/" + associationID.ToString();
            }

            if (associationTypeTerm == "MEMBER")
            {
                storePath = storePath + @"/" + associationTypeTerm + @"/" + associationID.ToString();
            }

            if (associationTypeTerm == "ROOM")
            {
                storePath = storePath + @"/" + propertyID + @"/" + associationTypeTerm + @"/" + associationID.ToString();
            }
            return storePath;
        }



        #region Document Upload (pdf, excel etc)
        public async Task<AmazonS3Response> FileDeleteAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            var response = new AmazonS3Response
            {
                Success = false,
                Message = string.Empty
            };

            try
            {
                if (await AmazonS3Util.DoesS3BucketExistV2Async(s3Client, bucketName))
                {
                    DeleteObjectResponse deleteObjectResponse = null;

                    var request = new DeleteObjectRequest();
                    request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/Document";
                    request.Key = fileName; 
                    deleteObjectResponse = await s3Client.DeleteObjectAsync(request);

                    if (deleteObjectResponse != null && deleteObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
                    {
                        response.Success = true;
                        response.Message = Constants.AmazonS3Message.FileDeletedSuccess;
                    }
                    else
                    {
                        response.Success = false;
                        response.Message = Constants.CommonErrorMessage.SomethingWentWrongInsideAction;
                    }
                }
                else
                {
                    response.Success = false;
                    response.Message = Constants.AmazonS3Message.FileDoesNotExists;
                }
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FileDeleteAsync", ex.StackTrace.ToString(), true));

                #endregion

                response.Success = false;
                response.Message = Convert.ToString(ex.Message);
            }

            return response;
        }


        public async Task<AmazonS3Response> FileUploadAsync(IFormFile file, string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            var response = new AmazonS3Response
            {
                Success = false,
                Message = string.Empty
            };

            try
            {
                byte[] fileBytes = new Byte[file.Length];
                file.OpenReadStream().Read(fileBytes, 0, Int32.Parse(file.Length.ToString()));

                PutObjectResponse putObjectResponse = null;

                using (var stream = new MemoryStream(fileBytes))
                {
                    var request = new PutObjectRequest();
                    request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/Document";
                    request.Key = fileName;
                    request.InputStream = stream;
                    request.ContentType = file.ContentType;
                    request.Metadata.Add("fileID", associationID);
                    request.Metadata.Add("fileName", fileName);
                    putObjectResponse = await s3Client.PutObjectAsync(request);
                };

                if (putObjectResponse != null && putObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    response.Success = true;
                    response.Message = Constants.AmazonS3Message.FileUploadedSuccess;
                }
                else
                {
                    response.Success = false;
                    response.Message = Constants.CommonErrorMessage.SomethingWentWrongInsideAction;
                }
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FileUploadAsync", ex.StackTrace.ToString(), true));

                #endregion

                response.Success = false;
                response.Message = Convert.ToString(ex.Message);
            }

            return response;
        }

        public async Task<AmazonS3Response> FileThumbnailUploadAsync(IFormFile file, string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            var response = new AmazonS3Response
            {
                Success = false,
                Message = string.Empty
            };

            try
            {
                


                byte[] fileBytes = new Byte[file.Length];
                file.OpenReadStream().Read(fileBytes, 0, Int32.Parse(file.Length.ToString()));

                PutObjectResponse putObjectResponse = null;

                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    Image fullsizThumbImage = Image.FromStream(ms);
                    Bitmap fullSizeBitmap = new Bitmap(fullsizThumbImage, new Size(200, 200));
                    MemoryStream resultStream = new MemoryStream();

                    fullSizeBitmap.Save(resultStream, fullsizThumbImage.RawFormat);
                    var request = new PutObjectRequest();
                    request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/Document" + @"/thumb";
                    request.Key = fileName;
                    request.InputStream = resultStream;
                    request.ContentType = file.ContentType;
                    request.Metadata.Add("fileID", associationID);
                    request.Metadata.Add("fileName", fileName);
                    putObjectResponse = await s3Client.PutObjectAsync(request);
                    resultStream.Dispose();
                    resultStream.Close();
                }

                //using (var stream = new MemoryStream(fileBytes))
                //{
                //    var request = new PutObjectRequest();
                //    request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/Document" + @"/thumb"; ;
                //    request.Key = fileName;
                //    request.InputStream = stream;
                //    request.ContentType = file.ContentType;
                //    request.Metadata.Add("fileID", associationID);
                //    request.Metadata.Add("fileName", fileName);
                //    putObjectResponse = await s3Client.PutObjectAsync(request);
                //};

                if (putObjectResponse != null && putObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    response.Success = true;
                    response.Message = Constants.AmazonS3Message.FileUploadedSuccess;
                }
                else
                {
                    response.Success = false;
                    response.Message = Constants.CommonErrorMessage.SomethingWentWrongInsideAction;
                }
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FileThumbnailUploadAsync", ex.StackTrace.ToString(), true));

                #endregion

                response.Success = false;
                response.Message = Convert.ToString(ex.Message);
            }

            return response;
        }

        public string GetFileURLAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            string bucketLocation = string.Empty;

            try
            {
                var request = new GetPreSignedUrlRequest()
                {
                    BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/Document",
                    Key = fileName,
                    Expires = DateTime.Now.AddDays(1)
                };

                bucketLocation = s3Client.GetPreSignedURL(request);
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFileAsync", ex.StackTrace.ToString(), true));

                #endregion
            }

            return bucketLocation;
        }

        public string GetFileThumbURLAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            string bucketLocation = string.Empty;

            try
            {
                var request = new GetPreSignedUrlRequest()
                {
                    BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/Document"  + @"/thumb",
                    Key = fileName,
                    Expires = DateTime.Now.AddDays(1)
                };

                bucketLocation = s3Client.GetPreSignedURL(request);
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "GetFileThumbURLAsync", ex.StackTrace.ToString(), true));

                #endregion
            }

            return bucketLocation;
        }

        public async Task<AmazonS3Response> FileThumbDeleteAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName)
        {
            var response = new AmazonS3Response
            {
                Success = false,
                Message = string.Empty
            };

            try
            {
                if (await AmazonS3Util.DoesS3BucketExistV2Async(s3Client, bucketName))
                {
                    DeleteObjectResponse deleteObjectResponse = null;

                    var request = new DeleteObjectRequest();
                    request.BucketName = GetDocumentFullPath(bucketName, companyID, propertyID, associationTypeTerm, associationID) + @"/Document" + @"/thumb";
                    request.Key = fileName;
                    deleteObjectResponse = await s3Client.DeleteObjectAsync(request);

                    if (deleteObjectResponse != null && deleteObjectResponse.HttpStatusCode == System.Net.HttpStatusCode.OK)
                    {
                        response.Success = true;
                        response.Message = Constants.AmazonS3Message.FileDeletedSuccess;
                    }
                    else
                    {
                        response.Success = false;
                        response.Message = Constants.CommonErrorMessage.SomethingWentWrongInsideAction;
                    }
                }
                else
                {
                    response.Success = false;
                    response.Message = Constants.AmazonS3Message.FileDoesNotExists;
                }
            }
            catch (Exception ex)
            {
                #region Error Log Database

                _logger.LogError(string.Format(Constants.CommonErrorMessage.SomethingWentWrongInsideAction, "FileDeleteAsync", ex.StackTrace.ToString(), true));

                #endregion

                response.Success = false;
                response.Message = Convert.ToString(ex.Message);
            }

            return response;
        }
        #endregion
    }
}
