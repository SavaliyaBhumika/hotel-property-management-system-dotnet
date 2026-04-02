using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class LostFoundModel
    {
        public string LostFoundID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string Type_Term { get; set; }
        [StringLength(371, ErrorMessage = "Maximum 371 characters")]
        [Required(ErrorMessage = "Item Name is Required.")]
        public string ItemName { get; set; }
        [StringLength(37, ErrorMessage = "Maximum 37 characters")]
        [Required(ErrorMessage = "Item Type is Required.")]
        public string ItemType_Term { get; set; }
        [StringLength(37, ErrorMessage = "Maximum 37 characters")]
        [Required(ErrorMessage = "Item Color is Required.")]
        public string ColorOfItem_Term { get; set; }
        [Required(ErrorMessage = "Item Value is Required.")]
        public decimal ValueOfItem { get; set; } = 0;
        public string WhoLost { get; set; }
        public string WhereLost { get; set; }
        public string LostContactNo { get; set; }
        public string LostContactAddress { get; set; }
        public DateTime? ReportedOn { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        [Required(ErrorMessage = "Reported By is Required.")]
        public string ReportedBy { get; set; }
        public string Note { get; set; }
        [StringLength(37, ErrorMessage = "Maximum 37 characters")]
        [Required(ErrorMessage = "Status is Required.")]
        public string Status_Term { get; set; }
        public DateTime? ResolvedOn { get; set; }
        public string ResolvedNote { get; set; }
        public string WhoFound { get; set; }
        public string WhereFound { get; set; }
        public string FoundContactNo { get; set; }
        public string FoundContactAddress { get; set; }
        public string UserID { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int? SeqNo { get; set; }
    }
}
