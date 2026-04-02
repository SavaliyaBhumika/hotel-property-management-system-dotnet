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
   public class hkpsectionsRepository
    {
        public static async Task<ApiResult> GethkpsectionsList(SearchhkpsectionsVM model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_HKPSectionID", value: model.HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionName", value: model.SectionName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
          
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<hkpsections>("hkp_hkpsections_GetList", parameters);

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

        public static async Task<ApiResult> Inserthkpsections(hkpsectionsViewModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.hkpsectionsmodel.SectionManagerID))
                model.hkpsectionsmodel.SectionManagerID = null;

            parameters.Add("p_CompanyID", value: model.hkpsectionsmodel.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.hkpsectionsmodel.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionName", value: model.hkpsectionsmodel.SectionName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionDetail", value: model.hkpsectionsmodel.SectionDetail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionManagerID", value: model.hkpsectionsmodel.SectionManagerID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_selectedHouseKeeperId", value: model.sectionhousekeepers.selectedHouseKeeperId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_selectedroomId", value: model.selectedroomId.selectedHouseKeeperroomid, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.hkpsectionsmodel.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_HKPSectionID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("hkp_hkpsections_Insert", parameters);


            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string HKPSectionID = parameters.Get<string>("p_HKPSectionID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = HKPSectionID;
            }
            return result;
        }

        public static async Task<ApiResult> Updatehkpsections(hkpsectionsViewModel model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.hkpsectionsmodel.HKPSectionID))
                model.hkpsectionsmodel.HKPSectionID = null;
            if (string.IsNullOrEmpty(model.hkpsectionsmodel.SectionName))
                model.hkpsectionsmodel.SectionName = null;
            if (string.IsNullOrEmpty(model.hkpsectionsmodel.SectionManagerID))
                model.hkpsectionsmodel.SectionManagerID = null;
            if (string.IsNullOrEmpty(model.sectionhousekeepers.selectedHouseKeeperId))
                model.sectionhousekeepers.selectedHouseKeeperId = null;
            if (string.IsNullOrEmpty(model.hkpsectionsmodel.SectionDetail))
                model.hkpsectionsmodel.SectionDetail = null;

            parameters.Add("p_HKPSectionID", value: model.hkpsectionsmodel.HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.hkpsectionsmodel.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.hkpsectionsmodel.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionName", value: model.hkpsectionsmodel.SectionName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionManagerID", value: model.hkpsectionsmodel.SectionManagerID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_selectedHouseKeeperId", value: model.sectionhousekeepers.selectedHouseKeeperId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_selectedroomId", value: model.selectedroomId.selectedHouseKeeperroomid, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionDetail", value: model.hkpsectionsmodel.SectionDetail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.hkpsectionsmodel.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.hkpsectionsmodel.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
           
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("hkp_hkpsections_Update", parameters);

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

        public static async Task<ApiResult> GethkpsectionsGetbyid(SearchhkpsectionsVM model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.SectionName))
                model.SectionName = null;

            parameters.Add("p_HKPSectionID", value: model.HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionName", value: model.SectionName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<hkpsections>("hkp_hkpsections_GetList", parameters);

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


        public static async Task<ApiResult> Deletehkpsections(String HKPSectionID, DateTime UpdateLog)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_HKPSectionID", value: HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("hkp_hkpsections_Delete", parameters);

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
        public static async Task<ApiResult> GethkpsectionsDropdown(hkpsectionsDropdownVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.HKPSectionID))
                model.HKPSectionID = null;

            if (string.IsNullOrEmpty(model.SectionManagerID))
                model.SectionManagerID = null;

            if (string.IsNullOrEmpty(model.UserType_Term))
                model.UserType_Term = null;

            parameters.Add("p_HKPSectionID", value: model.HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SectionManagerID", value: model.SectionManagerID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserType_Term", value: model.UserType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
          
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryMultipleAsync<hkpsectionsdynamicViewModel>("hkp_sectionsDropdownList", parameters);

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

        public static async Task<ApiResult> GethkpsectionroommappingDropdown(hkpsectionroommappingDropdownVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.HKPSectionID))
                model.HKPSectionID = null;

            if (string.IsNullOrEmpty(model.HKPSectionRoomID))
                model.HKPSectionRoomID = null;
          

            parameters.Add("p_HKPSectionID", value: model.HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HKPSectionRoomID", value: model.HKPSectionRoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
           

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("hkpsectionroommappingDropdownList", parameters);
            //var response = await BaseDataProvider.QueryMultipleAsync<hkpsectionroommappingViewModel>("hkpsectionroommappingDropdownList", parameters);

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
