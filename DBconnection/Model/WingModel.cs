using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class WingModel
    {
        public string WingID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int SeqNo { get; set; }
        public int OrderNo { get; set; }
        [Required(ErrorMessage = "Wing Name is Required.")]
        public string WingName { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Maping Wing Name is Required.")]
        public string MapWingName_Term { get; set; }
        public bool IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public int TotalRooms { get; set; }
        public int TotalOccupancy { get; set; }
        public string jsonOldData { get; set; }
    }
}
