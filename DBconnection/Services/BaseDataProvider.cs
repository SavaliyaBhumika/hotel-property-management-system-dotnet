using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using static Dapper.SqlMapper;
using Microsoft.Extensions.Options;
using Common.Helpers;
using DBconnection.Model.Common;
using MySql.Data.MySqlClient;
using System;
using System.Linq;

namespace DBconnection.Services
{
    public static class BaseDataProvider
    {
        public static string GetConnectionString()
        {
            string ConnectionString = "";
            if (clsSession.MultiDBConnectionString != null && !string.IsNullOrEmpty(clsSession.MultiDBConnectionString.Trim()))
            {
                ConnectionString = clsSession.MultiDBConnectionString;
            }
            else if (clsSession.MultiDBConnectionString == null)
            {
                ConnectionString = clsCommon.MainConnectionString;
            }
            else if (string.IsNullOrEmpty(clsSession.MultiDBConnectionString.Trim()))
            {
                ConnectionString = clsCommon.MainConnectionString;
            }
            return ConnectionString;
        }

        public static async Task<T> QueryFirstOrDefaultAsync<T>(string sql, object parameters = null)
        {
            return await BaseProvider.QueryFirstOrDefaultAsync<T>(GetConnectionString(), sql, parameters);
        }

        public static T QueryFirstOrDefault<T>(string sql, object parameters = null)
        {
            return BaseProvider.QueryFirstOrDefault<T>(GetConnectionString(), sql, parameters);
        }

        public static async Task<T> QuerySingleOrDefaultAsync<T>(string sql, object parameters = null)
        {
            return await BaseProvider.QuerySingleOrDefaultAsync<T>(GetConnectionString(), sql, parameters);
        }

        public static T QuerySingleOrDefault<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            return BaseProvider.QuerySingleOrDefault<T>(GetConnectionString(), sql, parameters, commandType);
        }

