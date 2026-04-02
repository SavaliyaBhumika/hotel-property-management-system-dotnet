using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchDiscountVM : PaginationModel
    {
        public string DiscountID { get; set; }
        //[Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string DiscountName { get; set; }
        public string MapDiscountName_Term { get; set; }
    }
}
