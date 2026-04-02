using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class SearchMiscExpenseBillVM : PaginationModel
    {
        public string MiscExpenseBillID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }

    public class SearchPurchaserenotsVM : PaginationModel
    {
        public string PRNID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }

    public class SearchPurchaseorderVM : PaginationModel
    {
        public string PurchaseOrderID { get; set; }
        public string CompanyID { get; set; }
    }

    public class SearchWarehouseVM : PaginationModel
    {
        public string WarehouseID { get; set; }
        public string CompanyID { get; set; }
    }

    public class SearchlocationsVM : PaginationModel
    {
        public string LocationID { get; set; }
        public string CompanyID { get; set; }
    }
}
