using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class BlockRoomModel 
    {
        public string BlockRoomID { get; set; }
        public string PropertyID { get; set; }
        public string CompanyID { get; set; }
        [Required(ErrorMessage = "Room Type is Required.")]
        public string RoomTypeID { get; set; }
        [Required(ErrorMessage = "Room No is Required.")]
        public string RoomID { get; set; }
        public string ParentRoomID { get; set; }
        [Required(ErrorMessage = "Date is Required.")]
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string BlockedBy { get; set; }
        public DateTime? BlockedOn { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        [Required(ErrorMessage = "Reason is Required.")]
        public string CausesOfBlock { get; set; }
        public bool? IsActive { get; set; }
        public int? SeqNo { get; set; }

    }
}
