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
    public class RoomRepository
    {
        public static async Task<ApiResult> GetRoomList(SearchRoomVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_RoomID", value: model.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomNo", value: model.RoomNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefRoomID", value: model.RefRoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_WingID", value: model.WingID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FloorID", value: model.FloorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BedType_Term", value: model.BedType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CurrentStatus_Term", value: model.CurrentStatus_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAvailableOnIRS", value: model.IsAvailableOnIRS, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<RoomsModel>("pro_rooms_GetList", parameters);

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

        public static async Task<ApiResult> InsertRoom(RoomsModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            string strChkDataDuplication = BaseDataProvider.CheckDataDuplication("RoomID", "pro_rooms", model.RoomID, "CompanyID", model.CompanyID, "PropertyID", model.PropertyID, "RoomNo", Convert.ToString(model.RoomNo).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("RoomNo"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("RoomNo", "Room No");
                }

                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                result.StatusValueCode = 1;
                return result;
            }

            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomNo", value: model.RoomNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefRoomID", value: model.RefRoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_WingID", value: model.WingID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FloorID", value: model.FloorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_LocationDetail", value: model.LocationDetail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Thumbnail", value: model.Thumbnail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OrderNo", value: model.OrderNo, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_KeyNo", value: model.KeyNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ExtensionNo", value: model.ExtensionNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MaxAdults", value: model.MaxAdults, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MaxChilds", value: model.MaxChilds, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HKPSectionID", value: model.HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MinimalHKPDays_Term", value: model.MinimalHKPDays_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FullHKPDays_Term", value: model.FullHKPDays_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DataLog1", value: model.DataLog1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DataLog2", value: model.DataLog2, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_InvestorID", value: model.InvestorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyRegistrationID", value: model.PropertyRegistrationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RegistrationNo", value: model.RegistrationNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAvailableOnIRS", value: model.IsAvailableOnIRS, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BedNo", value: model.NoOfBeds, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_RoomID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("pro_rooms_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string RoomID = parameters.Get<string>("p_RoomID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = RoomID;
            }
            return result;
        }

        public static async Task<ApiResult> UpdateRoom(RoomsModel model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            string strChkDataDuplication = BaseDataProvider.CheckDataDuplication("RoomID", "pro_rooms", model.RoomID, "CompanyID", model.CompanyID, "PropertyID", model.PropertyID, "RoomNo", Convert.ToString(model.RoomNo).Trim());

            if (!string.IsNullOrEmpty(strChkDataDuplication))
            {
                if (strChkDataDuplication.Contains("RoomNo"))
                {
                    strChkDataDuplication = strChkDataDuplication.Replace("RoomNo", "Room No");
                }

                result.Success = false;
                result.Message = string.Format("{0} {1}", strChkDataDuplication, "Already Exists");
                result.StatusValueCode = 1;
                return result;
            }

            parameters.Add("p_RoomID", value: model.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomNo", value: model.RoomNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefRoomID", value: model.RefRoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_WingID", value: model.WingID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FloorID", value: model.FloorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_LocationDetail", value: model.LocationDetail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Thumbnail", value: model.Thumbnail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CurrentStatus_Term", value: model.CurrentStatus_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OrderNo", value: model.OrderNo, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_KeyNo", value: model.KeyNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ExtensionNo", value: model.ExtensionNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_HKPSectionID", value: model.HKPSectionID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MinimalHKPDays_Term", value: model.MinimalHKPDays_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FullHKPDays_Term", value: model.FullHKPDays_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DataLog1", value: model.DataLog1, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DataLog2", value: model.DataLog2, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_InvestorID", value: model.InvestorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsSynch", value: model.IsSynch, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SynchOn", value: model.SynchOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyRegistrationID", value: model.PropertyRegistrationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RegistrationNo", value: model.RegistrationNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAvailableOnIRS", value: model.IsAvailableOnIRS, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BedNo", value: model.NoOfBeds, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("pro_rooms_Update", parameters);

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

        public static async Task<ApiResult> DeleteRoom(String RoomID, DateTime updateLog)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_RoomID", value: RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Updatelog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("pro_rooms_Delete", parameters);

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

        public static async Task<ApiResult> GetRoomByID(SearchRoomVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_RoomID", value: model.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomNo", value: model.RoomNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefRoomID", value: model.RefRoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_WingID", value: model.WingID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FloorID", value: model.FloorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BedType_Term", value: model.BedType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CurrentStatus_Term", value: model.CurrentStatus_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAvailableOnIRS", value: model.IsAvailableOnIRS, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<RoomsModel>("pro_rooms_GetList", parameters);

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
        public static async Task<ApiResult> GetBedList(string RoomID)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_RoomID", value: RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(1, 100, null, null));

            var response = await BaseDataProvider.QueryAsync<RoomsModel>("pro_rooms_GetBedList", parameters);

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


        public static async Task<ApiResult> GetCalculateAllVacantRoom(SearchCalculateAllVacantRoomVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckInDate", value: model.CheckInDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckOutDate", value: model.CheckOutDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("pro_Room_CalculateAllVacantRoom", parameters);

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

        public static async Task<ApiResult> GetAllVacantRoom(SearchGetAllVacantRoomVM model)
        {
            var result = new ApiResult();
            if (string.IsNullOrEmpty(model.ReservationIDs))
                model.ReservationIDs = null;

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckInDate", value: model.CheckInDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckOutDate", value: model.CheckOutDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsForTotal", value: model.IsForTotal, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationIDs", value: model.ReservationIDs, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("res_reservation_GetAllVacantRoom", parameters);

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

        public static async Task<ApiResult> GetAllRoomList(SearchRoomVM input)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_RoomTypeID", value: input.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomID", value: input.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: input.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: input.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<RoomsModel>("pro_rooms_GetAllList", parameters);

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
        public static async Task<ApiResult> SetBedActive(SearchRoomVM input)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_RoomID", value: input.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: input.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: input.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("pro_rooms_SetIsActive", parameters);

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
