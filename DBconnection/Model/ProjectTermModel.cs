using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ProjectTermModel
    {
        public string TermID { get; set; }
        public string TermCategoryID { get; set; }

        [Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        [Required(ErrorMessage = "Term Code is Required.")]
        public string TermCode { get; set; }
        [Required(ErrorMessage = "Term Name is Required.")]
        public string TermName { get; set; }
        public string TermDetail { get; set; }
        public string HardCodeValue { get; set; }
        public string BackColor { get; set; }
        public string ForeColor { get; set; }
        public string iCon { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsDefaultSelected { get; set; }
        public string DefaultInput { get; set; }
         public string jsonOldData { get; set; }
    }
}
