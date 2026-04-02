using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class LostFoundViewModel
    {
        public LostFoundViewModel()
        {
            LostFound = new LostFoundModel();
            LostFoundTypeTerm = new List<ProjectTermResultVM>();
        }

        public LostFoundModel LostFound { get; set; }
        public List<ProjectTermResultVM> LostFoundTypeTerm { get; set; }
    }
}
