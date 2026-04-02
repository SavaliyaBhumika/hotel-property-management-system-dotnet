using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class DocumentUploadPathConfiguration
    {
        public string BaseBucket { get; set; }
        public string EmployeeProfileBucketName { get; set; }
        public string EmployeeProfilePath { get; set; }
        public string ItemProfileBucketName { get; set; }
        public string ItemProfilePath { get; set; }

        public string CompanyProfileBucketName { get; set; }
        public string CompanyProfilePath { get; set; }
        public string PropertyProfileBucketName { get; set; }
        public string PropertyProfilePath { get; set; }

        public string RoomTypeBucketName { get; set; }
        public string RoomTypefilePath { get; set; }
    }
}
