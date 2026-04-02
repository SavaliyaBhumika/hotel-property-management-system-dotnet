using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ContactModel
    {
        public string ContactID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Tern { get; set; }  
        public string Phone1 { get; set; }
        public string ExtensionNo { get; set; }
        public string MobileNo { get; set; } 
        public string RelationType_Term { get; set; }
        public string Signatory { get; set; }
        public int OrderNo { get; set; }
        public int SeqNo { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string Status_Term { get; set; } 
        public string ContactAddressID { get; set; }
        public string PermanentAddressID { get; set; }


        [Required(ErrorMessage = "Contact Name is Required.")]
        public string ContactName { get; set; }
        [Required(ErrorMessage = "EMail is Required.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress] 
        public string EMail { get; set; }
      
        public string DesignationType_Term { get; set; }
        public string DepartmentName { get; set; }
    }
}
