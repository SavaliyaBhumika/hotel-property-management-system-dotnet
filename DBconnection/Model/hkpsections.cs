using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
  public  class hkpsections
    {
        public string HKPSectionID { get; set; }
        [Required(ErrorMessage = "Section Name is Required.")]
        public string SectionName { get; set; }
        public string SectionDetail { get; set; }
        //[Required(ErrorMessage = "Section Manager is Required.")]
        public string SectionManagerID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }

        public string TotalRoomAssigns { get; set; }
        public string TotalHouseKeepers { get; set; }
        public string AvgTimePerRoom { get; set; }
        public bool IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int SeqNo { get; set; }

        public string jsonOldData { get; set; }

    }
}
