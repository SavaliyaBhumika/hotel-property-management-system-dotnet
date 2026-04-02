using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class FloorModel
    {
        public string FloorID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [Required(ErrorMessage = "Floor No is Required.")]
        public string FloorNo { get; set; }
        [Required(ErrorMessage = "MapFloor Name is Required.")]
        public string MapFloorName_Term { get; set; }
        public int OrderNo { get; set; }
        public int SeqNo { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }

        public bool IsCheckedFloor { get; set; }
        public string jsonOldData { get; set; }
    }
}
