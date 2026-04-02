using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class NoticeViewModel
    {
        public NoticeViewModel()
        {
            Notice = new ResMemberNotice();
            SearchCheckInMemberVM = new List<dynamic>();
        }

        public ResMemberNotice Notice { get; set; }

        public List<dynamic> SearchCheckInMemberVM { get; set; }
    }
}
