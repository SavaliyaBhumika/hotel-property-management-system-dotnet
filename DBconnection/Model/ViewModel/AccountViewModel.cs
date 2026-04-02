using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace DBconnection.Model
{
    public class AccountViewModel
    {
        public AccountViewModel()
        {
            account = new AccountModel();

            accountParentGroupList = new List<SelectListItem>();
            accountGroupList = new List<SelectListItem>();
            accountPurposeList = new List<SelectListItem>();
            accountTaxList = new List<AccountTaxlistModel>();
        }
        //public string activeTabName { get; set; }
        public AccountModel account { get; set; }

        public List<SelectListItem> accountParentGroupList { get; set; }
        public List<SelectListItem> accountGroupList { get; set; }
        public List<SelectListItem> accountPurposeList { get; set; }
        public List<AccountTaxlistModel> accountTaxList { get; set; }
    }


}
public class SubAccountList
{
    public SubAccountList()
    {
        subaccountGroupList = new List<SelectListItem>();
    }
    public List<SelectListItem> subaccountGroupList { get; set; }
}

public class AccountTaxlistModel
{
    public string AccountName { get; set; }
    public bool IsCheckedTaxes { get; set; }
    public string AcctID { get; set; }
    public decimal TAXRate { get; set; }
}
