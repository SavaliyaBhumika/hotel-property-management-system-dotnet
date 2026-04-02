using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace DBconnection.Model
{
    public class UserRoleModel
    {
        public string UserRoleID { get; set; }
        [Required]
        public string UserID { get; set; }
        public string RoleID { get; set; }
        [Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? AssignOn { get; set; }
        public string AssignBy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime UpdateLog { get; set; }
        public int SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string AccessRightID { get; set; }
        public string PropertyName { get; set; }

        public bool IsDeletedUserRole { get; set; }  //its use for temporary variable use in view of user role model
    }
}
