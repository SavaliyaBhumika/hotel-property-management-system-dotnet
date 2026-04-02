using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class ResMemberLaundry_DetailModel
    {
        public string MemberLaundry_DetailID { get; set; }
        public string MemberLaundryID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int? ItemID { get; set; }
        public int? Qty { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TAX { get; set; }
        public string PostingAcctID { get; set; }
        public decimal? Total { get; set; }
        public bool? IsActive { get; set; }
        public int SeqNo { get; set; }
    }
}
