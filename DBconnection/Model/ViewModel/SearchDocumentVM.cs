using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SearchDocumentVM : PaginationModel
    {
        public string DocumentID { get; set; }

        [Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public string DocumentTitle { get; set; }
        public string FileName { get; set; }
    }
}
