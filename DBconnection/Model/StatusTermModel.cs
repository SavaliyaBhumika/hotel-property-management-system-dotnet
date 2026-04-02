using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class StatusTermModel
    {
        [Required]
        public string TableName { get; set; }
        [Required]
        public string UpdateColumnName { get; set; }
        [Required]
        public string UpdateColumnValue { get; set; }
        [Required]
        public string Primarykey { get; set; }
        [Required]
        public string PrimarykeyValue { get; set; }
    }
}
