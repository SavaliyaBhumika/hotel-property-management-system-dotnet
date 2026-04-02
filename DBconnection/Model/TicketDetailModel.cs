using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class TicketDetailModel
    {
        public string TicketDetailID { get; set; }
        public string TicketID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AssignTo { get; set; }
        public string AssignType_Term { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public DateTime AssignOn { get; set; }
        public string Remarks { get; set; }
        public string AssignBy { get; set; }
        public string MiscExpenseBillID { get; set; }
        public decimal Amt { get; set; } = 0;
        public string OrderNo { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdateLog { get; set; }
        public int SeqNo { get; set; }
        public string AssignName { get; set; }
    }
}
