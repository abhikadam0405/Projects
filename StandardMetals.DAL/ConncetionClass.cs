
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace StandardMetals.DAL
{
    public class ConncetionClass
    {
        internal static string conn;
        internal SqlConnection cnUniversal;
        internal SqlCommand cmdUniversal;
        internal SqlDataAdapter daUniversal;

        public string ConnectionString
        {
            set { conn = value; }
        }

        public ConncetionClass()
        {
            // windows auth
            // conn = @"Data Source=DESKTOP-3BL9M8E;Initial Catalog=MVCAKash_Test;Integrated Security=True";

            // MVCAKash_Test_Test
            // conn = @"Data Source=PRITIRAJE ; Initial catalog=Client_MVC ; Integrated Security=true";

            // Sql Server auth = third party server
            conn = ConfigurationManager.AppSettings["Connectionstring"];

            // conn = @"Data Source=208.91.198.174;Initial Catalog=aaliml4n_MVC_ERP;Integrated Security=False;uid=erpmvcuser;password=YOUR_PASSWORD";
            // conn = @"Data Source=DESKTOP-3BL9M8E;Initial Catalog=SS!_MVC;Integrated Security=False;uid=Akash;password=YOUR_PASSWORD";
        }
        


        // Method to initialize database connection
        public virtual void Initialize()
        {
            try
            {
                cnUniversal = new SqlConnection(conn);
                daUniversal = new SqlDataAdapter();
                cmdUniversal = new SqlCommand();
                cmdUniversal.CommandType = CommandType.StoredProcedure;
                cmdUniversal.Connection = cnUniversal;
            }
            catch (Exception e)
            {
                ErrorLog("dbBasis initialization", e);
            }
        }


        // GET TABLE

        // Method to open database connection
        public virtual void Open()
        {
            if (cnUniversal == null)
                Initialize();

            if (cnUniversal.State == ConnectionState.Closed)
                cnUniversal.Open();
        }

        // Method to close database connection
        public virtual void Close()
        {
            if (cnUniversal != null && cnUniversal.State != ConnectionState.Closed)
                cnUniversal.Close();
        }
        public virtual DataTable GetData(string procedure)
        {
            Initialize();

            DataTable dt = new DataTable();

            try
            {
                cmdUniversal.CommandText = procedure;
                cmdUniversal.CommandType = CommandType.StoredProcedure;

                daUniversal.SelectCommand = cmdUniversal;
                daUniversal.Fill(dt);
            }
            catch (Exception ex)
            {
                ErrorLog("Get Table", ex);
            }
            finally
            {
                Close();
            }

            return dt;
        }


        // Method to handle database errors
        protected virtual void ErrorLog(string strMessage, Exception e)
        {
            throw new Exception("Error: " + strMessage + "\n\nDetails: " + e.Message, e);
        }

        // Method to execute a stored procedure and return DataSet
        public DataSet ExecuteStoredProcedure(string storedProcedureName)
        {
            return ExecuteStoredProcedure(storedProcedureName, null);
        }

        // Method to execute a stored procedure with parameters and return DataSet
        public DataSet ExecuteStoredProcedure(string storedProcedureName, SqlParameter[] parameters)
        {
            Initialize();

            DataSet ds = new DataSet();

            try
            {
                cmdUniversal.CommandText = storedProcedureName;
                cmdUniversal.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmdUniversal.Parameters.AddRange(parameters);

                daUniversal.SelectCommand = cmdUniversal;
                daUniversal.Fill(ds);
            }
            catch (Exception e)
            {
                ErrorLog("Executing Stored Procedure", e);
            }
            finally
            {
                Close();
            }

            return ds;
        }

        // Method to execute a stored procedure and return DataTable
        public DataTable ExecuteDataTable(string storedProcedureName, SqlParameter[] parameters = null)
        {
            Initialize();

            DataTable dt = new DataTable();

            try
            {
                cmdUniversal.CommandText = storedProcedureName;
                cmdUniversal.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmdUniversal.Parameters.AddRange(parameters);

                daUniversal.SelectCommand = cmdUniversal;
                daUniversal.Fill(dt);
            }
            catch (Exception e)
            {
                ErrorLog("Executing DataTable", e);
            }
            finally
            {
                Close();
            }

            return dt;
        }

        // Method to execute a stored procedure and return affected rows
        public int ExecuteNonQuery(string storedProcedureName, SqlParameter[] parameters = null)
        {
            Initialize();

            int result = 0;

            try
            {
                cmdUniversal.CommandText = storedProcedureName;
                cmdUniversal.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmdUniversal.Parameters.AddRange(parameters);

                Open();
                result = cmdUniversal.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                ErrorLog("Executing NonQuery", e);
            }
            finally
            {
                Close();
            }

            return result;
        }

        // Method to execute a stored procedure and return a single value
        public object ExecuteScalar(string storedProcedureName, SqlParameter[] parameters = null)
        {
            Initialize();

            object result = null;

            try
            {
                cmdUniversal.CommandText = storedProcedureName;
                cmdUniversal.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmdUniversal.Parameters.AddRange(parameters);

                Open();
                result = cmdUniversal.ExecuteScalar();
            }
            catch (Exception e)
            {
                ErrorLog("Executing Scalar", e);
            }
            finally
            {
                Close();
            }

            return result;
        }

        // Method to execute a SQL query and return DataTable
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            Initialize();

            DataTable dt = new DataTable();

            try
            {
                cmdUniversal.CommandText = query;
                cmdUniversal.CommandType = CommandType.Text;

                if (parameters != null)
                    cmdUniversal.Parameters.AddRange(parameters);

                daUniversal.SelectCommand = cmdUniversal;
                daUniversal.Fill(dt);
            }
            catch (Exception e)
            {
                ErrorLog("Executing SQL Query", e);
            }
            finally
            {
                Close();
            }

            return dt;
        }
    }
}
