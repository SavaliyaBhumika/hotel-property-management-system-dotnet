using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ControlNumbersModel
    {
        public string ControlNumberID { get; set; }
        public string CompanyID { get; set; }
        public string IdentityName { get; set; }
        public string PreFix { get; set; }
        public int? Numbers { get; set; }
        public string PostFix { get; set; }
        public string PropertyID { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string jsonOldData { get; set; }
    }
}
