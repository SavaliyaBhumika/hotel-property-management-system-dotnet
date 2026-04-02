using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class UserAccessRightModel
    {
        public string UserID { get; set; }
        public string AccessRightID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public DateTime AssignOn { get; set; }
        public string AssignBy { get; set; }
        public bool IsSynch { get; set; }
        public DateTime SynchOn { get; set; }
    }
}

