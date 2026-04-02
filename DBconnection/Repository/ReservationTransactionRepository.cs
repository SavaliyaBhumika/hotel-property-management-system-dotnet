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
    public class ReservationTransactionRepository
    {
        public static async Task<ApiResult> AllTransactionVoid(ReservationTransaction_AllTransactionVoidModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_BkpID", value: model.BookID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VoidReason", value: model.VoidReason, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VoidByUserID", value: model.VoidByUserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VoidByCounterID", value: model.VoidByCounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_AllTransactionVoid", parameters);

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

        public static async Task<ApiResult> CheckEntriesInLedger(ReservationTransaction_CheckEntriesInLedger model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FYID", value: model.FYID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_TotalCredit", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);
            parameters.Add("p_TotalDebit", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_CheckEntriesInLedger", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_TotalCredit = parameters.Get<Decimal?>("p_TotalCredit");
            var p_TotalDebit = parameters.Get<Decimal?>("p_TotalDebit");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { TotalCredit = p_TotalCredit, TotalDebit = p_TotalDebit };
            }
            return result;
        }

        public static async Task<ApiResult> DepositReceived(ReservationTransaction_DepositReceived model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PaymentAcctID", value: model.PaymentAcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MOPType_Term", value: model.MOPType_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DepositID", value: model.DepositID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MemberID", value: model.MemberID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_DepositReceived", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> DepositRefund(ReservationTransaction_DepositRefund model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_DepositBookID", value: model.DepositBookID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MemberID", value: model.MemberID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PaymentAcctID", value: model.PaymentAcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MOP_Term", value: model.MOP_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_DepositRefund", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> DepositTransferred(ReservationTransaction_DepositTransferred model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_DepositBookID", value: model.DepositBookID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MemberID", value: model.MemberID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_DepositTransferred", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> PaymentReceived(ReservationTransaction_PaymentReceived model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PaymentAcctID", value: model.PaymentAcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MOP_Term", value: model.MOP_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MemberID", value: model.MemberID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Payment_Note", value: model.Payment_Note, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);
            parameters.Add("p_ReceiptNo", value: model.Payment_Note, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_PaymentReceived", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");
            var p_ReceiptNo = parameters.Get<string>("p_ReceiptNo");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID,
                    ReceiptNo = p_ReceiptNo
                };
            }
            return result;
        }

        public static async Task<ApiResult> PostAccommodationCharge(ReservationTransaction_PostAccommodationCharge model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ResBlockDateRateID", value: model.ResBlockDateRateID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_PostAccommodationCharge", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> PostAmountInAccount(ReservationTransaction_PostAmountInAccount model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_JournalID", value: model.JournalID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_AcctID", value: model.AcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransType", value: model.TransType, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ItemID", value: model.ItemID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BookID", value: model.BookID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TaxFrom", value: model.TaxFrom, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Qty", value: model.Qty, dbType: System.Data.DbType.Int16, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TaxIDs", value: model.TaxIDs, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_AppliedTAX", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_PostAmountInAccount", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_AppliedTAX = parameters.Get<string>("p_AppliedTAX");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { AppliedTAX = p_AppliedTAX };
            }
            return result;
        }

        public static async Task<ApiResult> PostServiceCharge(ReservationTransaction_PostServiceCharge model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ResServiceID", value: model.ResServiceID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ServiceDate", value: model.ServiceDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_PostServiceCharge", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> PostTransactionDiscount(ReservationTransaction_PostTransactionDiscount model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_BkpID", value: model.BkpID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DiscountPercentage", value: model.DiscountPercentage, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DiscountByUserID", value: model.DiscountByUserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DiscountCounterID", value: model.DiscountCounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DiscountNarration", value: model.DiscountNarration, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_PostTransactionDiscount", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> QuickPostInAccount(ReservationTransaction_QuickPostInAccount model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PostingAcctID", value: model.PostingAcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TAX", value: model.TAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Narration", value: model.Narration, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefBookID", value: model.RefBookID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_QuickPostInAccount", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> QuickPostInService(ReservationTransaction_QuickPostInService model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ItemID", value: model.ItemID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_RefBookID", value: model.RefBookID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Qty", value: model.Qty, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_QuickPostInService", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> RefundPayment(ReservationTransaction_RefundPayment model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MemberID", value: model.MemberID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PaymentAcctID", value: model.PaymentAcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_MOP_Term", value: model.MOP_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_BookID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_RefundPayment", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");

            var p_BookID = parameters.Get<string>("p_BookID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { BookID = p_BookID };
            }
            return result;
        }

        public static async Task<ApiResult> TransactionOverride(ReservationTransaction_TransactionOverride model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_BkpID", value: model.BkpID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OverrideReason", value: model.OverrideReason, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OverrideByUserID", value: model.OverrideByUserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OverrideByCounterID", value: model.OverrideByCounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OverrideAmt", value: model.OverrideAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_TransactionOverride", parameters);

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

        public static async Task<ApiResult> TransactionVoid(ReservationTransaction_TransactionVoid model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_BkpID", value: model.BkpID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_UserID", value: model.UserID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CounterID", value: model.CounterID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VoidReason", value: model.VoidReason, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_TransactionVoid", parameters);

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

        public static async Task<ApiResult> UpdateCurrentBalance(ReservationTransaction_UpdateCurrentBalance model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_AcctID", value: model.AcctID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: model.Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TransType", value: model.TransType, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("acct_UpdateCurrentBalance", parameters);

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

        public static async Task<ApiResult> GetItemTax(string ItemID, decimal ItemAmt)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_ItemID", value: ItemID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: ItemAmt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Tax_Amount", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.ReturnValue);

            var response = await BaseDataProvider.QueryAsync<dynamic>("acc_GetItemTAX", parameters);

            var Tax_Amount = parameters.Get<Decimal?>("p_Tax_Amount");

            result.Success = true;
            result.Message = string.Empty;
            result.Data = new { TaxAmount = Tax_Amount };
            return result;
        }

        public static async Task<ApiResult> GetAccountTax(string AccountID, decimal Amt)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_AcctID", value: AccountID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Amt", value: Amt, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Tax_Amount", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.ReturnValue);

            var response = await BaseDataProvider.QueryAsync<dynamic>("acc_GetAccountTAX", parameters);

            var Tax_Amount = parameters.Get<Decimal?>("p_Tax_Amount");
            result.Success = true;
            result.Message = string.Empty;
            result.Data = new { TaxAmount = Tax_Amount };
            return result;
        }

        public static async Task<ApiResult> CalculateCheckInPayment(ReservationTransaction_CalculateCheckInPayment model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FolioID", value: model.FolioID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_IsForCheckIn", value: model.IsForCheckIn, dbType: System.Data.DbType.Boolean, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CheckInDate", value: model.CheckInDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("op_Amt", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.QueryAsync<dynamic>("res_Reservation_CalculateCheckInPayment", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            var op_Amt = parameters.Get<decimal?>("op_Amt");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;

            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new { Amt = op_Amt };
            }
            return result;
        }



        public static async Task<ApiResult> GetCancelReservationCharges(ReservationTransaction_GetCancelReservationCharges model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_ReservationID", value: model.ReservationID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PropertyID", value: model.PropertyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            parameters.Add("v_DepositCancellationCharge", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);
            parameters.Add("v_RentCancellationCharge", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);
            parameters.Add("v_DepositCharge", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);
            parameters.Add("v_DepositTransferToFolio", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);
            parameters.Add("v_DepositRefund", dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Output);
            parameters.Add("v_CancellationPostAcctID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.QueryAsync<dynamic>("res_reservation_GetCancelReservationCharges", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");


            var v_DepositCancellationCharge = parameters.Get<decimal?>("v_DepositCancellationCharge");
            var v_RentCancellationCharge = parameters.Get<decimal?>("v_RentCancellationCharge");
            var v_DepositCharge = parameters.Get<decimal?>("v_DepositCharge");
            var v_DepositTransferToFolio = parameters.Get<decimal?>("v_DepositTransferToFolio");
            var v_DepositRefund = parameters.Get<decimal?>("v_DepositRefund");
            var v_CancellationPostAcctID = parameters.Get<string>("v_CancellationPostAcctID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;

            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = new CancelReservationChargesAndDepositListModel
                {
                    DepositList = response,
                    DepositCancellationCharge = v_DepositCancellationCharge == null ? 0 : v_DepositCancellationCharge.Value,
                    RentCancellationCharge = v_RentCancellationCharge == null ? 0 : v_RentCancellationCharge.Value,
                    DepositCharge = v_DepositCharge == null ? 0 : v_DepositCharge.Value,
                    DepositTransferToFolio = v_DepositTransferToFolio == null ? 0 : v_DepositTransferToFolio.Value,
                    DepositRefund = v_DepositRefund == null ? 0 : v_DepositRefund.Value,
                    CancellationPostAcctID = v_CancellationPostAcctID
                };
            }
            return result;
        }
    }
}
