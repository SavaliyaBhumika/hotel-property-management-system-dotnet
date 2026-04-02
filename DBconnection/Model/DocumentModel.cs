using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace DBconnection.Model
{
    public class DocumentModel
    {
        public string DocumentID { get; set; }
        public string AssociattionID { get; set; }
        public string AssociationType_Term { get; set; }
        public string DocumentType_Term { get; set; }
        public string DocumentTitle { get; set; }
        public string FileName { get; set; } 
        public string DocumentFile { get; set; }
        public string DocumentPath { get; set; }
        public string Note { get; set; }
        public string DocumentNo { get; set; }
        public DateTime ValidTill { get; set; }
        public string Thumbnail { get; set; }
        public string Status_Term { get; set; }
        public string RefDocumentID { get; set; }
        public int OrderNo { get; set; }
        public String UploadedBy { get; set; }
        public DateTime? UploadedOn { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }

        public bool IsActive { get; set; }
        public int SeqNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public DocumentFileModel DocumentFileObj { get; set; }
        public string EmployeeID { get; set; }
        public string OriginalDocumentPath { get; set; }
        public string Icon { get; set; }

    }

    public class DocumentFileModel
    { 
        public IFormFile DocumentFile { get; set; }
    }
 
}
