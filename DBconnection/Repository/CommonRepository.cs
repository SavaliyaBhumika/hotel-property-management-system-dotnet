using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DBconnection.Model;
using DBconnection.Services;

namespace DBconnection.Repository
{
    public class CommonRepository
    {
        public static async Task<ApiResult> UpdateStatusTerm(StatusTermModel model)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("p_PrimaryKey", value: model.Primarykey, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_PrimaryValue", value: model.PrimarykeyValue, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_TableName", value: model.TableName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_FieldName1", value: model.UpdateColumnName, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            parameters.Add("p_Value1", value: model.UpdateColumnValue, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);

            var response = await BaseDataProvider.ExecuteAsync("mst_UPDATE_FOR_STATUS", parameters);

            result.Success = true;
            result.Message = string.Empty;
            result.Data = response;
            return result;
        }
        public static async Task<ApiResult> GetAmountTax(string itemId,decimal amount)
        {
            var result = new ApiResult();

            DynamicParameters parameters = new DynamicParameters();

            //parameters.Add("p_ItemID", value: itemId, dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_Amt", value: amount, dbType: System.Data.DbType.Decimal, direction: System.Data.ParameterDirection.Input);
            //parameters.Add("p_Tax_Amount", dbType: System.Data.DbType.String, direction: System.Data.ParameterDirection.ReturnValue);
            string sql = "SELECT acc_GetItemTAX('"+ itemId + "', '"+ amount + "') as Tax";
            var response = BaseDataProvider.QuerySingleOrDefault<decimal>(sql,null,System.Data.CommandType.Text);

            result.Success = true;
            result.Message = string.Empty;
            result.Data = response;
            return result;
        }

    }
}
