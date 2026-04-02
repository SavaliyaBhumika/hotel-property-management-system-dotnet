using Common.Helpers;
using Dapper;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DBconnection.Repository
{
    public class UserRepository
    {
        public static async Task<ApiResult> GetUserList(SearchUserVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationType_Term", value: model.AssociationType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserType_Term", value: model.UserType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.Email, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserName", value: model.UserName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MobileNo", value: model.MobileNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.StatusTerm, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<UserModel>("usr_User_GetList", parameters);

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

        public static async Task<ApiResult> InsertUser(UserModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationType_Term", value: model.AssociationType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserType_Term", value: model.UserType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserName", value: model.UserName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Password", value: model.Password, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MobileNo", value: model.MobileNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_NextPasswordExpiredOn", value: model.NextPasswordExpiredOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayUserName", value: model.DisplayUserName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ProfileImage", value: model.ProfileImage, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DefaultPropertyID", value: model.DefaultPropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedOn", value: model.CreatedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_UserID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("usr_User_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string userId = parameters.Get<string>("p_UserID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = userId;
            }
            return result;
        }

        public static async Task<ApiResult> UpdateUser(UserModel model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            string strChkDataDuplication = BaseDataProvider.CheckDataDuplicationWithoutPropertyID("UserID", "usr_user", model.UserID, "CompanyID", model.CompanyID, "DisplayUserName", Convert.ToString(model.DisplayUserName).Trim(), "EMail", Convert.ToString(model.EMail).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("DisplayUserName"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("DisplayUserName", "DisplayUser Name");
                }
                if (strChkDataDuplication.Contains("EMail"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("EMail", "EMail");
                }

                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                return result;
            }

            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationType_Term", value: model.AssociationType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserType_Term", value: model.UserType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserName", value: model.UserName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Password", value: model.Password, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MobileNo", value: model.MobileNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_LastLoginDate", value: model.LastLoginDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_NextPasswordExpiredOn", value: model.NextPasswordExpiredOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayUserName", value: model.DisplayUserName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ProfileImage", value: model.ProfileImage, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DefaultPropertyID", value: model.DefaultPropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedOn", value: model.UpdatedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("usr_User_Update", parameters);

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

        public static async Task<ApiResult> DeleteUser(string userId, DateTime updateLog)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_UserID", value: userId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Updatelog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("usr_user_Delete", parameters);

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

        public static async Task<ApiResult> GetUserByID(SearchUserVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationType_Term", value: model.AssociationType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserType_Term", value: model.UserType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.Email, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserName", value: model.UserName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MobileNo", value: model.MobileNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.StatusTerm, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<UserModel>("usr_User_GetList", parameters);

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

        public static async Task<ApiResult> GetUserAccessRightList(string companyId,string accessRightId)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_AccessRightID", value: accessRightId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: companyId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(1, 100, null, null));

            var response = await BaseDataProvider.QueryAsync<dynamic>("usr_AccessRights_GetList", parameters);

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
        public static async Task<ApiResult> GetUserAccessRightInsert(UserAccessRightModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AccessRightID", value: model.AccessRightID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssignOn", value: model.AssignOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssignBy", value: model.AssignBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsSynch", value: model.IsSynch, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SynchOn", value: model.SynchOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("usr_UserAccessRights_Insert", parameters);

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
        public static async Task<ApiResult> selectedUserAccessRightList(string companyId, string accessRightId, string propertyId, string userId)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_UserID", value: userId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AccessRightID", value: accessRightId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: companyId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: propertyId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("usr_UserAccessRights_GetList", parameters);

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
        public static async Task<ApiResult> DeleteUserAccessRight(string userId,string propertyId)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_UserID", value: userId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: propertyId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("usr_useraccessrights_Delete", parameters);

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
    }
}
