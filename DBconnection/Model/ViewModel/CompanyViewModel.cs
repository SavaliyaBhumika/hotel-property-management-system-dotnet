using DBconnection.Model.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CompanyViewModel
    {
        public CompanyViewModel()
        {
            company = new CompanyModel();
            companyAddress = new List<AddressResultVM>();
            companyDocuments = new List<DocumentModel>();
            companyContactDetail = new ContactModel();
            organizationTypeList = new List<ProjectTermResultVM>();
            businessDomainList = new List<ProjectTermResultVM>();
        }
        public CompanyModel company { get; set; }
        public List<AddressResultVM> companyAddress { get; set; }
        public List<DocumentModel> companyDocuments { get; set; }
        public ContactModel companyContactDetail { get; set; }

        public List<ProjectTermResultVM> organizationTypeList { get; set; }
        public List<ProjectTermResultVM> businessDomainList { get; set; } 
    }
    public class CompanyListModel
    {
        public CompanyListModel()
        {
            companylist = new List<CompanyModel>(); 
        }
        public List<CompanyModel> companylist { get; set; } 
    }

    public class AddressViewModel
    {
        public bool IsActive { get; set; }
        public int SeqNo { get; set; }
        public bool IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }

        public string AddressID { get; set; }

        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string AddressType_Term { get; set; }

        public string AddressTitle { get; set; } 
        public string Add1 { get; set; } 
        public string Add2 { get; set; }
        public string LandMark { get; set; } 
        public string City { get; set; } 
        public string State { get; set; } 
        public string Country { get; set; } 
        public string ZipCode { get; set; }
        public string Phone1 { get; set; }
        public string Lat { get; set; }
        public string Long1 { get; set; }
        public DateTime? UpdateLog { get; set; }
        public int OrderNo { get; set; }
        public bool IsVarified { get; set; }
        public string VarifiedBy { get; set; }
        public DateTime? VarifiedOn { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; }
        public bool IsSamePermanentAddress { get; set; }

    }

    public class CompanyResultVM : CompanyModel
    {
    }
}
