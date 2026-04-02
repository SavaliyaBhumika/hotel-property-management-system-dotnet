using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CounterModel
    {
        public string CounterID { get; set; }
        public string TransactionPointID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string Location_Term { get; set; }
        public string CounterDetail { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? Updatelog { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public int SeqNo { get; set; }
        public string CounterNo { get; set; }
        public string TransactionPointName { get; set; }
        public string MapTransPointName_Term { get; set; }
        public string UserID { get; set; }
        public bool? IsDefault { get; set; } = false;

    }
}
