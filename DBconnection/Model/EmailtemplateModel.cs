using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class EmailtemplateModel
    {
        public string EMailTemplateID { get; set; }
        public string EMailAccountID { get; set; }
        public string CompanyID { get; set; }
        [Required(ErrorMessage = "OperationType is Required.")]
       
        public string OperationType_Term { get; set; }
        public DateTime? AssignOn { get; set; }
        public string AssignBy { get; set; }
        [Required(ErrorMessage = "EMail Title is Required.")]
        public string EMailTitle { get; set; }
        [Required(ErrorMessage = "Descrition is Required.")]
        public string EMailBody { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }

        public List<EmailConfigResultVm> EmailConfig { get; set; }
         public string jsonOldData { get; set; }

    }
}
