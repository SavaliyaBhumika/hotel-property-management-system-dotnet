using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class SearchAddressVM : PaginationModel
    {
        public string AddressID { get; set; }
         
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public string AddressType_Term { get; set; }
    }
}
