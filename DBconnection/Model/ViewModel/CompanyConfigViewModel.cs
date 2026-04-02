using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class CompanyConfigViewModel
    {
        public CompanyConfigViewModel()
        {
            DateFormat_Tern = new List<ProjectTermResultVM>();
            TimeFormat_Term = new List<ProjectTermResultVM>();
            Currency_Term = new List<ProjectTermResultVM>();
            configModel = new CompanyconfigResultVM();
        } 
        public List<ProjectTermResultVM> DateFormat_Tern { get; set; } 
        public List<ProjectTermResultVM> TimeFormat_Term { get; set; } 
        public List<ProjectTermResultVM> Currency_Term { get; set; }
        public CompanyconfigResultVM configModel { get; set; }

    }
}
