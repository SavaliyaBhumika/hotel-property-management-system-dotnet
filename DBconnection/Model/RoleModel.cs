using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class RoleModel
    {
        public string RoleID { get; set; }
        [Required(ErrorMessage = "User Type is Required.")]
        public string UserType_Term { get; set; }

        [Required(ErrorMessage = "Role Type is Required.")]
        public string RoleType_Term { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "This field is Required.")]
        public string CompanyID { get; set; }
        public bool IsDafault { get; set; }

        [Required(ErrorMessage = "Role Code is Required.")]
        [StringLength(7, MinimumLength = 1)]
        public string RoleCode { get; set; }
        [Required(ErrorMessage = "Role Name is Required.")]
        [StringLength(121)]
        public string RoleName { get; set; }
        [Required(ErrorMessage = "Role Detail is Required.")]
        [StringLength(3270)]
        public string RoleDetail { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public int SeqNo { get; set; }
        public int OrderNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime SynchOn { get; set; }
        public bool? IsActive { get; set; }
        public DateTime Updatelog { get; set; }
        
        public string PropertyID { get; set; }
        public string jsonOldData { get; set; }
    }
}
