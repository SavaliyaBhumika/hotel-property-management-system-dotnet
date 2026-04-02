using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class AttributesModel
    {
        public string AttributeID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int SeqNo { get; set; }
        [Required(ErrorMessage = "Attribute Name is Required.")]
        public string AttributeName { get; set; }
        [Required(ErrorMessage = "Attribute Detail is Required.")]
        public string AttributeDetail { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Mapping is Required.")]
        public string MapAttributeName_Term { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public int? OrderNo { get; set; }
        public bool IsAttributeChecked { get; set; }

        public List<ProjectTermModel> EmailConfig { get; set; }
         public string jsonOldData { get; set; }
    }
}
