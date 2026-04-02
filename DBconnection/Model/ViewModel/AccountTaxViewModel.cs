using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace DBconnection.Model
{
    public class AccountTaxViewModel
    {
        public AccountTaxViewModel()
        {

            account = new AccountModel();
            accountTax = new AccountTaxModel();
            accountGroupList = new List<SelectListItem>();
            ParentAccountList = new List<SelectListItem>();
            //accountTaxList = new List<AccountTaxModel>();
            subAccountList = new List<SelectListItem>();
        }
        //public string activeTabName { get; set; }

        public AccountModel account { get; set; }
        public AccountTaxModel accountTax { get; set; }
        public List<SelectListItem> accountGroupList { get; set; }
        public List<SelectListItem> ParentAccountList { get; set; }
        public List<SelectListItem> subAccountList { get; set; }
        //public List<AccountTaxModel> accountTaxList { get; set; }
    }


    public class AccountTaxList
    {
        public AccountTaxList()
        {
            accountTaxList = new List<AccountTaxModel>();
        }
        public List<AccountTaxModel> accountTaxList { get; set; }
    }
}

