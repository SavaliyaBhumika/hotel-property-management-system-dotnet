using Dapper;
using DBconnection.Model;
using System.Data;
using DBconnection.Model.ViewModel;
using DBconnection.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace DBconnection.Repository
{
    public class InLineSQLRepository
    {
        public static async Task<ApiResult> ExecuteSelectStatment(String SQLQuery)
        {
            var result = new ApiResult();

            var response = await BaseDataProvider.QueryAsync<ApiResult>(SQLQuery, null, CommandType.Text);

            result.Success = true;
            result.Message = string.Empty;
            result.Data = response;
    
            return result;
        }

        public static async Task<ApiResult> ExecuteDMLStatment(String SQLQuery)
        {
            var result = new ApiResult();

            var response = await BaseDataProvider.ExecuteAsync(SQLQuery, null, CommandType.Text);

            result.Success = true;
            result.Message = string.Empty;
            result.Data = response;
    
            return result;
        }

    }
}