using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class CategoryModel
    {
        public string CategoryID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [Required(ErrorMessage = "Code is Required.")]
        public string Code { get; set; }
        [Required(ErrorMessage = "Category Name is Required.")]
        public string CategoryName { get; set; }
        [Required(ErrorMessage = "Mapping Category Name is Required.")]
        public string MapCategoryName_Term { get; set; }
        public string CategoryDetail { get; set; }
      
        public string RefCategoryID { get; set; }
        public string RefCategoryName { get; set; }
        public string Status_Term { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? LevelNo { get; set; }
        public int SeqNo { get; set; }
        public int? OrderNo { get; set; }
        public string jsonOldData { get; set; }
    }
}
