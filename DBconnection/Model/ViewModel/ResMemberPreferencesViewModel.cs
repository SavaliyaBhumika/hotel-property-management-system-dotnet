using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class ResMemberPreferencesViewModel : ResMemberPreferencesModel
    {
        public ResMemberPreferencesViewModel()
        {
            MemberPreferencesTerm = new List<ProjectTermResultVM>();
        }

        public List<ProjectTermResultVM> MemberPreferencesTerm { get; set; }
    }
}
