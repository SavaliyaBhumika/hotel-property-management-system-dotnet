using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ResMemberPreferencesModel:PaginationModel
    {
        public string PreferenceID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string RoomNo { get; set; }
        public string Preference_Term { get; set; }
        public string PreferenceDetail { get; set; }
        public DateTime? DateOfSubmit { get; set; }
        public string CreatedBy { get; set; }
        public bool? IsActive { get; set; }
        public TimeSpan? UpdateLog { get; set; }
        public int SeqNo { get; set; }
    }
}
