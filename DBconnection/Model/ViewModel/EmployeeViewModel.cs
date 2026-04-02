using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Common.Helpers;

namespace DBconnection.Model
{
    public class EmployeeViewModel
    {
        public EmployeeViewModel()
        {
            employee = new EmployeeModel();
            employeeList = new List<EmployeeModel>();
            userModel = new User();
            employeeAddress = new AddressModel();
            martialStatusList = Constants.GeneralDataList.MaritalStatus;
            genderList = Constants.GeneralDataList.Gender;
            bloodGroup = Constants.GeneralDataList.BloodGroup;
            designationList = new List<ProjectTermResultVM>();
            employmentTypeList = new List<ProjectTermResultVM>();
            departmentList = new List<DepartmentModel>();
            employeeDocuments = new List<DocumentModel>();
            userTypeList = new List<ProjectTermResultVM>();
        }
        public string activeTabName { get; set; }
        public EmployeeModel employee { get; set; }
        public User userModel { get; set; }
        public List<EmployeeModel> employeeList { get; set; }
        public List<String> genderList { get; set; }
        public List<String> bloodGroup { get; set; }
        public List<String> martialStatusList { get; set; }
        public List<DocumentModel> employeeDocuments { get; set; }
        public AddressModel employeeAddress { get; set; }
        public List<ProjectTermResultVM> designationList { get; set; }
        public List<ProjectTermResultVM> employmentTypeList { get; set; }
        public List<ProjectTermResultVM> userTypeList { get; set; }
        public List<DepartmentModel> departmentList { get; set; }
    }

    public class User
    {

        public string UserID { get; set; }

        public string CompanyID { get; set; }
        public string AssociationID { get; set; }
        public string AssociationType_Term { get; set; } 
        public string UserType_Term { get; set; }

         
        public string EMail { get; set; }
        public string UserName { get; set; }

         
        public string Password { get; set; }
         
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Password and Confirm Password must match.")]
        public string ConfirmPassword { get; set; }
        public string MobileNo { get; set; }
        public bool? IsDefault { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime? NextPasswordExpiredOn { get; set; }
        public string DisplayUserName { get; set; }
        public string ProfileImage { get; set; }
        public string DefaultPropertyID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public string Status_Term { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public string jsonOldData { get; set; }
    }
}
