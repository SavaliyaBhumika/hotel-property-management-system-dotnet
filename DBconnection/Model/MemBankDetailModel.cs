using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class MemBankDetailModel
    {
        public string MemBankDetailID { get; set; }
        public string MemberID { get; set; }
        public string CompanyID { get; set; }
        public string ACHolderName { get; set; }
        public string ACBankName { get; set; }
        public string ACBranchName { get; set; }
        public string ACNo { get; set; }
        public string ACIFSCCode { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int SeqNo { get; set; }
    }

    public class ReservationViewModel_MemBankDetailModel
    {
        public string MemBankDetailID { get; set; }
        public string MemberID { get; set; }
        public string CompanyID { get; set; }
        public string ACHolderName { get; set; }
        public string ACBankName { get; set; }
        public string ACBranchName { get; set; }
        public string ACNo { get; set; }
        public string ACIFSCCode { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public TimeSpan? UpdateLog { get; set; }
        public int SeqNo { get; set; }
    }
}
