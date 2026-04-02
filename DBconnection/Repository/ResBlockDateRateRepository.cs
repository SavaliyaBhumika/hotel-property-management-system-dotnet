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
    public class ResBlockDateRateRepository
    {
        public static async Task<ApiResult> Insert(ResBlockDateRateModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_RateID", value: model.RateID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BlockDate", value: model.BlockDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomRate", value: model.RoomRate, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TAX", value: model.TAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PostingAcctID", value: model.PostingAcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FoodCharges", value: model.FoodCharges, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FoodTAX", value: model.FoodTAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MaintenanceCharges", value: model.MaintenanceCharges, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MaintenanceTAX", value: model.MaintenanceTAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomID", value: model.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomNo", value: model.RoomNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeName", value: model.RoomTypeName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReRouteFolioID", value: model.ReRouteFolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RateCardRate", value: model.RateCardRate, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DiscountID", value: model.DiscountID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DiscountAmt", value: model.DiscountAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReRouteCharge", value: model.ReRouteCharge, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BookID", value: model.BookID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BookNo", value: model.BookNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RateCardDetailID", value: model.RateCardDetailID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_ResBlockDateRateID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            var response = await BaseDataProvider.ExecuteAsync("res_resblockdaterate_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string ResBlockDateRateID = parameters.Get<string>("p_ResBlockDateRateID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = ResBlockDateRateID;
            }
            return result;
        }

        public static async Task<ApiResult> Update(ResBlockDateRateModel model)
        {
            var result = new ApiResult();
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_ResBlockDateRateID", value: model.ResBlockDateRateID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RateID", value: model.RateID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BlockDate", value: model.BlockDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomRate", value: model.RoomRate, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TAX", value: model.TAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PostingAcctID", value: model.PostingAcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FoodCharges", value: model.FoodCharges, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FoodTAX", value: model.FoodTAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MaintenanceCharges", value: model.MaintenanceCharges, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MaintenanceTAX", value: model.MaintenanceTAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomID", value: model.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomNo", value: model.RoomNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeName", value: model.RoomTypeName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReRouteFolioID", value: model.ReRouteFolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RateCardRate", value: model.RateCardRate, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DiscountID", value: model.DiscountID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DiscountAmt", value: model.DiscountAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReRouteCharge", value: model.ReRouteCharge, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BookID", value: model.BookID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BookNo", value: model.BookNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdatedBy", value: model.UpdatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RateCardDetailID", value: model.RateCardDetailID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PostingDate", value: model.PostingDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("res_resblockdaterate_Update", parameters);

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

        public static async Task<ApiResult> Delete(String ResBlockDateRateID)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_ResBlockDateRateID", value: ResBlockDateRateID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("res_resblockdaterate_Delete", parameters);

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

        public static async Task<ApiResult> GetListByReservationID(SearchResBlockDateRateReservationIDVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<Reservation_ResBlockDateRateModel>("res_resblockdaterate_GetListByReservationID", parameters);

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

        public static async Task<ApiResult> ResBlockDateRateCalculate_Rates(ResBlockDateRateCalculate_RatesVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RateID", value: model.RateID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckInDate", value: model.CheckInDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckOutDate", value: model.CheckOutDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            var response = await BaseDataProvider.QueryAsync<Reservation_ResBlockDateRateModel>("res_Calculate_Rates", parameters);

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
