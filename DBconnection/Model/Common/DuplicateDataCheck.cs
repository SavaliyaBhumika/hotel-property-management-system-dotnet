using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.Common
{
    public class DuplicateDataCheck
    {
        [MaxLength(1000)]
        public string FieldName { get; set; }
        public string PrimariKey { get; set; }
        public string ColumnName { get; set; }
    }
    public class ControlNumbers
    {
        [Key]
        public int ControlNumberID { get; set; }
        public string ControlNumberType_Term { get; set; }
        public string Prefix { get; set; }
        public string Postfix { get; set; }
        public int ControlNumber { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public bool IsActive { get; set; }
    }
}
