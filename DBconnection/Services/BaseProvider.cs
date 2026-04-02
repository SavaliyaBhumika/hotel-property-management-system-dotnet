using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using static Dapper.SqlMapper;
using MySql.Data.MySqlClient;
using Common.Helpers;
using System.Reflection;

namespace DBconnection.Services
{

    public static class BaseProvider
    {
        public static IDbConnection CreateConnection(string connectionString)
        {
            try
            {
                var _db = new MySqlConnection(connectionString);
                return _db;
            }
            catch (Exception)
            {
                return null;
            }

        }

        public static async Task<T> QueryFirstOrDefaultAsync<T>(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return await connection.QueryFirstOrDefaultAsync<T>(sql, parameters);
            }
        }

        public static T QueryFirstOrDefault<T>(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return connection.QueryFirstOrDefault<T>(sql, parameters);
            }
        }

        public static async Task<T> QuerySingleOrDefaultAsync<T>(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return await connection.QuerySingleOrDefaultAsync<T>(sql, parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public static T QuerySingleOrDefault<T>(string connectionString, string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return connection.QuerySingleOrDefault<T>(sql, parameters, commandType: commandType);
            }
        }

        public static async Task<List<T>> QueryAsync<T>(string connectionString, string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using (var connection = CreateConnection(connectionString))
            {
                var result = await connection.QueryAsync<T>(sql, parameters, commandType: commandType);
                return result.ToList();
            }
        }

        public static async Task<GridReader> QueryMultipleAsync(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return await connection.QueryMultipleAsync(sql, parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public static List<T> Query<T>(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                var result = connection.Query<T>(sql, parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public static async Task<int> ExecuteAsync(string connectionString, string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return await connection.ExecuteAsync(sql, parameters, commandType: commandType);
            }
        }

        public static int Execute(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return connection.Execute(sql, parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public static async Task<object> ExecuteScalarAsync(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return await connection.ExecuteScalarAsync(sql, parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public static async Task ExecuteScalarAsync(string connectionString, string sql, IEnumerable<object> parameters)
        {
            if (parameters != null)
            {
                using (var connection = CreateConnection(connectionString))
                {
                    foreach (var parameter in parameters)
                    {
                        await connection.ExecuteScalarAsync(sql, parameter, commandType: CommandType.StoredProcedure);
                    }
                }
            }
            else
            {
                await ExecuteScalarAsync(connectionString, sql);
            }
        }

        public static object ExecuteScalar(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                return connection.ExecuteScalar(sql, parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public static async Task<DataTable> QueryAsyncDatatable(string connectionString, string sql, object parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                var obj = await connection.QueryAsync(sql, parameters, commandType: CommandType.StoredProcedure);
                return Utilities.ToDynamicDataTable(obj);
            }
        }

        public static async Task<int> ExecuteWithReturnAsync(string connectionString, string sql, DynamicParameters parameters = null)
        {
            using (var connection = CreateConnection(connectionString))
            {
                if (!parameters.ParameterNames.Contains("ReturnVal"))
                {
                    parameters.Add("@ReturnVal", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
                }

                var returnCode = await connection.ExecuteAsync(sql, parameters, commandType: CommandType.StoredProcedure);

                if (parameters != null)
                {
                    returnCode = parameters.Get<int>("@ReturnVal");
                }

                return returnCode;
            }
        }

        public static async Task ExecuteAsyncBulk(string connectionString, List<string> sqls)
        {
            using (var connection = CreateConnection(connectionString))
            {
                foreach (var sql in sqls)
                {
                    await connection.ExecuteAsync(sql);
                }
            }
        }

        public static async Task<T> QueryMultipleAsync<T>(string connectionString, string sql, object parameters = null, CommandType commandType = CommandType.StoredProcedure) where T : new()
        {
            using (var connection = CreateConnection(connectionString))
            {
                //var result = await connection.QueryAsync<T>(sql, parameters, commandType: commandType);
                //return result.ToList();
                GridReader grd = await connection.QueryMultipleAsync(sql, parameters, commandType: CommandType.StoredProcedure);

                T obj = new T();
                Type returnType = typeof(T);
                PropertyInfo[] propertyInfo = returnType.GetProperties();
                foreach (var info in propertyInfo)
                {

                    if (!info.CanWrite)
                    {
                        continue;
                    }
                    bool isFirstorDefault = false;
                    Type t;
                    if (info.PropertyType.GetGenericArguments().Any())
                    {
                        t = info.PropertyType.GetGenericArguments()[0];
                    }
                    else
                    {
                        isFirstorDefault = true;
                        t = info.PropertyType;
                    }
                    var value = typeof(BaseProvider).GetMethod("GetValueOf")
                                .MakeGenericMethod(t)
                                .Invoke(null, new object[] { grd, isFirstorDefault });

                    info.SetValue(obj, value, null);
                }

                return obj;
            }
        }

        public static object GetValueOf<T>(GridReader reader, bool isFirstorDefault)
        {
            IEnumerable<T> lst = reader.Read<T>();
            if (isFirstorDefault)
                return lst.FirstOrDefault();
            return lst.ToList();
        }

        public static DataSet GetDataSet(string connectionString, string spname, MySqlCommand cmd)
        {
            DataSet ds = new DataSet();

            cmd.CommandText = spname;
            cmd.CommandTimeout = 500;
            cmd.CommandType = CommandType.StoredProcedure;
            MySqlConnection con = new MySqlConnection(connectionString);
            cmd.Connection = con;
            MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
            adp.Fill(ds);

            return ds;
        }
    }
}
