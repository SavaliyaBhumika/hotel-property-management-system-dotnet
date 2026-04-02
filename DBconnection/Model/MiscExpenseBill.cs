using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using static Common.Helpers.Constants;

namespace DBconnection.Model
{
   public class MiscExpenseBill
    {
        public string MiscExpenseBillID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [Required(ErrorMessage = "Date Of Bill is Required.")]
        public DateTime DateOfBill { get; set; }
        public string VendorID { get; set; }
        public string BillMemo { get; set; }
        [Required(ErrorMessage = "Vendor Name is Required.")]
        public string VendorName { get; set; }
        [Required(ErrorMessage = "Reference No is Required.")]
        public string ReferenceNo { get; set; }
        [Required(ErrorMessage = "Due Date is Required.")]
        public DateTime DueDate { get; set; }
        public string Status_Term { get; set; }
        public decimal BillAmt { get; set; }
        public decimal PaidAmt { get; set; }
        public decimal SettleAmt { get; set; }
        public string CreatedBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdateLog { get; set; }
        public decimal DiscountAmt { get; set; }
        public decimal CreditAmt { get; set; }
        public DateTime CreatedOn { get; set; }
        public string BillNots { get; set; }
        
    }
}
