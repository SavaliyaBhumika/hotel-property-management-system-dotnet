using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SOPVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string SOPID {get; set;}
        public string SOPType_Term { get; set;}
        public string SOPName {get; set;}
        public string Module_Term { get; set;}
        public string MenuName { get; set;}

    }
}