using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchItemVM : PaginationModel
    {        
        public string ItemID { get; set; } 
        public string Code { get; set; }
        public string ItemName { get; set; }        
        public string MapItemName_Term { get; set; }
        public string ItemType_Term { get; set; }
        public string Status_Term { get; set; }
        public string BarcodeText { get; set; }
        public string CategoryID { get; set; }
        public string Location_Term {get; set;}
    }
}