        public static async Task<List<T>> QueryAsync<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            return await BaseProvider.QueryAsync<T>(GetConnectionString(), sql, parameters, commandType: commandType);
        }

        public static async Task<GridReader> QueryMultipleAsync(string sql, object parameters = null)
        {
            return await BaseProvider.QueryMultipleAsync(GetConnectionString(), sql, parameters);
        }

        public static List<T> Query<T>(string sql, object parameters = null)
        {
            return BaseProvider.Query<T>(GetConnectionString(), sql, parameters);
        }

        public static async Task<int> ExecuteAsync(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            return await BaseProvider.ExecuteAsync(GetConnectionString(), sql, parameters, commandType: commandType);
        }

        public static int Execute(string sql, object parameters = null)
        {
            return BaseProvider.Execute(GetConnectionString(), sql, parameters);
        }

        public static async Task<object> ExecuteScalarAsync(string sql, object parameters = null)
        {
            return await BaseProvider.ExecuteScalarAsync(GetConnectionString(), sql, parameters);
        }

        public static async Task ExecuteScalarAsync(string sql, IEnumerable<object> parameters)
        {
            await BaseProvider.ExecuteScalarAsync(GetConnectionString(), sql, parameters);
        }

        public static object ExecuteScalar(string sql, object parameters = null)
        {
            return BaseProvider.ExecuteScalar(GetConnectionString(), sql, parameters);
        }

        public static async Task<DataTable> QueryAsyncDatatable(string sql, object parameters = null)
        {
            return await BaseProvider.QueryAsyncDatatable(GetConnectionString(), sql, parameters);
        }

        public static async Task<int> ExecuteWithReturnAsync(string sql, DynamicParameters parameters = null)
        {
            return await BaseProvider.ExecuteWithReturnAsync(GetConnectionString(), sql, parameters);
        }

        public static async Task ExecuteAsyncBulk(List<string> sqls)
        {
            await BaseProvider.ExecuteAsyncBulk(GetConnectionString(), sqls);
        }

        public static string EscapeMySQLString(string content)
        {
            if (!string.IsNullOrWhiteSpace(content))
            {
                content = MySql.Data.MySqlClient.MySqlHelper.EscapeString(content);
                return content.Trim();
            }
            else
            {
                return content;
            }
        }

        public static async Task<T> QueryMultipleAsync<T>(string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure) where T : new()
        {
            return await BaseProvider.QueryMultipleAsync<T>(GetConnectionString(), sql, parameters, commandType: commandType);
        }

        public static DataSet GetDataSet(string sql, MySqlCommand cmd)
        {
            return BaseProvider.GetDataSet(GetConnectionString(), sql, cmd);
        }

        public static string CheckDataDuplication(string PrimaryKey, string TableName, string PrimaryKeyValue, string CompanyIDFieldName, string CompanyID, string PropertyIDFieldName, string PropertyID, string FieldName1, string Value1, string FieldName2 = null, string Value2 = null, string FieldName3 = null, string Value3 = null, string FieldName4 = null, string Value4 = null)
        {
            string[] CheckDataDuplicationToreturn = null;
            List<DuplicateDataCheck> duplicateDataCheckList = new List<DuplicateDataCheck>();

            try
            {
                if (!string.IsNullOrEmpty(PrimaryKey) && !string.IsNullOrEmpty(FieldName1) && !string.IsNullOrEmpty(Value1) && !string.IsNullOrEmpty(TableName))
                {
                    MySqlCommand cmd = new MySqlCommand();

                    cmd.Parameters.AddWithValue("p_PrimaryKey", PrimaryKey).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_TableName", TableName).DbType = DbType.String;

                    cmd.Parameters.AddWithValue("p_CompanyIDFieldName", CompanyIDFieldName).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_CompanyID", CompanyID).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_PropertyIDFieldName", PropertyIDFieldName).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_PropertyID", PropertyID).DbType = DbType.String;

                    cmd.Parameters.AddWithValue("p_FieldName1", FieldName1).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_Value1", Value1).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_FieldName2", FieldName2).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_Value2", Value2).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_FieldName3", FieldName3).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_Value3", Value3).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_FieldName4", FieldName4).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_Value4", Value4).DbType = DbType.String;

                    DataSet ds = new DataSet();
                    ds = GetDataSet("mst_CHECK_FOR_DUPLICATATION", cmd);

                    duplicateDataCheckList = Common.Helpers.clsCommon.ConvertDataTableToList<DuplicateDataCheck>(ds.Tables[0]);
                }
            }
            catch (Exception)
            {

            }
            if (duplicateDataCheckList != null && duplicateDataCheckList.Count != 0)
            {
                if (PrimaryKeyValue == null)
                    PrimaryKeyValue = "";
                if (duplicateDataCheckList.Count > 1)
                {
                    var query = from c in duplicateDataCheckList
                                where (c.ColumnName == FieldName1 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName2 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName3 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName4 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper())
                                select c.ColumnName;
                    CheckDataDuplicationToreturn = query.ToArray();

                }
                else if (duplicateDataCheckList[0].PrimariKey.ToString().ToUpper() != PrimaryKeyValue.ToString().ToUpper())
                {
                    var query = from c in duplicateDataCheckList
                                where (c.ColumnName == FieldName1 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName2 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName3 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName4 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper())
                                select c.ColumnName;
                    CheckDataDuplicationToreturn = query.ToArray();
                }
            }
            return (CheckDataDuplicationToreturn != null && CheckDataDuplicationToreturn.Length > 0) ? string.Join(" and ", CheckDataDuplicationToreturn) : "";
        }


        public static string CheckDataDuplicationWithoutPropertyID(string PrimaryKey, string TableName, string PrimaryKeyValue, string CompanyIDFieldName, string CompanyID, string FieldName1, string Value1, string FieldName2 = null, string Value2 = null, string FieldName3 = null, string Value3 = null, string FieldName4 = null, string Value4 = null)
        {
            string[] CheckDataDuplicationToreturn = null;
            List<DuplicateDataCheck> duplicateDataCheckList = new List<DuplicateDataCheck>();

            try
            {
                if (!string.IsNullOrEmpty(PrimaryKey) && !string.IsNullOrEmpty(FieldName1) && !string.IsNullOrEmpty(Value1) && !string.IsNullOrEmpty(TableName))
                {
                    MySqlCommand cmd = new MySqlCommand();

                    cmd.Parameters.AddWithValue("p_PrimaryKey", PrimaryKey).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_TableName", TableName).DbType = DbType.String;

                    cmd.Parameters.AddWithValue("p_CompanyIDFieldName", CompanyIDFieldName).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_CompanyID", CompanyID).DbType = DbType.String;


                    cmd.Parameters.AddWithValue("p_FieldName1", FieldName1).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_Value1", Value1).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_FieldName2", FieldName2).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_Value2", Value2).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_FieldName3", FieldName3).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_Value3", Value3).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_FieldName4", FieldName4).DbType = DbType.String;
                    cmd.Parameters.AddWithValue("p_Value4", Value4).DbType = DbType.String;

                    DataSet ds = new DataSet();
                    ds = GetDataSet("mst_CHECK_FOR_DUPLICATATION_Without_PropertyID", cmd);

                    duplicateDataCheckList = Common.Helpers.clsCommon.ConvertDataTableToList<DuplicateDataCheck>(ds.Tables[0]);
                }
            }
            catch (Exception)
            {

            }

            if (duplicateDataCheckList != null && duplicateDataCheckList.Count != 0)
            {
                if (PrimaryKeyValue == null)
                    PrimaryKeyValue = "";
                if (duplicateDataCheckList.Count > 1)
                {
                    var query = from c in duplicateDataCheckList
                                where (c.ColumnName == FieldName1 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName2 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName3 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName4 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper())
                                select c.ColumnName;
                    CheckDataDuplicationToreturn = query.ToArray();

                }
                else if (duplicateDataCheckList[0].PrimariKey.ToString().ToUpper() != PrimaryKeyValue.ToString().ToUpper())
                {
                    var query = from c in duplicateDataCheckList
                                where (c.ColumnName == FieldName1 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName2 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName3 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper()) || (c.ColumnName == FieldName4 && c.PrimariKey.ToUpper() != Convert.ToString(PrimaryKeyValue).ToUpper())
                                select c.ColumnName;
                    CheckDataDuplicationToreturn = query.ToArray();
                }
            }

            return (CheckDataDuplicationToreturn != null && CheckDataDuplicationToreturn.Length > 0) ? string.Join(" and ", CheckDataDuplicationToreturn) : "";
        }
    }
}
