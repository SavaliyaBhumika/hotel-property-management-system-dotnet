using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
   public class ReservationConfigViewModel: ReservationConfigModel
    {
        public ReservationConfigViewModel()
        {
            DefaultMOPTerm = new List<ProjectTermResultVM>();
            rateCardList = new List<RateCardModel>();
            roomTypeList = new List<RoomTypesModel>();
        }

        [Required(AllowEmptyStrings = false, ErrorMessage = "The DateFormat field is required.")]
        public List<ProjectTermResultVM> DefaultMOPTerm { get; set; }
        public List<RateCardModel> rateCardList { get; set; }
        public List<RoomTypesModel> roomTypeList { get; set; }

    }
}
