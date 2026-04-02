using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchFolioVM : PaginationModel
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string FolioNo { get; set; }
        public string DisplayName { get; set; }
        public string RoomNo { get; set; }
        public string Status_Term { get; set; }
    }
}
