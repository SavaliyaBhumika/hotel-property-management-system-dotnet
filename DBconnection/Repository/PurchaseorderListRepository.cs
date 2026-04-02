using Dapper;
using DBconnection.Model;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static DBconnection.Model.ViewModel.PurchaseorderViewModel;

namespace DBconnection.Repository
{
   public class PurchaseorderListRepository
    {
        public static async Task<ApiResult> GetPurchaseorderList(SearchPurchaseorderVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PurchaseOrderID", value: model.PurchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
           
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<Purchaseorder>("acc_purchaseorder_GetList", parameters);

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

        public static async Task<ApiResult> InsertPurchaseorder(PurchaseorderViewModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

      
           
            parameters.Add("p_CompanyID", value: model.Pro.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorID", value: model.Pro.VendorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorName", value: model.Pro.VendorName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PurchaseOrderDate", value: model.Pro.PurchaseOrderDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CreatedBy", value: model.Pro.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PurchaseOrderNo", value: model.Pro.PurchaseOrderNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Pro.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.Add("P_PurchaseOrderID", value: model.Pro.PurchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);


            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("P_PurchaseOrderID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("acc_purchaseorder_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string PurchaseOrderID = parameters.Get<string>("P_PurchaseOrderID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = PurchaseOrderID;
            }
            return result;
        }


        public static async Task<ApiResult> PurchaseorderdetailInsert(Purchaseorderdetail model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PurchaseOrderID", value: model.PurchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ItemID", value: model.ItemID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Qty", value: model.Qty, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Rate", value: model.Rate, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TAX", value: model.TAX, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ItemDetail", value: model.ItemDetail, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Total", value: model.Total, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);

            parameters.Add("p_PODetailID", value: model.PODetailID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);


            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("p_PODetailID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("acc_purchaseorderdetail_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string PODetailID = parameters.Get<string>("p_PODetailID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = PODetailID;
            }
            return result;
        }


        public static async Task<ApiResult> UpdatePurchaseorder(PurchaseorderViewModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();


            parameters.Add("p_CompanyID", value: model.Pro.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorID", value: model.Pro.VendorID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_VendorName", value: model.Pro.VendorName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PurchaseOrderDate", value: model.Pro.PurchaseOrderDate, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);
           // parameters.Add("p_CreatedBy", value: model.Pro.CreatedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PurchaseOrderNo", value: model.Pro.PurchaseOrderNo, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_PurchaseOrderID", value: model.Pro.PurchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Status_Term", value: model.Pro.Status_Term, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            
            var response = await BaseDataProvider.ExecuteAsync("acc_purchaseorder_Update", parameters);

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

        public static async Task<ApiResult> GetByPurchaseorderGetById(SearchPurchaseorderVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PurchaseOrderID", value: model.PurchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryMultipleAsync<PurchaseorderGetListByid>("acc_purchaseorderdetail_GetById", parameters);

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

        public static async Task<ApiResult> DeletePurchaseorder(string purchaseOrderID)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PurchaseOrderID", value: purchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            // parameters.Add("p_UpdateLog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("acc_purchaseorder_Delete", parameters);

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
        public static async Task<ApiResult> Deletepurchaseorderdetail(string PurchaseOrderID)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PurchaseOrderID", value: PurchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            // parameters.Add("p_UpdateLog", value: updateLog, dbType: System.Data.DbType.DateTime, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());

            var response = await BaseDataProvider.ExecuteAsync("acc_purchaseorder_detail_Delete", parameters);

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

        public static async Task<ApiResult> GetpurchaseorderdetailList(SearchPurchaseorderVM model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PurchaseOrderID", value: model.PurchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            parameters.AddDynamicParams(CommonService.SetDefaultGridParamenter(model.PageNum, model.PageSize, model.SortColumn, model.SortDirection));

            var response = await BaseDataProvider.QueryAsync<Purchaseorderdetail>("acc_purchaseorder_detail_GetList", parameters);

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


        public static async Task<ApiResult> InsertGoodsreceived(GoodsreceivViewModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();



            parameters.Add("p_CompanyID", value: model.goodsreceiv.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PurchaseOrderID", value: model.goodsreceiv.PurchaseOrderID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReceivedBy", value: model.goodsreceiv.ReceivedBy, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);


            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("P_ID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("inv_goodsreceived_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string ID = parameters.Get<string>("P_ID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = ID;
            }
            return result;
        }

        public static async Task<ApiResult> InsertGoodsreceiveddetail(Goodsreceivedetail model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();



            parameters.Add("p_CompanyID", value: model.CompanyID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("P_ID", value: model.ID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ItemID", value: model.ItemID, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_OrderedQty", value: model.OrderedQty, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_ReceivedQty", value: model.ReceivedQty, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_DueQty", value: model.DueQty, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);


            parameters.AddDynamicParams(CommonService.SetDefaultOutputParameter());
            parameters.Add("P_GoodsreceiveddetailID", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Output);

            var response = await BaseDataProvider.ExecuteAsync("inv_goodsreceived_detail_Insert", parameters);

            var isError = parameters.Get<Int16?>("op_IsError");
            var errorMessage = parameters.Get<string>("op_ErrorMessage");
            string GoodsreceiveddetailID  = parameters.Get<string>("P_GoodsreceiveddetailID");

            if (isError != null && isError == 1)
            {
                result.Success = false;
                result.Message = errorMessage;
            }
            else
            {
                result.Success = true;
                result.Message = string.Empty;
                result.Data = GoodsreceiveddetailID;
            }
            return result;
        }
    }
}
