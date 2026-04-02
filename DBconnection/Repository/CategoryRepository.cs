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
    public class CategoryRepository
    {

        public static async Task<ApiResult> GetCategoryList(SearchCategoryVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CategoryID", value: model.CategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryName", value: model.CategoryName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefCategoryID", value: model.RefCategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<CategoryModel>("mst_category_GetList", parameters);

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

        public static async Task<ApiResult> InsertCategory(CategoryModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            string strChkDataDuplication = BaseDataProvider.CheckDataDuplication("CategoryID", "mst_category", model.CategoryID, "CompanyID", model.CompanyID, "PropertyID", model.PropertyID, "Code", Convert.ToString(model.Code).Trim(), "CategoryName", Convert.ToString(model.CategoryName).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("Code"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("Code", "Code");
                }

                if (strChkDataDuplication.Contains("CategoryName"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("CategoryName", "Category Name");
                }

                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                result.StatusValueCode = 1;
                return result;
            }

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Code", value: model.Code, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryName", value: model.CategoryName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MapCategoryName_Term", value: model.MapCategoryName_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryDetail", value: model.CategoryDetail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefCategoryID", value: model.RefCategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_CategoryID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("mst_category_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string CategoryID = parameters.Get<string>("p_CategoryID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = CategoryID;
            }
            return result;
        }

        public static async Task<ApiResult> UpdateCategory(CategoryModel model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            string strChkDataDuplication = BaseDataProvider.CheckDataDuplication("CategoryID", "mst_category",model.CategoryID, "CompanyID", model.CompanyID, "PropertyID", model.PropertyID, "Code", Convert.ToString(model.Code).Trim(), "CategoryName", Convert.ToString(model.CategoryName).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("Code"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("Code", "Code");
                }

                if (strChkDataDuplication.Contains("CategoryName"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("CategoryName", "Category Name");
                }

                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                result.StatusValueCode = 1;
                return result;
            }

            parameters.Add("p_CategoryID", value: model.CategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Code", value: model.Code, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryName", value: model.CategoryName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MapCategoryName_Term", value: model.MapCategoryName_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryDetail", value: model.CategoryDetail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefCategoryID", value: model.RefCategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsSynch", value: model.IsSynch, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SynchOn", value: model.SynchOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OrderNo", value: model.OrderNo, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("mst_category_Update", parameters);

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

        public static async Task<ApiResult> DeleteCategory(String CategoryId, DateTime updateLog)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CategoryID", value: CategoryId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Updatelog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("mst_category_Delete", parameters);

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

        public static async Task<ApiResult> GetCategoryByID(SearchCategoryVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CategoryID", value: model.CategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CategoryName", value: model.CategoryName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefCategoryID", value: model.RefCategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<CategoryViewModel>("mst_category_GetList", parameters);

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
