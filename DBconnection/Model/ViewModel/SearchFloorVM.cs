using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SearchFloorVM : PaginationModel
    {
        public string FloorID { get; set; }

        [Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string FloorNo { get; set; }
        public string MapFloorName_Term { get; set; }
    }
}
