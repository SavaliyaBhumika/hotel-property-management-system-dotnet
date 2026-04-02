using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class RoomTypeDepositModel
    {
        public string RoomTypeID {get; set;}
        public string DepositID {get; set;}
        public string CompanyID {get; set;}
        public string PropertyID {get; set;}
        public Decimal DepositAmt {get; set;}
        public Boolean IsDepositAmtFlat {get; set;}
        public Int16 SeqNo {get; set;}
        public Int16 OrderNo {get; set;}
        public Boolean IsActive {get; set;}
        public string UpdatedBy {get; set;}
        public DateTime UpdatedOn {get; set;}
    }
}