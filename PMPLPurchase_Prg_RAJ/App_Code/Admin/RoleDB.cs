using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for RoleDB
/// </summary>
public class RoleDB
{
	public RoleDB()
	{
        //
	}
    /// <summary>
    /// To retrieve all Role data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetRoleData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT RoleID,RoleName,Status FROM [RoleMaster]";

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
    /// To retireve Role data by roleid
    /// </summary>
    /// <param name="roleid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetRoleData(string roleid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (roleid != string.Empty)
            queryString = "SELECT DISTINCT RoleID,RoleName,Status FROM [RoleMaster] WHERE ([RoleID] = @roleid)";
        else
            queryString = "SELECT DISTINCT RoleID,RoleName,Status FROM [RoleMaster]";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (roleid != string.Empty)
        {
            dbParam.ParameterName = "@roleid";
            dbParam.Value = roleid;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
   /// <summary>
    /// To get list of Role
   /// </summary>
   /// <returns></returns>
    public static System.Data.DataSet GetRoleList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT RoleID,RoleName FROM [RoleMaster] WHERE Status=1;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();

        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;

        System.Data.DataSet dataset = new System.Data.DataSet();
        dataAdapter.Fill(dataset);

        return dataset;
    }
    /// <summary>
    /// add/update Role master 
    /// </summary>
    /// <param name="rl"></param>
    /// <returns></returns>
    public static int AddUpdateRole(Role rl)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_ROLE", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // RoleID
        prm = com.Parameters.Add("@RoleID", SqlDbType.VarChar,10);
        prm.Value = rl.RoleID;
        // RoleName
        prm = com.Parameters.Add("@RoleName", SqlDbType.VarChar, 50);
        prm.Value = rl.RoleName;
        // TransMode
        prm = com.Parameters.Add("@TransMode", SqlDbType.Char, 2);
        prm.Value = rl.TransMode;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = rl.TransBy;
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
    /// <summary>
    /// To update role status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetRoleStatus(Hashtable htUser)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [RoleMaster] SET [Status]=@status,[UpdatedBy]=@transby,[UpdatedOn]=getdate() WHERE ([RoleID] = @roleid)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // Roleid
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@roleid";
        dbParam.Value = htUser["roleid"].ToString();
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);
        // Status
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = htUser["status"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // transby
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transby";
        dbParam.Value = htUser["transby"].ToString();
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

    public static Hashtable RemoveRole(Role[] objRole)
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

            for (int i = 0; i < objRole.Length; i++)
            {
                com = new SqlCommand("DELETE_ROLE", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@RoleID", SqlDbType.VarChar,10);
                prm.Value = objRole[i].RoleID;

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
        return ht;
    }

    public static int DeleteRole(string roleid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_ROLE", con);
        com.CommandType = CommandType.StoredProcedure;
        // Role ID
        com.Parameters.Add("@RoleID", SqlDbType.VarChar,10);
        com.Parameters["@RoleID"].Value = roleid;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        int result = 0;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        try
        {
            result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        }
        finally
        {
            con.Close();
        }
        return result;
    }
}
