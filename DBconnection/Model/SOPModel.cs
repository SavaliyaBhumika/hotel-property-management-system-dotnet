using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SOPModel
    {
        public string SOPID {get; set;}
        public string CompanyID {get; set;}
        public string SOPType_Term {get; set;}
        [Required(ErrorMessage = "Name is Required.")]
        public string SOPName {get; set;}
        //[Required(ErrorMessage = "Detail is Required.")]
        public string SOPDetail {get; set;}
        public Int16 SeqNo {get; set;}
        public Int16 OrderNo {get; set;}
        public DateTime CreatedOn {get; set;}
        public string CreatedBy {get; set;}
        public DateTime UpdatedOn {get; set;}
        public string UpdatedBy {get; set;}
        public bool IsActive {get; set;}
        public DateTime? UpdateLog {get; set;}
        [Display(Name = "Module")]
        [Required(ErrorMessage = "{0} is Required.")]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "The Module field is required.")]
        public string Module_Term {get; set;}
        [Display(Name = "Menu Name")]
        [Required(ErrorMessage = "{0} is Required.")]
        public string MenuName {get; set;}
        public bool IsSynch {get; set;}
        public DateTime SynchOn {get; set;}
         public string jsonOldData { get; set; }

        public bool IsDefault { get; set; }
    }
}