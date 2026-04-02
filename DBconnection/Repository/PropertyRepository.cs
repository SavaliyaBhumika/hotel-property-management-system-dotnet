using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DBconnection.Model;
using DBconnection.Services;
using Common.Helpers;
using Microsoft.AspNetCore.Http;
using System.Globalization;

namespace DBconnection.Repository
{
    public class PropertyRepository
    {
        public static async Task<ApiResult> GetPropertyList(SearchPropertyModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyCode", value: model.PropertyCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<PropertyResultVM>("pro_Property_GetList", parameters);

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

        public static async Task<ApiResult> InsertProprety(PropertyModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            string strChkDataDuplication = BaseDataProvider.CheckDataDuplicationWithoutPropertyID("PropertyID", "pro_property", model.PropertyID, "CompanyID", model.CompanyID, "PropertyCode", Convert.ToString(model.PropertyCode).Trim(), "PropertyName", Convert.ToString(model.PropertyName).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("PropertyCode"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("PropertyCode", "Property Code");
                }
                if (strChkDataDuplication.Contains("PropertyName"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("PropertyName", "Property Name");
                }

                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                return result;
            }

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SeqNo", value: model.SeqNo, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyCode", value: model.PropertyCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyName", value: model.PropertyName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AddressID", value: model.AddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PrimaryContactID", value: model.PrimaryContactID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PhoneNo1", value: model.PhoneNo1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PhoneNo2", value: model.PhoneNo2, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MobileNo", value: model.MobileNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_URL", value: model.URL, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyPageURL", value: model.PropertyPageURL, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedOn", value: Utilities.GetUTCDateTime(), dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Logo", value: model.Logo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SBArea", value: model.SBArea, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CarpedArea", value: model.CarpedArea, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Thumbnail", value: model.Thumbnail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ActivatedOn", value: Utilities.GetUTCDateTime(), dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ActivatedBy", value: model.ActivatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DBConnectionID", value: model.DBConnectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DBName", value: model.DBName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OrderNo", value: model.OrderNo, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_PropertyID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("pro_Property_Insert", parameters);


            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string propertyID = parameters.Get<string>("p_PropertyID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = propertyID;
            }
            return result;
        }

        public static async Task<ApiResult> UpdateProprety(PropertyModel model)
        {
            var result = new ApiResult(); 
            DynamicParameters parameters = new DynamicParameters();

            string strChkDataDuplication = BaseDataProvider.CheckDataDuplicationWithoutPropertyID("PropertyID", "pro_property",model.PropertyID, "CompanyID", model.CompanyID, "PropertyCode", Convert.ToString(model.PropertyCode).Trim(), "PropertyName", Convert.ToString(model.PropertyName).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("PropertyCode"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("PropertyCode", "Property Code");
                }
                if (strChkDataDuplication.Contains("PropertyName"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("PropertyName", "Property Name");
                }

                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                return result;
            }

            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SeqNo", value: model.SeqNo, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyCode", value: model.PropertyCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyName", value: model.PropertyName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AddressID", value: model.AddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PrimaryContactID", value: model.PrimaryContactID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PhoneNo1", value: model.PhoneNo1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PhoneNo2", value: model.PhoneNo2, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MobileNo", value: model.MobileNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EMail", value: model.EMail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_URL", value: model.URL, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyPageURL", value: model.PropertyPageURL, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedOn", value: Utilities.GetUTCDateTime(), dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Logo", value: model.Logo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsDocumentVarified", value: model.IsDocumentVarified, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VarifiedOn", value: model.ActivatedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VarifiedBy", value: model.ActivatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SBArea", value: model.SBArea, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CarpedArea", value: model.CarpedArea, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TotalRooms", value: model.TotalRooms, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TotalBeds", value: model.TotalBeds, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TotalOccupancy", value: model.TotalOccupancy, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TotalADR", value: model.TotalADR, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Thumbnail", value: model.Thumbnail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ActivatedOn", value: model.ActivatedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ActivatedBy", value: model.ActivatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DBConnectionID", value: model.DBConnectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DBName", value: model.DBName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OrderNo", value: model.OrderNo, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Updatelog", value:    model.Updatelog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("pro_Property_Update", parameters);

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

        public static async Task<ApiResult> DeleteProprety(String propertyId, DateTime updateLog)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PropertyID", value: propertyId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Updatelog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("pro_Property_Delete", parameters);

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


        public static async Task<ApiResult> GetPropertyByID(SearchPropertyModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyCode", value: model.PropertyCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DisplayName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<PropertyResultVM>("pro_Property_GetList", parameters);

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

        public static async Task<ApiResult> GetPropertyByNameWithCode(SearchPropertyModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyCode", value: model.PropertyCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyName", value: model.DisplayName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyName", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
          
            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<PropertyResultVM>("pro_Property_GetList", parameters);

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
