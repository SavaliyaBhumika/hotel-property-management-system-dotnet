using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ItemCategoryModel
    {
        public string ItemCategoryID { get; set; }
        public string ItemID { get; set; }
        [Required(ErrorMessage = "Category is Required.")]
        public string CategoryID { get; set; }
        [Required(ErrorMessage = "Category_Location is Required.")]
        public string Location_Term { get; set; }
        public string TransactionPointID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public bool? IsActive { get; set; }
        public int? SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
     //   public string Category_Location_Term { get; set; } // temp
        public string  CategoryName { get; set; }
        public bool IsTempDelete { get; set; }
    }
}
