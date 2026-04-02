using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ProjectTermResultVM : ProjectTermModel
    {
        public String CategoryName { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
        public int SeqNo { get; set; }
        public int OrderNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; } 
    }
}
