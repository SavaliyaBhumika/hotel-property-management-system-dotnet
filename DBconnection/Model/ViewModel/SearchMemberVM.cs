using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchMemberVM : PaginationModel
    {
        public string MemberID { get; set; }
        public string CompanyID { get; set; }
        public string MemberType_Term { get; set; }
        public string Nationality_Term { get; set; }
        public string Gender_Term { get; set; }
        public string Status_Term { get; set; }
        public string MobileNo { get; set; }
        public string MobileNo2 { get; set; }
        public string EMail { get; set; }
        public string SearchText { get; set; }
    }
    public class SearchMemberUserVM
    {
        public string MemberID { get; set; }
        public string CompanyID { get; set; }
        public string MemberType_Term { get; set; }
        public string Nationality_Term { get; set; }
        public string Gender_Term { get; set; }
        public string Status_Term { get; set; }
        public string MobileNo { get; set; }
        public string MobileNo2 { get; set; }
        public string EMail { get; set; }
        public string SearchText { get; set; }
        public string OTPNumber { get; set; }
        
    }
}
