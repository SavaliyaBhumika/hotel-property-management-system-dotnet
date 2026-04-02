using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class PaginationModel  : DefaultCompanyModel
    {
        public int PageNum { get; set; }

        [System.ComponentModel.DefaultValue(1)]
        public int PageSize { get; set; }
        
        public string SortColumn { get; set; }
        public string SortDirection { get; set; }
    }
}
