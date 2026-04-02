using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SearchWingVM : PaginationModel
    {
        public string WingID { get; set; }

        [Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string WingName { get; set; }
        public string MapWingName_Term { get; set; }
    }
}
