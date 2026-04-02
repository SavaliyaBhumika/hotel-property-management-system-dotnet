using Dapper;
using DBconnection.Model;
using DBconnection.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DBconnection.Repository
{
    public class RoleRightsRepository
    {
        public static async Task<ApiResult> InsertRoleRights(List<RoleRightModel> lstRoleRight)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_UserRoleRightList", value: JsonConvert.SerializeObject(lstRoleRight), dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            var response = await BaseDataProvider.ExecuteAsync("usr_RoleRightList_Insert", parameters);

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
            }
            return result;
        }

        public static async Task<ApiResult> GetRoleRightByID(SearchRoleRightVM input)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("p_RoleID", value: input.RoleID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RightID", value: input.RightID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(input.PageNum, input.PageSize, input.SortColumn, input.SortDirection));
            var response = await BaseDataProvider.ExecuteAsync("usr_roleright_GetList", parameters);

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
            }
            return result;
        }

        public static async Task<ApiResult> UpdateRoleRights(List<RoleRightModel> lstRoleRight)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_UserRoleRightList", value: JsonConvert.SerializeObject(lstRoleRight), dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            var response = await BaseDataProvider.ExecuteAsync("usr_RoleRightList_Update", parameters);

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
            }
            return result;
        }

        public static RoleCheckModel GetRoleDataByMenuNameAndRoleID(string ModuleName_Term, string MenuName, string RoleID, string CompanyID,string propertyId,string UserId)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("p_ModuleName_Term", value: ModuleName_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MenuName", value: MenuName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoleID", value: RoleID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: propertyId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: UserId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            RoleCheckModel response = BaseDataProvider.QuerySingleOrDefault<RoleCheckModel>("usr_roleright_GetRoleDataByMenuNameAndRoleID_New", parameters);

            return response;
        }
    }
}
