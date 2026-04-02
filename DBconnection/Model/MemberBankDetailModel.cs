using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class MemberBankDetailModel
    {
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MemBankDetailID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string MemberID { get; set; }
        [StringLength(38, ErrorMessage = "Maximum 38 characters")]
        public string CompanyID { get; set; }

        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        public string ACHolderName { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        public string ACBankName { get; set; }
        [StringLength(167, ErrorMessage = "Maximum 167 characters")]
        public string ACBranchName { get; set; }
        [StringLength(17, ErrorMessage = "Maximum 17 characters")]
        public string ACNo { get; set; }
        [StringLength(11, ErrorMessage = "Maximum 11 characters")]
        public string ACIFSCCode { get; set; }
        public DateTime? UpdateLog { get; set; }

        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
    }
}
