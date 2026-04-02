using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace DBconnection.Model
{
    public class PropertyViewModel
    {
        public PropertyViewModel()
        {
            proprtyModel = new PropertyModel();
            propertyAddress = new AddressResultVM();
            propertyDocuments = new List<DocumentModel>();
            propertyContactDetail = new ContactModel();
        } 
        public   PropertyModel proprtyModel { get; set; }
        public AddressResultVM propertyAddress { get; set; }
        public List<DocumentModel> propertyDocuments { get; set; }

        public ContactModel propertyContactDetail { get; set; }

    }
    public class PropertyResultVM : PropertyModel
    { 
         
        //public AddressResultVM PropertyAddress { get; set; } = new AddressResultVM();

        //public IList<DocumentResultVM> PropertyDocuments { get; set; } = new List<DocumentResultVM>();

        //public ContactModel ContactDetail { get; set; }
         
    }
}
