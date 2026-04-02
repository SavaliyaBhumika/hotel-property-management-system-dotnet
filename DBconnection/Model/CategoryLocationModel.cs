using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CategoryLocationModel
    {
        public string CategoryLocationID { get; set; }
        public string CategoryID { get; set; }
        public string TransactionPointID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string Location_Term { get; set; }
        public DateTime? AssignOn { get; set; }
        public string AssignBy { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public int? SeqNo { get; set; }
    }
}
