using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for SystemTypeDB
/// </summary>
public class SystemTypeDB
{
	public SystemTypeDB()
	{
        //
	}
    /// <summary>
    /// To retrieve all System type  data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetSystemtypeData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT TypeID,TypeDesc,Status FROM SystemTypeMaster  ORDER BY TypeDesc;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To retireve system type  data by type id
    /// </summary>
    /// <param name="typeid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSystemTypeData(int typeid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (typeid > 0)
            queryString = "SELECT TypeID,TypeDesc FROM SystemTypeMaster  ORDER BY TypeDesc;";
        else
            queryString = "SELECT TypeID,TypeDesc FROM SystemTypeMaster  ORDER BY TypeDesc;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (typeid > 0)
        {
            dbParam.ParameterName = "@typeid";
            dbParam.Value = typeid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }   
    /// <summary>
    ///  add/update System type master 
    /// </summary>
    /// <param name="ST"></param>
    /// <returns></returns>
    public static int AddUpdateSysType(SystemType ST)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_SYSTEMTYPE", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // TypeID
        prm = com.Parameters.Add("@TypeID", SqlDbType.Int);
        prm.Value = ST.TypeID;
        // TypeDesc
        prm = com.Parameters.Add("@TypeDesc", SqlDbType.VarChar);
        prm.Value = ST.TypeDesc;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = ST.TransBy;
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;
        int result = 0;
        con.Open();
        try
        {
            com.ExecuteNonQuery();
            result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        }
        finally
        {
            con.Close();
        }
        return result;
    }
    public static int Delete_Systype(int typeid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_SYSTYPE", con);
        com.CommandType = CommandType.StoredProcedure;
        // Type ID
        com.Parameters.Add("@TypeID", SqlDbType.Int);
        com.Parameters["@TypeID"].Value = typeid;
        // Success
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        int result = 0;
        if (con.State != ConnectionState.Open)
            con.Open();
        try
        {
            com.ExecuteNonQuery();
            result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        }
        finally
        {
            con.Close();
        }
        return result;
    }
    /// <summary>
    /// To Delete Multiple Records
    /// </summary>
    /// <param name="objLevel"></param>
    /// <returns></returns>
    public static Hashtable RemoveSysType(SystemType[] objSystemType)
    {
        string strSuccess = string.Empty;
        bool itemSuccess = true;
        //int result = 0;
        int count_delete = 0;
        int count_Inuse = 0;
        SqlConnection con = new SqlConnection(Constants.conString);

        try
        {

            con.Open();
            SqlTransaction InvTransaction = con.BeginTransaction();
            SqlCommand com;
            SqlParameter prm;

            for (int i = 0; i < objSystemType.Length; i++)
            {
                com = new SqlCommand("DELETE_SYSTYPE", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@TypeID", SqlDbType.Int);
                prm.Value = objSystemType[i].TypeID;
                
                //------------------
                prm = com.Parameters.Add("@Success", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;

                com.ExecuteNonQuery();
                strSuccess = com.Parameters["@Success"].Value.ToString();

                if (strSuccess == "1")
                {
                    itemSuccess = true;
                    count_delete++;
                }
                else if (strSuccess == "2")
                {
                    itemSuccess = true;
                    count_Inuse++;
                }
                else if (strSuccess == "0")
                {
                    itemSuccess = false;
                    break;
                }
            }

            if (itemSuccess)
            {
                //result = 1;
                InvTransaction.Commit();
            }
            else
            {
                count_Inuse = 0;
                count_delete = 0;
                InvTransaction.Rollback();
            }
        }
        finally
        {
            con.Close();
        }
        Hashtable ht = new Hashtable();
        ht.Add("count_delete", count_delete);
        ht.Add("count_Inuse", count_Inuse);
        return ht; ;

    }
  
    /// <summary>
    /// To activate/deactivate System Type in database
    /// </summary>
    /// <param name="typeid"></param>
    /// <returns></returns>
    public static int SetSystemTypeStatus(Hashtable htSysType)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [SystemTypeMaster] SET [Status]=@status, UpdatedOn=getdate(), UpdatedBy=@transBy WHERE ([TypeID] = @TypeID)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // TypeID
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@TypeID";
        dbParam.Value = htSysType["typeid"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // Status
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = htSysType["status"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // transBy
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transBy";
        dbParam.Value = htSysType["transby"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        int rowsAffected = 0;
        dbConnection.Open();
        try
        {
            rowsAffected = dbCommand.ExecuteNonQuery();
        }
        finally
        {
            dbConnection.Close();
        }
        return rowsAffected;
    }
}
