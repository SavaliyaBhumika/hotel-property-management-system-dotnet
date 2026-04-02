namespace DBconnection.Model.ViewModel
{
    public class SearchAccountTaxVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string AcctID { get; set; }
        public string AcctTaxID { get; set; }
        public string TAXAcctID { get; set; }
        public string AccountPurpose_Term { get; set; }
        public string DisplayName { get; set; }
    }
}
