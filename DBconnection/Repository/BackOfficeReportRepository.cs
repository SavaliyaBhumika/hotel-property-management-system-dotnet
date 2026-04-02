using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DBconnection.Model;
using DBconnection.Services;

namespace DBconnection.Repository
{
    public class BackOfficeReportRepository
    {
        public static async Task<ApiResult> AccountLedgerReport(SearchAccountLedgerReportVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.CompanyID))
                model.CompanyID = null;

            if (string.IsNullOrEmpty(model.PropertyID))
                model.PropertyID = null;

            if (string.IsNullOrEmpty(model.CounterID))
                model.CounterID = null;

            if (string.IsNullOrEmpty(model.ReservationID))
                model.ReservationID = null;

            if (string.IsNullOrEmpty(model.UserID))
                model.UserID = null;

            if (string.IsNullOrEmpty(model.FolioID))
                model.FolioID = null;

            if (string.IsNullOrEmpty(model.AcctID))
                model.AcctID = null;

            if (string.IsNullOrEmpty(model.ItemID))
                model.ItemID = null;

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_StartDate", value: model.StartDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EndDate", value: model.EndDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AcctID", value: model.AcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ItemID", value: model.ItemID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<AccountLedgerReportModel>("rpt_ACCLedgerReport", parameters);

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

        public static async Task<ApiResult> TrialBalanceReport(string companyId)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: companyId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<TrialBalanceReportViewModel>("rpt_AccTrialBalanceReport", parameters);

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

        public static async Task<ApiResult> AccountLedgerReportDDL(SearchAccountLedgerReportVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.CompanyID))
                model.CompanyID = null;

            if (string.IsNullOrEmpty(model.PropertyID))
                model.PropertyID = null;

            if (string.IsNullOrEmpty(model.CounterID))
                model.CounterID = null;

            if (string.IsNullOrEmpty(model.ReservationID))
                model.ReservationID = null;

            if (string.IsNullOrEmpty(model.UserID))
                model.UserID = null;

            if (string.IsNullOrEmpty(model.FolioID))
                model.FolioID = null;

            if (string.IsNullOrEmpty(model.AcctID))
                model.AcctID = null;

            if (string.IsNullOrEmpty(model.ItemID))
                model.ItemID = null;

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_StartDate", value: model.StartDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EndDate", value: model.EndDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryMultipleAsync<AccountLedgerReportViewModel>("rpt_ACCLedgerReport_GetAllList", parameters);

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
