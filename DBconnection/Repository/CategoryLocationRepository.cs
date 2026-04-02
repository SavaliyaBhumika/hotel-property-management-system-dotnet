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
    public class CategoryLocationRepository
    {
        public static async Task<ApiResult> GetCategoryLocationList(SearchCategoryLocationVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CategoryLocationID", value: model.CategoryLocationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryID", value: model.CategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransactionPointID", value: model.TransactionPointID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<CategoryLocationModel>("mst_categorylocation_GetList", parameters);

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

        public static async Task<ApiResult> InsertCategoryLocation(CategoryLocationModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CategoryID", value: model.CategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransactionPointID", value: model.TransactionPointID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Location_Term", value: model.Location_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssignBy", value: model.AssignBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_CategoryLocationID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("mst_categorylocation_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string CategoryLocationID = parameters.Get<string>("p_CategoryLocationID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = CategoryLocationID;
            }
            return result;
        }

        public static async Task<ApiResult> UpdateCategoryLocation(CategoryLocationModel model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CategoryLocationID", value: model.CategoryLocationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryID", value: model.CategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransactionPointID", value: model.TransactionPointID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Location_Term", value: model.Location_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssignOn", value: model.AssignOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssignBy", value: model.AssignBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsSynch", value: model.IsSynch, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SynchOn", value: model.SynchOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("mst_categorylocation_Update", parameters);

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

        public static async Task<ApiResult> DeleteCategoryLocation(SearchCategoryLocationVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CategoryLocationID", value: model.CategoryLocationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryID", value: model.CategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransactionPointID", value: model.TransactionPointID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("mst_categorylocation_Delete", parameters);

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

        public static async Task<ApiResult> GetCategoryLocationByID(SearchCategoryLocationVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CategoryLocationID", value: model.CategoryLocationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryID", value: model.CategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransactionPointID", value: model.TransactionPointID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<CategoryLocationModel>("mst_categorylocation_GetList", parameters);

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