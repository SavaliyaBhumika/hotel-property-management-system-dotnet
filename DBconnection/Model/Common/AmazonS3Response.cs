using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.Common
{
    public class AmazonS3Response
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string bucketLocation { get; set; }
    }
}
