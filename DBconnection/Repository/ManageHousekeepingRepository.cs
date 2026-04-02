using Common.Helpers;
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
   public class ManageHousekeepingRepository
    {
        public static async Task<ApiResult> GetManageHousekeepingList(SearchManageHousekeepingVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.ReservationID))
                model.ReservationID = null;

            if (string.IsNullOrEmpty(model.RoomID))
                model.RoomID = null;

            if (string.IsNullOrEmpty(model.HKPType_Term))
                model.HKPType_Term = null;

            if (string.IsNullOrEmpty(model.CleanType_Term))
                model.CleanType_Term = null;

            if (string.IsNullOrEmpty(model.RoomStatus_Term))
                model.RoomStatus_Term = null;

            if (string.IsNullOrEmpty(model.HKPSectionID))
                model.HKPSectionID = null;

            if (string.IsNullOrEmpty(model.HouseKeeperID))
                model.HouseKeeperID = null;

            if (string.IsNullOrEmpty(model.HKPStatus_Term))
                model.HKPStatus_Term = null;

            if (string.IsNullOrEmpty(model.WingID))
                model.WingID = null;

            if (string.IsNullOrEmpty(model.FloorID))
                model.FloorID = null;

            if (string.IsNullOrEmpty(model.RoomTypeID))
                model.RoomTypeID = null;



            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomID", value: model.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HKPType_Term", value: model.HKPType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CleanType_Term", value: model.CleanType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomStatus_Term", value: model.RoomStatus_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_StartDate", value: model.StartDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EndDate", value: model.EndDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HKPSectionID", value: model.HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HouseKeeperID", value: model.HouseKeeperID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HKPStatus_Term", value: model.HKPStatus_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_WingID", value: model.WingID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FloorID", value: model.FloorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_UpdateLog", value: model.Updatelog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("hkp_HouseKeeping_Schedule", parameters);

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


        public static async Task<ApiResult> hkpMarkasClean(SearchhkpMarkasCleanVm model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.CompanyID))
                model.CompanyID = null;

            if (string.IsNullOrEmpty(model.PropertyID))
                model.PropertyID = null;
            if (string.IsNullOrEmpty(model.HKPReservationID))
                model.HKPReservationID = null;



            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HKPReservationID", value: model.HKPReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.Updatelog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_MenuText", value: model.MenuText, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);


            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            
            var response = await BaseDataProvider.ExecuteAsync("hkp_Mark_as_Clean", parameters);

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



        public static async Task<ApiResult> UpdateselectHousekeeper(HkpSelectHousekeeper model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.AssignHouseKeeper.CompanyID))
                model.AssignHouseKeeper.CompanyID = null;

            if (string.IsNullOrEmpty(model.AssignHouseKeeper.PropertyID))
                model.AssignHouseKeeper.PropertyID = null;
            if (string.IsNullOrEmpty(model.AssignHouseKeeper.HKPReservationID))
                model.AssignHouseKeeper.HKPReservationID = null;
            if (string.IsNullOrEmpty(model.AssignHouseKeeper.HouseKeeperID))
                model.AssignHouseKeeper.HouseKeeperID = null;

            parameters.Add("p_CompanyID", value: model.AssignHouseKeeper.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.AssignHouseKeeper.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HKPReservationID", value: model.AssignHouseKeeper.HKPReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_HouseKeeperID", value: model.AssignHouseKeeper.HouseKeeperID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("P_HKPDate", value: model.AssignHouseKeeper.HKPDate, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
           // parameters.Add("P_HKPDate", value: clsCommon.ConvertDateInDbDateFormat(Convert.ToDateTime(model.AssignHouseKeeper.HKPDate)), dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);



            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("hkp_Update_Select_Houeskeeper", parameters);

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
