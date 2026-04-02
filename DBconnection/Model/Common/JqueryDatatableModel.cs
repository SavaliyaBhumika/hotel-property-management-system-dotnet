using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.Common
{
    public class JqueryDatatableModel
    {
        public int draw { get; set; }
        public int start { get; set; }
        public int length { get; set; }
        public int sortcol { get; set; }
        public string sortdir { get; set; }
        public string gloablsearch { get; set; }

    }
}
