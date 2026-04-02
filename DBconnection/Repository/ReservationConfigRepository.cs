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
    public class ReservationConfigRepository
    {
        public static async Task<ApiResult> GetReservationConfig(ReservationConfigVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
      
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            var response = await BaseDataProvider.QuerySingleOrDefaultAsync<ReservationConfigViewModel>("res_reservationconfig_GetList", parameters);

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

        public static async Task<ApiResult> UpdateReservationConfig(ReservationConfigModel model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_ResConfigID", value: model.ResConfigID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAllowedOverBooking", value: model.IsAllowedOverBooking, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAllowedMoveRoom", value: model.IsAllowedMoveRoom, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAutoPostFirstChargeAtCheckIn", value: model.IsAutoPostFirstChargeAtCheckIn, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DefaultRateID", value: model.DefaultRateID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DefaultRoomTypeID", value: model.DefaultRoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DefaultMOP_Term", value: model.DefaultMOP_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckInTime", value: model.CheckInTime, dbType: System.Data.DbType.Time, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckOutTime", value: model.CheckOutTime, dbType: System.Data.DbType.Time, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AutoRemindProvisionalBooking", value: model.AutoRemindProvisionalBooking, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AutoRemindUnConfirmedReservation", value: model.AutoRemindUnConfirmedReservation, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AutoRemindWaitingReservationOnRoomAvailable", value: model.AutoRemindWaitingReservationOnRoomAvailable, dbType: System.Data.DbType.Int32, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAllowToAssignRoomToUnConfirmedReservation", value: model.IsAllowToAssignRoomToUnConfirmedReservation, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsGuestBankInformationRequired", value: model.IsGuestBankInformationRequired, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsAssignRoomOnReservation", value: model.IsAssignRoomOnReservation, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsShowDepositCompulsoryOnCheckIn", value: model.IsShowDepositCompulsoryOnCheckIn, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsGuestIdentityCompulsoryOnCheckIn", value: model.IsGuestIdentityCompulsoryOnCheckIn, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsWarnOnOverBooking", value: model.IsWarnOnOverBooking, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsLatePaymentChargeApply", value: model.IsLatePaymentChargeApply, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsSynch", value: model.IsSynch, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SynchOn", value: model.SynchOn, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("res_reservationconfig_Update", parameters);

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