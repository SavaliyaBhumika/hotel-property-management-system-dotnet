using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchAttributesVM : PaginationModel
    {
        public string AttributeID { get; set; }

        [Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AttributeName { get; set; }
        public string MapAttributeName_Term { get; set; }
    }
}
