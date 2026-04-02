using Common.Helpers;
using Dapper;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBconnection.Repository
{
    public class EmployeeRepository
    {
        public static async Task<ApiResult> GetEmployeeList(SearchEmployeeVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_EmployeeID", value: model.EmployeeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DepartmentID", value: model.DepartmentID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<EmployeeModel>("mst_employee_GetList", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = response;
            }
            return result;
        }

        public static async Task<ApiResult> InsertEmployee(EmployeeModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();


            string strChkDataDuplication = BaseDataProvider.CheckDataDuplicationWithoutPropertyID("EmployeeID", "mst_employee", model.EmployeeID, "CompanyID", model.CompanyID, "EmployeeCode", Convert.ToString(model.EmployeeCode).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("EmployeeCode"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("EmployeeCode", "Employee Code");
                }
               

                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                result.StatusValueCode = 1;
                return result;
            }

            parameters.Add("p_EmployeeCode", value: model.EmployeeCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FName", value: model.FName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MName", value: model.MName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_LName", value: model.LName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DepartmentID", value: model.DepartmentID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsSystemUser", value: model.IsSystemUser, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Gender_Term", value: model.Gender_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Designation_Term", value: model.Designation_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DateOfJoining", value: model.DateOfJoining, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DateOfLeaving", value: model.DateOfLeaving, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BloodGroup_Term", value: model.BloodGroup_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MaritalStatu_Term", value: model.MaritalStatu_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PresentAddressID", value: model.PresentAddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PermenantAddressID", value: model.PermenantAddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsDocumentUploaded", value: model.IsDocumentUploaded, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsDocumentVarified", value: model.IsDocumentVarified, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DocumentVarifiedOn", value: model.DocumentVarifiedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DocumentVarifiedBy", value: model.DocumentVarifiedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReasonForLeaving_Term", value: model.ReasonForLeaving_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MobileNo", value: model.MobileNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PhoneNo", value: model.PhoneNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ExtNo", value: model.ExtNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EmployementType_Term", value: model.EmployementType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ProfilePic", value: model.ProfilePic, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsActive", value: model.IsActive, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedOn", value: model.CreatedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedOn", value: model.UpdatedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_EmployeeID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("mst_Employee_Insert", parameters);


            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string EmployeeID = parameters.Get<string>("p_EmployeeID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = EmployeeID;
            }
            return result;
        }

        public static async Task<ApiResult> UpdateEmployee(EmployeeModel model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            string strChkDataDuplication = BaseDataProvider.CheckDataDuplicationWithoutPropertyID("EmployeeID", "mst_employee", model.EmployeeID, "CompanyID", model.CompanyID, "EmployeeCode", Convert.ToString(model.EmployeeCode).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("EmployeeCode"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("EmployeeCode", "Employee Code");
                }


                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                result.StatusValueCode = 1;
                return result;
            }

            parameters.Add("p_EmployeeID", value: model.EmployeeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EmployeeCode", value: model.EmployeeCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FName", value: model.FName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MName", value: model.MName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_LName", value: model.LName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DepartmentID", value: model.DepartmentID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsSystemUser", value: model.IsSystemUser, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Gender_Term", value: model.Gender_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Designation_Term", value: model.Designation_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DateOfJoining", value: model.DateOfJoining, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DateOfLeaving", value: model.DateOfLeaving, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BloodGroup_Term", value: model.BloodGroup_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MaritalStatu_Term", value: model.MaritalStatu_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PresentAddressID", value: model.PresentAddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PermenantAddressID", value: model.PermenantAddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsDocumentUploaded", value: model.IsDocumentUploaded, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsDocumentVarified", value: model.IsDocumentVarified, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DocumentVarifiedOn", value: model.DocumentVarifiedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DocumentVarifiedBy", value: model.DocumentVarifiedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReasonForLeaving_Term", value: model.ReasonForLeaving_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MobileNo", value: model.MobileNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PhoneNo", value: model.PhoneNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ExtNo", value: model.ExtNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EmployementType_Term", value: model.EmployementType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ProfilePic", value: model.ProfilePic, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedOn", value: model.UpdatedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("mst_Employee_Update", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = response;
            }
            return result;
        }

        public static async Task<ApiResult> DeleteEmployee(String EmployeeId, DateTime updateLog)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_EmployeeID", value: EmployeeId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Updatelog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("mst_Employee_Delete", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = response;
            }
            return result;
        }

        public static async Task<ApiResult> GetEmployeeByID(SearchEmployeeVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_EmployeeID", value: model.EmployeeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DepartmentID", value: model.DepartmentID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<EmployeeModel>("mst_employee_GetList", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = response;
            }
            return result;
        }




        public static async Task<ApiResult> InsertEmployeeDetail(EmployeeViewModel model)
        {
            string statusTerm = clsCommon.GetEnumDescription(Enums.StatusTerm.Active); 
            var employeeSPResult = await InsertEmployee(model.employee);

            if (employeeSPResult != null)
            {
                if (employeeSPResult.Success)
                {
                    string insertedEmployeeID = employeeSPResult.Data;
                    model.employee.EmployeeID = insertedEmployeeID;

                    #region implement user record
                    if (model.employee.IsSystemUser)
                    {
                        var user = new UserModel();

                        user.AssociationID = insertedEmployeeID;
                        user.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);
                        user.Status_Term = statusTerm;
                        user.Password = Utilities.Encrypt(model.userModel.Password, Constants.EncryptionKey);
                        user.DisplayUserName = model.employee.DisplayName; 
                        user.CompanyID = model.userModel.CompanyID;
                        user.ConfirmPassword = model.userModel.ConfirmPassword;
                        user.CreatedBy = model.userModel.CreatedBy; 
                        user.DefaultPropertyID = model.userModel.DefaultPropertyID; 
                        user.EMail = model.userModel.EMail;
                        user.IsActive = model.userModel.IsActive;
                        user.IsDefault = model.userModel.IsDefault;
                        user.IsSynch = model.userModel.IsSynch; 
                        user.MobileNo = model.userModel.MobileNo;
                        user.ProfileImage = model.userModel.ProfileImage;
                        user.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                        user.UserID = model.userModel.UserID;
                        user.UserName = model.userModel.UserName;
                        user.UserType_Term = model.userModel.UserType_Term; 

                        var userSPResult = UserRepository.InsertUser(user).Result;
                        if (userSPResult != null)
                        {
                            if (!userSPResult.Success)
                            {
                                employeeSPResult.Success = false;
                                employeeSPResult.Message = userSPResult.Message;
                            }
                        }
                    }
                    #endregion

                    #region implement Address
                    if (employeeSPResult.Success)
                    {
                        model.employeeAddress.AssociationID = insertedEmployeeID;
                        model.employeeAddress.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);
                        model.employeeAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.OfficeAddress);
                        var officeAddressSPResult = AddressRepository.InsertAddress(model.employeeAddress).Result;
                        if (officeAddressSPResult != null)
                        {
                            if (!officeAddressSPResult.Success)
                            {
                                employeeSPResult.Success = false;
                                employeeSPResult.Message = officeAddressSPResult.Message;
                            }
                            else
                            {
                                if (model.employeeAddress.IsSamePermanentAddress)
                                {
                                    model.employeeAddress.AddressType_Term = clsCommon.GetEnumDescription(Enums.AddressTypeTerm.PermenantAddress);
                                    var permanentAddressSPResult = AddressRepository.InsertAddress(model.employeeAddress).Result;
                                    if (permanentAddressSPResult != null)
                                    {
                                        if (!permanentAddressSPResult.Success)
                                        {
                                            employeeSPResult.Success = false;
                                            employeeSPResult.Message = permanentAddressSPResult.Message;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion

                }
            }
            else
            {
                employeeSPResult.Success = false;
                employeeSPResult.Message = employeeSPResult.Message;
            }

            return employeeSPResult;
        }

        public static async Task<ApiResult> UpdateEmployeeDetail(EmployeeViewModel model)
        {
            string statusTerm = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
            //     model.employee.EmployementType_Term = 
            var employeeSPResult = await UpdateEmployee(model.employee);

            if (employeeSPResult != null)
            {
                if (employeeSPResult.Success)
                {
                    #region implement user record

                    var user = new UserModel();

                    user.AssociationID = model.employee.EmployeeID;
                    user.AssociationType_Term = clsCommon.GetEnumDescription(Enums.AssociationTypeTerm.EMPLOYEE);
                    user.Status_Term = statusTerm;
                    user.CompanyID = model.userModel.CompanyID;
                    user.DisplayUserName = model.employee.DisplayName;
                    model.userModel.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Active);
                    user.UserType_Term = model.userModel.UserType_Term;
                    user.UserName = model.userModel.UserName;
                    user.ProfileImage = model.userModel.ProfileImage;
                    user.MobileNo = model.employee.MobileNo;
                    user.EMail = model.userModel.EMail;
                    if (!string.IsNullOrEmpty(model.employee.UserID))
                    {
                        if (!model.employee.IsSystemUser)
                        {   //update or block user
                            model.userModel.Status_Term = clsCommon.GetEnumDescription(Enums.StatusTerm.Block);
                        } 
                        //update user
                        user.Password = Utilities.Encrypt(model.userModel.Password, Constants.EncryptionKey);
                        user.ConfirmPassword = user.Password; 
                        user.CreatedBy = model.userModel.CreatedBy; 
                        user.DefaultPropertyID = model.userModel.DefaultPropertyID;
                        user.IsActive = model.userModel.IsActive;
                        user.IsDefault = model.userModel.IsDefault;
                        user.IsSynch = model.userModel.IsSynch;
                        user.Status_Term = model.userModel.Status_Term;
                        user.UserID = model.userModel.UserID;
                        user.UpdateLog = model.userModel.UpdateLog;

                        var userSPResult = UserRepository.UpdateUser(user).Result;
                        if (userSPResult != null)
                        {
                            if (!userSPResult.Success)
                            {
                                employeeSPResult.Success = false;
                                employeeSPResult.Message = userSPResult.Message;
                            }
                        }
                    }
                    else
                    {
                        //insert user  
                        user.Password = Utilities.Encrypt(model.userModel.Password, Constants.EncryptionKey);  
                        var userSPResult = UserRepository.InsertUser(user).Result;
                        if (userSPResult != null)
                        {
                            if (!userSPResult.Success)
                            {
                                employeeSPResult.Success = false;
                                employeeSPResult.Message = userSPResult.Message;
                            }
                        }
                    }
                    #endregion
                      
                }
            }
            else
            {
                employeeSPResult.Success = false;
                employeeSPResult.Message = employeeSPResult.Message;
            }

            return employeeSPResult;
        }

    }
}
