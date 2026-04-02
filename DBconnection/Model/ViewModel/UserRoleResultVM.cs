using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class UserRoleResultVM
    {
        public int RowNumber { get; set; }
        public string UserRoleID { get; set; }
        public string UserID { get; set; }
        public string RoleID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime? AssignOn { get; set; }
        public string AssignBy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime UpdateLog { get; set; }
        public string SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string AccessRightID { get; set; }
        public string UserName { get; set; }
        public string RoleName { get; set; }
        public string RoleDetail { get; set; }
        public string PropertyName { get; set; }
        public int TotalBeds { get; set; }
        public int TotalOccupancy { get; set; }
    }
}
