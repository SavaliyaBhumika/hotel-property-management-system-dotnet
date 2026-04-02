using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ItemTaxJoinModel
    {
        public string ItemTaxID { get;set;}
        public string ItemID{ get;set;}
        public string TaxAcctID{ get;set;}
        public DateTime? AssignOn{ get;set;}
        public string AssignBy{ get;set;}
        public string CompanyID{ get;set;}
        public string PropertyID{ get;set;}
         
        [RegularExpression(@"^(?!0\d)\d{1,2}(\.\d{1,2})?$", ErrorMessage = "TAXRate between 0 to 100 number")]
        public Decimal TAXRate{ get;set;}
        public Boolean IsTaxFlat{ get;set;}
        public Int16 SeqNo{ get;set;}
        public Int16 OrderNo{ get;set;}
        public Boolean IsSynch{ get;set;}
        public DateTime SynchOn{ get;set;}
        public Boolean IsActive{ get;set;}
        public DateTime UpdateLog{ get;set;}

        public string ItemName {get; set;}
        public Decimal SalesPrice {get; set;}

        public string DisplayName { get; set;}
    }
}