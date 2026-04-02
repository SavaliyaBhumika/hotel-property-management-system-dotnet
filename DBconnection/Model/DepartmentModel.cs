using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class DepartmentModel
    {
        public string DepartmentID { get; set; }

        [Required(AllowEmptyStrings = false)]
        public string CompanyID { get; set; }

        [Required(ErrorMessage = "Department Code is Required.")]
        public string DepartmentCode { get; set; }

        [Required(ErrorMessage = "Department Name is Required.")]
        public string DepartmentName { get; set; }

        //[Required(AllowEmptyStrings = false)]
        public string DepartmentDetail { get; set; }

        public int OrderNo { get; set; }
        public int SeqNo { get; set; }
        public string HeadOfDeptID { get; set; }
        public int TotalEmployees { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? Updatelog { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
         public string jsonOldData { get; set; }

    }
}
