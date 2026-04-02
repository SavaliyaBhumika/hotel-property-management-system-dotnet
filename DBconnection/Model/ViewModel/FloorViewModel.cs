using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class FloorViewModel : FloorModel
    {
        public FloorViewModel()
        {
            MapFloorName = new List<ProjectTermResultVM>();
        }
        public List<ProjectTermResultVM> MapFloorName { get; set; }


    }
    public class MonthlyReservationExtendData
    {
        public MonthlyReservationExtendData()
        {
            discountData = new DiscountsModel();
            blockDateRateData = new List<Reservation_ResBlockDateRateModel>();
            resServiceData = new List<Reservation_ResServiceModel>();
        }
        public DiscountsModel discountData { get; set; }
        public List<Reservation_ResBlockDateRateModel> blockDateRateData { get; set; }
        public List<Reservation_ResServiceModel> resServiceData { get; set; }
    }
}
