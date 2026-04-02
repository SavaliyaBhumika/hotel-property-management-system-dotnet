using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class ProjectTermCategoryModel
    {
        [Required]
        public string TermCategoryID { get; set; }
        public string CategoryName { get; set; }
        public string CategoryDetail { get; set; }

    }
}
