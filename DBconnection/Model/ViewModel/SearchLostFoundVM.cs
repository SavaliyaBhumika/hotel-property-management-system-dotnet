using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchLostFoundVM : PaginationModel    
    {
        public string LostFoundID { get; set; }        public string CompanyID { get; set; }        public string PropertyID { get; set; }        public string ItemName { get; set; }        public string ItemType_Term { get; set; }        public string ColorOfItem_Term { get; set; }        public string WhereLost { get; set; }        public string WhereFound { get; set; }        public DateTime? ReportedOn { get; set; }        public string Status_Term { get; set; }    }
}
