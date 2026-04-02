using System;

namespace DBconnection.Model
{
    public class ToDaysStatusModel
    {
        public string TermID { get; set; }
        public string TermCategoryID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string TermCode { get; set; }
        public string TermName { get; set; }
        public string TermDetail { get; set; }
        public bool? IsDafault { get; set; }
        public string HardCodeValue { get; set; }
        public string BackColor { get; set; }
        public string ForeColor { get; set; }
        public string iCon { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int? SeqNo { get; set; }
        public int? OrderNo { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool? IsDefaultSelected { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string DefaultInput { get; set; }
    }
}
