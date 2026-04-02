using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DBconnection.Model
{
    public class AccountLedgerReportViewModel
    {
        public AccountLedgerReportViewModel()
        {
            //AccountLedgerModel = new List<AccountLedgerReportModel>();
            propertyList = new List<SelectListItem>();
            counterList = new List<SelectListItem>();
            reservationList = new List<SelectListItem>();
            accountList = new List<SelectListItem>();
            userList = new List<SelectListItem>();
            folioList = new List<SelectListItem>();
            itemList = new List<SelectListItem>();

        }

        //public List<AccountLedgerReportModel> AccountLedgerModel { get; set; }
        public List<SelectListItem> propertyList { get; set; }
        public List<SelectListItem> counterList { get; set; }
        public List<SelectListItem> reservationList { get; set; }
        public List<SelectListItem> accountList { get; set; }
        public List<SelectListItem> userList { get; set; }
        public List<SelectListItem> folioList { get; set; }
        public List<SelectListItem> itemList { get; set; }
        //public DateTime StartDate { get; set; }
        //public DateTime EndDate { get; set; }
    }


}
