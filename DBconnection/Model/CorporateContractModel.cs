using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CorporateContractModel
    {
        public string CorporateContractID { get; set; }
        public string CorporateID { get; set; }
        public string RateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? AssignOn { get; set; }
        public string AssignBy { get; set; }
        public DateTime? DateOfExpiry { get; set; }
        public string Status_Term { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string ContractDocumentID { get; set; }
        public int SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public int? TotalBookings { get; set; }
    }
}
