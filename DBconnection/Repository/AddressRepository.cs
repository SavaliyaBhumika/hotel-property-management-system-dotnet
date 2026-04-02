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
    public class AddressRepository
    {
        public static async Task<ApiResult> GetAddressByID(SearchAddressVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_AddressID", value: model.AddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationType_Term", value: model.AssociationType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AddressType_Term", value: model.AddressType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<AddressResultVM>("mst_Address_GetList", parameters);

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

        public static async Task<ApiResult> InsertAddress(AddressModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AddressType_Term", value: model.AddressType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AddressTitle", value: model.AddressTitle, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Add1", value: model.Add1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Add2", value: model.Add2, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_LandMark", value: model.LandMark, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_City", value: model.City, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_State", value: model.State, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Country", value: model.Country, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ZipCode", value: model.ZipCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Phone1", value: model.Phone1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Lat", value: model.Lat, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Long1", value: model.Long1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationType_Term", value: model.AssociationType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_AddressID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("mst_Address_Insert", parameters);


            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            var addressID = parameters.Get<string>("p_AddressID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = addressID;
            }
            return result;
        }


        public static async Task<ApiResult> UpdateAddress(AddressModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_AddressID", value: model.AddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AddressType_Term", value: model.AddressType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AddressTitle", value: model.AddressTitle, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Add1", value: model.Add1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Add2", value: model.Add2, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_LandMark", value: model.LandMark, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_City", value: model.City, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_State", value: model.State, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Country", value: model.Country, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ZipCode", value: model.ZipCode, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Phone1", value: model.Phone1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Lat", value: model.Lat, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Long1", value: model.Long1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OrderNo", value: model.OrderNo, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsVarified", value: model.IsVarified, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VarifiedOn", value: model.VarifiedOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VarifiedBy", value: model.VarifiedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationType_Term", value: model.AssociationType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("mst_Address_Update", parameters);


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

        public static async Task<ApiResult> GetCompanyAddressByID(SearchAddressVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_AddressID", value: model.AddressID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationType_Term", value: model.AssociationType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AddressType_Term", value: model.AddressType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<AddressResultVM>("mst_Address_GetList", parameters);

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
