using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class MobileLogindetails
    {
        public string MemberID { get; set; }
        public string DisplayName { get; set; }
        public string MobileNo { get; set; }
        public string EMail { get; set; }
        public string ReservationID { get; set; }
        public string ReservationNo { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string RoomNo { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
    }
    public class Mobilereslist
    {
        public string ReservationID { get; set; }
        public string ReservationNo { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string MemberID { get; set; }
        public string RoomTypeID { get; set; }
        public string RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public DateTime ActualCheckInDate { get; set; }
        public DateTime ActualCheckOutDate { get; set; }
        public string RoomNo { get; set; }
        public string MemberName { get; set; }
        public string RoomTypeName { get; set; }
        public string FolioBalance { get; set; }
        public string PropertyName { get; set; }
        public string CompanyName { get; set; }
        public string MemberFolioID { get; set; }
        public string InvoiceID { get; set; }

    }

    public class MobileUpdateProfile
    {
        public string MemberID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EMail { get; set; }
        public string DisplayName { get; set; }
    }
    public class MobileTransactionUnbill
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string FolioID { get; set; }
    }

    public class Mobilenotice
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public string NoticeType_Term { get; set; }

    }
    public class MobilenoticeInsert
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }
        public string MemberID { get; set; }
        public DateTime DateOfIssue { get; set; }
        public DateTime? ActionDate { get; set; }
        public string NoticeType_Term { get; set; }
        public string Note { get; set; }


    }
    public class MobileUnbille
    {
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ReservationID { get; set; }

    }
    public class MobileInvoice
    {
        public string CompanyID { get; set; }
        public string ReservationID { get; set; }
        //public string FolioID { get; set; }

    }

    public class MobileDocument
    {
        public string AssociattionID { get; set; }
        public string DocumentTitle { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public IFormFile DocumentFile { get; set; }

    }



    public class MobileComplaintsList
    {
        public string TicketTitle { get; set; }
        public string IssueRelatedType_Term { get; set; }
        //public string MemberID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string TicketNote { get; set; }
        public string Priority_Term { get; set; }
        public List<IFormFile> ComplainFiles { get; set; }
      //  public String FileName { get; set; }
       // public String Imagepath { get; set; }

    }


    public class HouseKeepingScheduleRes
{
        public string Date { get; set; }
        public string Type { get; set; }


}
}
