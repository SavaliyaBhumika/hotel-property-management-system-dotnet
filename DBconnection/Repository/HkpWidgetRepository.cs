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
    public class HkpWidgetRepository
    {
        public static async Task<ApiResult> GetHkpArrivalList(SearchArrivalVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ToDaysDate", value: model.ToDaysDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_EndDate", value: model.EndDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            var response = await BaseDataProvider.QueryAsync<ArrivalModel>("wid_reservation_GetArrivalListByDate_Hkp", parameters);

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

        public static async Task<ApiResult> GetHkpDepartureList(SearchDepartureVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ToDaysDate", value: model.ToDaysDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            var response = await BaseDataProvider.QueryAsync<dynamic>("wid_reservation_GetDepartureListByDate_hkp", parameters);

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
        public static async Task<ApiResult> hkpScheduleHousekeepingRoom(SearchHousekeepingRoomComparisionVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.CompanyID))
                model.CompanyID = null;

            if (string.IsNullOrEmpty(model.PropertyID))
                model.PropertyID = null;
            if (string.IsNullOrEmpty(model.RoomTypeID))
                model.RoomTypeID = null;



            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_StartDate", value: model.StartDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
           


            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("wid_HouseKeeping_Schedule", parameters);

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


        public static async Task<ApiResult> GetMiscExpenseBillList(SearchMiscExpenseBillVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_MiscExpenseBillID", value: model.MiscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<MiscExpenseBill>("acc_GeneralBillList", parameters);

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


        public static async Task<ApiResult> GetaccountVendorsList(SearchVendorsVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_VendorID", value: model.VendorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<Vendors>("acc_Vendors_GetList", parameters);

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


        public static async Task<ApiResult> InsertGeneralBill(MiscExpenseBillViewModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            //parameters.Add("p_MiscExpenseBillID", value: model.misGeneralBil.MiscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.misGeneralBil.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.misGeneralBil.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DateOfBill", value: model.misGeneralBil.DateOfBill, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorID", value: model.misGeneralBil.VendorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorName", value: model.misGeneralBil.VendorName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReferenceNo", value: model.misGeneralBil.ReferenceNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_DueDate", value: model.misGeneralBil.DueDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BillAmt", value: model.misGeneralBil.BillAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PaidAmt", value: model.misGeneralBil.PaidAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.misGeneralBil.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BillNots", value: model.misGeneralBil.BillNots, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MiscExpenseBillID", value: model.misGeneralBil.MiscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);


            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_MiscExpenseBillID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("acc_Insert_GeneralBill", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string MiscExpenseBillID = parameters.Get<string>("p_MiscExpenseBillID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = MiscExpenseBillID;
            }
            return result;
        }

        public static async Task<ApiResult> UpdateGeneralBill(MiscExpenseBillViewModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.misGeneralBil.MiscExpenseBillID))
                model.misGeneralBil.MiscExpenseBillID = null;

            parameters.Add("p_MiscExpenseBillID", value: model.misGeneralBil.MiscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.misGeneralBil.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.misGeneralBil.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DateOfBill", value: model.misGeneralBil.DateOfBill, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorID", value: model.misGeneralBil.VendorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorName", value: model.misGeneralBil.VendorName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReferenceNo", value: model.misGeneralBil.ReferenceNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_DueDate", value: model.misGeneralBil.DueDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BillAmt", value: model.misGeneralBil.BillAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PaidAmt", value: model.misGeneralBil.PaidAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            
            parameters.Add("p_BillNots", value: model.misGeneralBil.BillNots, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: model.misGeneralBil.UpdateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
          

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            var response = await BaseDataProvider.ExecuteAsync("acc_Update_GeneralBill", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            //string MiscExpenseBillID = parameters.Get<string>("p_MiscExpenseBillID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                //result.Data = MiscExpenseBillID;
            }
            return result;
        }




        public static async Task<ApiResult> GeneraExpensebillDetailAdd(MiscExpenseBillDetail model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_MiscExpenseBillID", value: model.MiscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ItemNarration", value: model.ItemNarration, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_NetAmt", value: model.NetAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_GrossAmt", value: model.GrossAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TAX", value: model.TAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Qty", value: model.Qty, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Rate", value: model.Rate, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_MiscExpenseBillDetailID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("acc_Insert_GeneralBillDetail", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string MiscExpenseBillDetailID = parameters.Get<string>("p_MiscExpenseBillDetailID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = MiscExpenseBillDetailID;
            }
            return result;
        }


        public static async Task<ApiResult> GeneraExpensebillPosting(MiscExpenseBillPayment model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.AssociationID))
                model.AssociationID = null;

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorID", value: model.VendorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransactionZone_Term", value: model.TransactionZone_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_MiscExpenseBillID", value: model.MiscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
           
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);


            var response = await BaseDataProvider.ExecuteAsync("acct_MiscExpenseBillPosting", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string BookID = parameters.Get<string>("p_BookID");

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

        public static async Task<ApiResult> GeneraBillPaymentAdd(MiscExpenseBillPayment model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.AssociationID))
                model.AssociationID = null;

            parameters.Add("p_MiscExpenseBillID", value: model.MiscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_SettleAmt", value: model.SettleAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MOP_Term", value: model.MOP_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PaymentAcctID", value: model.PaymentAcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_VendorID", value: model.VendorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AssociationID", value: model.AssociationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransactionZone_Term", value: model.TransactionZone_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
           

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_MiscExpenseBillPaymentID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("acc_Insert_GeneralBillPayment", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string MiscExpenseBillPaymentID = parameters.Get<string>("p_MiscExpenseBillPaymentID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = MiscExpenseBillPaymentID;
            }
            return result;
        }


        public static async Task<ApiResult> GetByMiscExpenseBillId(SearchMiscExpenseBillVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_MiscExpenseBillID", value: model.MiscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryMultipleAsync<MiscExpenseBillViewModel>("acc_GetbyId_GeneralBill", parameters);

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


        public static async Task<ApiResult> DeleteGeneralBill(string miscExpenseBillID, DateTime updateLog)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_MiscExpenseBillID", value: miscExpenseBillID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UpdateLog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("acc_Delete_GeneralBill", parameters);

            var isError = parameters.Get<short?>("op_IsError");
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


        public static async Task<ApiResult> GetResrvationHkpRoomList(SearchManageHousekeepingVM model)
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
            parameters.Add("p_RoomID", value: model.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FloorID", value: model.FloorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("hkp_ReservationRoomList", parameters);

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


        public static async Task<ApiResult> hkpScheduleHousekeepingRoommobile(SearchHousekeepingRoomComparisionVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(model.CompanyID))
                model.CompanyID = null;

            if (string.IsNullOrEmpty(model.PropertyID))
                model.PropertyID = null;
            if (string.IsNullOrEmpty(model.RoomTypeID))
                model.RoomTypeID = null;



            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_StartDate", value: model.StartDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RoomTypeID", value: model.RoomTypeID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_RoomID", value: model.RoomID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);


            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryMultipleAsync<HousekeepingRoomMobileVM>("wid_HouseKeeping_Schedule_Mobile", parameters);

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
