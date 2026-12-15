using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for PriorityDB
/// </summary>
public class PriorityDB
{
	public PriorityDB()
	{
        //
	}
    /// <summary>
    /// To get priority data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetPriorityData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT PrID,PrName,PrDesc,PrColor FROM PriorityMaster  ORDER BY PrName;";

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
    /// To get Priority data by priority id
    /// </summary>
    /// <param name="priorityid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetPriorityData(int priorityid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (priorityid > 0)
            queryString = "SELECT PrID,PrName,PrDesc,PrColor FROM PriorityMaster  ORDER BY PrName WHERE (PrID = @PrID) ORDER BY PrName;";
        else
            queryString = "SELECT PrID,PrName,PrDesc,PrColor FROM PriorityMaster  ORDER BY PrName;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (priorityid > 0)
        {
            dbParam.ParameterName = "@priorityid";
            dbParam.Value = priorityid;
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
    /// add/update priority master 
   /// </summary>
   /// <param name="p1"></param>
   /// <returns></returns>
    public static int AddUpdatePriority(Priority p1)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_PRIORITY", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // PriorityID
        prm = com.Parameters.Add("@PrID", SqlDbType.Int);
        prm.Value =p1.PrID;
        // Priority Name
        prm = com.Parameters.Add("@PrName", SqlDbType.VarChar, 30);
        prm.Value = p1.PrName;
        // Priority Desc
        prm = com.Parameters.Add("@PrDesc", SqlDbType.VarChar, 50);
        prm.Value = p1.PrDesc;
        // Priority Color
        prm = com.Parameters.Add("@PrColor", SqlDbType.VarChar, 20);
        prm.Value = p1.PrColor;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = p1.TransBy;
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;

        int result = 0;
        con.Open();
        try
        {
            com.ExecuteNonQuery();
            result = Convert.ToInt32(com.Parameters["@Success"].Value);
        }
        finally
        {
            con.Close();
        }
        return result;
    }

    /// <summary>
    /// To delete priority records
    /// </summary>
    /// <param name="lc"></param>
    /// <returns></returns>
    public static int Delete_Priority(int priorityid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_PRIORITY", con);
        com.CommandType = CommandType.StoredProcedure;
        // Priority ID
        com.Parameters.Add("@PrID", SqlDbType.Int);
        com.Parameters["@PrID"].Value = priorityid;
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
    public static Hashtable RemovePriority(Priority[] objPriority)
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

            for (int i = 0; i < objPriority.Length; i++)
            {
                com = new SqlCommand("DELETE_Priority", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@PrID", SqlDbType.Int);
                prm.Value = objPriority[i].PrID;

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

  
}
