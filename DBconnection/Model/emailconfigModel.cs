using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class EmailconfigModel
    {
        public string EMailAccountID { get; set; }

        [Required(AllowEmptyStrings = false)]
        public string CompanyID { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Email field is Required.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string EMail { get; set; }
        public string DomainName { get; set; }

        public string SMTPAddress { get; set; }
        public string IncomingMailServer { get; set; }

        [Required(ErrorMessage = "Outgoing Mail Server is Required.")]
        public string OutgoingMailServer { get; set; }

        [Required(ErrorMessage = "UserName is Required.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is Required.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Port Number is Required.")]
        public string PortNo { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string IsSynch { get; set; }
        public string SynchOn { get; set; }
         public string jsonOldData { get; set; }
    }
}
