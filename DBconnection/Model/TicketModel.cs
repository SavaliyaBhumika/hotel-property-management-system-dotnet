using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class TicketModel
    {
        public string TicketID { get; set; }
        public string TicketNo { get; set; }
        public string TicketTitle { get; set; }
        [Required(ErrorMessage = "TicketCategory is Required.")]
        public string TicketCategory_Term { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [Required(ErrorMessage = "TicketNote is Required.")]
        public string TicketNote { get; set; }
        public DateTime TicketDate { get; set; } = DateTime.Now;
        public string TicketBy { get; set; }
        [Required(ErrorMessage = "Ticket Generater is Required.")]
        public string TicketBy_Term { get; set; }
        [Required(ErrorMessage = "Ticket Status is Required.")]
        public string TicketStatus_Term { get; set; }
        [Required(ErrorMessage = "Ticket Priority is Required.")]
        public string Priority_Term { get; set; }
        public string ReservationID { get; set; }
        public string RoomID { get; set; }
        public string RoomTypeID { get; set; }
        public int TurnAroundTime { get; set; } = 0;
        public string TicketAssignTo { get; set; }
        public DateTime AssignOn { get; set; }
        public bool IsVarified { get; set; }
        public DateTime VarifiedOn { get; set; }
        public string VarifiedBy { get; set; }
        public string VarifyNote { get; set; }
        [Required(ErrorMessage = "Ticket Related is Required.")]
        public string IssueRelatedType_Term { get; set; }
        public string Location_Term { get; set; }
        public string RoomNo { get; set; }
        public bool IsActive { get; set; }
        public int SeqNo { get; set; }
        public String FileName { get; set; }
        public String Imagepath { get; set; }
    }
}
