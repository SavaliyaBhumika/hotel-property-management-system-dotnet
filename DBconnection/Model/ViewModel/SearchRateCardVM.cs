using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchRateCardVM : PaginationModel
    {
        public string RateID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string RateName { get; set; }
        public string MapRateName_Term { get; set; }
        public string RateDetail { get; set; }
        public string StayType_Term { get; set; }
        public string RateType_Term { get; set; }
        public DateTime? CheckInDate { get; set; }
        public bool? IsAvailableOnIRS { get; set; }
        public string RoomTypeID { get; set; }
    }
}
