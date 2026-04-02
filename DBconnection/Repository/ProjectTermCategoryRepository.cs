using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DBconnection.Model;
using DBconnection.Services;

namespace DBconnection.Repository
{
    public class ProjectTermCategoryRepository
    {
        public static async Task<ApiResult> GetProjectTermCategoryById(String projectTermCategoryID)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("p_TermCategoryID", value: projectTermCategoryID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(0, 1, "", ""));


            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<ProjectTermCategoryResultVM>("con_Termcategory_GetList", parameters);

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

        public static async Task<ApiResult> GetProjectTermCategoryList(SearchProjectTermCategoryVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("p_TermCategoryID", value: null, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<ProjectTermCategoryResultVM>("con_Termcategory_GetList", parameters);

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
