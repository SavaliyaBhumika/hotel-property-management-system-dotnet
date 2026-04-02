using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SearchUserVM : PaginationModel
    {
        public string UserID { get; set; }
        [Required]
        public string CompanyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }        
        public string UserType_Term { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string MobileNo { get; set; }
        public string StatusTerm { get; set; }
    }
}
