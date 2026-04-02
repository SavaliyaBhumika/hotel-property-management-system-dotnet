using Dapper;
using DBconnection.Model;
using DBconnection.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DBconnection.Repository
{
    public class ControlNumberRepository
    {
        public static async Task<ApiResult> GetControlNumberList(ControlNumbersModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_ControlNumberID", value: model.ControlNumberID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_IdentityName", value: model.IdentityName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_PreFix", value: model.PreFix, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_Numbers", value: model.Numbers, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_PostFix", value: model.PostFix, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_IsActive", value: model.IsActive, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_SeqNo", value: model.SeqNo, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_IsSynch", value: model.IsSynch, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_SynchOn", value: model.SynchOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            var response = await BaseDataProvider.QueryAsync<ControlNumbersModel>("con_controlnumbers_GetList", parameters);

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

        public static async Task<ApiResult> UpdateControlNumber(ControlNumbersModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_ControlNumberID", value: model.ControlNumberID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PreFix", value: model.PreFix, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PostFix", value: model.PostFix, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Numbers", value: model.Numbers, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            var response = await BaseDataProvider.ExecuteAsync("con_ControlNumbers_Update", parameters);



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
