using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Common.Helpers;
using Dapper;
using DBconnection.Model;
using DBconnection.Services;

namespace DBconnection.Repository
{
    public class EmailConfigRepository
    {
        public static async Task<ApiResult> GetEmailConfigList(SearchEmailConfigVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_EMailAccountID", value: model.EMailAccountID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<EmailConfigResultVm>("con_EmailConfig_GetList", parameters);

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
        //public static async Task<ApiResult> GetEmailConfigByID(SearchEmailConfigVM model)
        //{
        //    var result = new ApiResult();

        //    DynamicParameters parameters = new DynamicParameters();

        //    parameters.Add("p_EMailAccountID", value: model.EMailAccountID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
        //    parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
        //    parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
        //    parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

        //    var response = await BaseDataProvider.QueryAsync<EmailTemplateResultVM>("con_EmailConfig_GetList", parameters);

        //    var isError = parameters.Get<Int16?>("op_IsError");
        //    var errorMessage = parameters.Get<string>("op_ErrorMessage");

        //    if (isError != null && isError == 1)
        //    {
        //        result.Success = false;
        //        result.Message = errorMessage;
        //    }
        //    else
        //    {
        //        result.Success = true;
        //        result.Message = string.Empty;
        //        result.Data = response;
        //    }
        //    return result;
        //}

        public static async Task<ApiResult> InsertEmailConfig(EmailConfigResultVm model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
            string strChkDataDuplication = BaseDataProvider.CheckDataDuplicationWithoutPropertyID("EMailAccountID", "con_emailconfig", model.EMailAccountID, "CompanyID", model.CompanyID, "EMail", Convert.ToString(model.EMail).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("EMail"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("EMail", "EMail");
                }


                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                result.StatusValueCode = 1;
                return result;
            }

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DomainName", value: model.DomainName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SMTPAddress", value: model.SMTPAddress, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IncomingMailServer", value: model.IncomingMailServer, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OutgoingMailServer", value: model.OutgoingMailServer, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserName", value: model.UserName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Password", value: model.Password, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PortNo", value: model.PortNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedOn", value: Utilities.GetUTCDateTime(), dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input); 
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_EMailAccountID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("con_EmailConfig_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string emailAccountID = parameters.Get<string>("p_EMailAccountID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = emailAccountID;
            }
            return result;
        }

        public static async Task<ApiResult> UpdateEmailConfig(EmailConfigResultVm model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();
            string strChkDataDuplication = BaseDataProvider.CheckDataDuplicationWithoutPropertyID("EMailAccountID", "con_emailconfig", model.EMailAccountID, "CompanyID", model.CompanyID, "EMail", Convert.ToString(model.EMail).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("EMail"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("EMail", "EMail");
                }


                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                result.StatusValueCode = 1;
                return result;
            }

            parameters.Add("p_EMailAccountID", value: model.EMailAccountID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DomainName", value: model.DomainName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SMTPAddress", value: model.SMTPAddress, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IncomingMailServer", value: model.IncomingMailServer, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OutgoingMailServer", value: model.OutgoingMailServer, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);            
            parameters.Add("p_UserName", value: model.UserName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Password", value: model.Password, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PortNo", value: model.PortNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedOn", value: Utilities.GetUTCDateTime(), dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Updatelog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("con_EmailConfig_Update", parameters);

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

        public static async Task<ApiResult> DeleteEmailConfig(String emailAccountId, DateTime updateLog)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_EMailAccountID", value: emailAccountId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Updatelog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("con_EmailConfig_Delete", parameters);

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

        public static async Task<ApiResult> GetEmailConfigByID(SearchEmailConfigVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_EMailAccountID", value: model.EMailAccountID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<EmailConfigResultVm>("con_EmailConfig_GetList", parameters);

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
