using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
   public class Purchaserequestnote
    {
       public string PRNID { get; set; }
        public string PRNNo { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [Required(ErrorMessage = "RequestedOn is Required.")]
        public DateTime RequestedOn { get; set; }
        public string RequestedBy { get; set; }
        [Required(ErrorMessage = "Location is Required.")]
        public string Location_Term { get; set; }
        public string PRNNote { get; set; }
        public string PRNStatus_Term { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime ApprovedOn { get; set; }
        [Required(ErrorMessage = "Priority is Required.")]
        public string Priority_Term { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        
    }
}
