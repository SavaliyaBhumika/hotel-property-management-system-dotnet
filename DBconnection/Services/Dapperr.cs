using Common.Helpers;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;


namespace DBconnection.Services
{
    public class Dapperr
    {
        public static DbConnection GetDbconnection()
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

            return new SqlConnection(ConnectionString);
        }
        public static int Execute(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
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

            IDbConnection db = new SqlConnection(ConnectionString);
            return db.Execute(sp, parms, commandType: commandType);
        }
        public static T Get<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.Text)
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

            IDbConnection db = new SqlConnection(ConnectionString);
            return db.Query<T>(sp, parms, commandType: commandType).FirstOrDefault();
        }
        public static List<T> GetAll<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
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

            IDbConnection db = new SqlConnection(ConnectionString);
            return db.Query<T>(sp, parms, commandType: commandType).ToList();
        }
        public static T Insert<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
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

            T result;
            IDbConnection db = new SqlConnection(ConnectionString);
            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                var tran = db.BeginTransaction();
                try
                {
                    result = db.Query<T>(sp, parms, commandType: commandType, transaction: tran).FirstOrDefault();
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (db.State == ConnectionState.Open)
                    db.Close();
            }

            return result;
        }
        public static T Update<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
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

            T result;
            IDbConnection db = new SqlConnection(ConnectionString);
            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                var tran = db.BeginTransaction();
                try
                {
                    result = db.Query<T>(sp, parms, commandType: commandType, transaction: tran).FirstOrDefault();
                    tran.Commit();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (db.State == ConnectionState.Open)
                    db.Close();
            }

            return result;
        }
        public static DataSet GetAll(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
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

            IDbConnection db = new SqlConnection(ConnectionString);
            IDataReader IDR = db.ExecuteReader(sp, parms, commandType: commandType);
            return ConvertDataReaderToDataSet(IDR);
        }
        public static DataSet ConvertDataReaderToDataSet(IDataReader data)
        {
            DataSet ds = new DataSet();
            int i = 0;
            while (!data.IsClosed)
            {
                if (i == 0)
                    ds.Tables.Add("Table");
                else
                    ds.Tables.Add("Table" + i);
                ds.EnforceConstraints = false;
                ds.Tables[i].Load(data);
                i++;
            }
            return ds;
        }
    }
}
