using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class RoomFeatureModel
    {
        public string RoomID { get; set; }
        public string FeatureID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int SeqNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public int OrderNo { get; set; }
    }
}
