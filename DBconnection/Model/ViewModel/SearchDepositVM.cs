using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchDepositVM : PaginationModel
    {
        public string DepositID { get; set; }        
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string DepositName { get; set; }
        public string MapDepositName_Term { get; set; }
        public string DepositType_Term { get; set; }
    }

    public class SearchGetReservationDepositListVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string FolioID { get; set; }
        public string TransactionType_Term { get; set; }
    }
}
