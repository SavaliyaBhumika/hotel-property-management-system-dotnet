using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class RoomAttributeModel
    {
        public string RoomID { get; set; }
        public string AttributeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int SeqNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime SynchOn { get; set; }
        public int OrderNo { get; set; }
    }
}
