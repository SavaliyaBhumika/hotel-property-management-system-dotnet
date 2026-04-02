using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class SearchhkpsectionsVM : PaginationModel
    {
        public string HKPSectionID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string SectionName { get; set; }
    }
}
