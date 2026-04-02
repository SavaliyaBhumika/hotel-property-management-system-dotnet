using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DBconnection.Model.Common;
using Microsoft.AspNetCore.Http;

namespace APIs.Services
{
    public interface IAmazonS3Service
    {
        Task<AmazonS3Response> FileUploadAsync(IFormFile file, string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);
        Task<AmazonS3Response> FileThumbnailUploadAsync(IFormFile file, string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);
        string GetFileURLAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);
        string GetFileThumbURLAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);
        Task<AmazonS3Response> FileDeleteAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);
        Task<AmazonS3Response> FileThumbDeleteAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);

        Task<AmazonS3Response> UploadThumbnailDocumentAsync(IFormFile file, string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);
        Task<AmazonS3Response> UploadDocumentAsync(IFormFile file, string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);
        Task<AmazonS3Response> DeleteUploadDocumentAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName, bool isHaveThumb);
        string GetDocumentThumbURLAsync(string bucketName, string companyID, string propertyID, string associationTypeTerm, string associationID, string fileName);


    }
}
