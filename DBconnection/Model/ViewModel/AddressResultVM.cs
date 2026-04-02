using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{ 
    public class AddressResultVM : AddressModel
    {
        public bool IsActive { get; set; }
        public int SeqNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }

    }
}
