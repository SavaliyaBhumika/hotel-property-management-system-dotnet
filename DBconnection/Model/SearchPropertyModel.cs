using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SearchPropertyModel : PaginationModel
    {
        public string PropertyID { get; set; }

        //[Required]
        public string CompanyID { get; set; }
        public string PropertyCode { get; set; }
        public string DisplayName { get; set; }
        public string Status_Term { get; set; }
    }
}
