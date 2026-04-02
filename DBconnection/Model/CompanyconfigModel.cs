using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class CompanyconfigModel
    {
        [Required]
        public string CompanyID { get; set; }
        [Required(ErrorMessage = "Select Date Format Required.")]
        public string DateFormat_Tern { get; set; }
        [Required(ErrorMessage = "Select Time Format Required.")]
        public string TimeFormat_Term { get; set; }
        [Required(ErrorMessage = "Select Currency  Required.")]
        public string Currency_Term { get; set; }
        //[Required(ErrorMessage = "This Company EMail  Required.")]
        public string CompanyEMailID { get; set; }
        public DateTime? UpdateLog { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public string jsonOldData { get; set; }

    }
}
