using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ReservationConfigModel
    {
        public string ResConfigID { get; set;}
            public string CompanyID  { get; set;}
            public string PropertyID { get; set;}
            public bool IsAllowedOverBooking { get; set;}
            public bool IsAllowedMoveRoom { get; set;}
            public bool IsAutoPostFirstChargeAtCheckIn { get; set;}
            public string DefaultRateID { get; set;}
            public string DefaultRoomTypeID { get; set;}
            public string DefaultMOP_Term { get; set;}
            public TimeSpan CheckInTime { get; set;}
            public TimeSpan CheckOutTime { get; set;}
            public int AutoRemindProvisionalBooking { get; set;}
            public int AutoRemindUnConfirmedReservation { get; set;}
            public int AutoRemindWaitingReservationOnRoomAvailable { get; set;}
            public bool IsAllowToAssignRoomToUnConfirmedReservation { get; set;}
            public bool IsGuestBankInformationRequired { get; set;}
            public bool IsAssignRoomOnReservation { get; set;}
            public bool IsShowDepositCompulsoryOnCheckIn { get; set;}
            public bool IsGuestIdentityCompulsoryOnCheckIn { get; set;}
            public bool IsWarnOnOverBooking { get; set;}
            public bool IsLatePaymentChargeApply { get; set;}
            public bool IsSynch { get; set;}
            public DateTime? SynchOn { get; set;}
        public string jsonOldData { get; set; }
    }
}