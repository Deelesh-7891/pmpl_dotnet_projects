using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for RequestStatusDB
/// </summary>
public class RequestStatusDB
{
	public RequestStatusDB()
	{
		//
	}
  /// <summary>
    /// To retrieve all RequestStatus data
  /// </summary>
  /// <returns></returns>
    public static System.Data.DataSet GetRequestStatusData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT StatusID,StatusName,StatusDesc FROM [StatusMaster] ORDER BY StatusName";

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
    /// To retireve RequestStatus data by desigid
   /// </summary>
   /// <param name="statid"></param>
   /// <returns></returns>
    public static System.Data.DataSet GetRequestStatusData(int statid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (statid > 0)
            queryString = "SELECT DISTINCT StatusID,StatusName,StatusDesc FROM [StatusMaster] WHERE ([StatusID]=@statid) ORDER BY StatusName";
        else
            queryString = "SELECT DISTINCT StatusID,StatusName,StatusDesc FROM [StatusMaster] ORDER BY StatusName";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (statid > 0)
        {
            dbParam.ParameterName = "@statid";
            dbParam.Value = statid;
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
    ///  add/update RequestStatus master 
   /// </summary>
   /// <param name="Rst"></param>
   /// <returns></returns>
    public static int AddUpdateRequestStatus(RequestStatus Rst)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_REQUESTSTATUS", con);
        com.CommandType = CommandType.StoredProcedure;
        // Status ID 
        SqlParameter prm = com.Parameters.Add("@StatusID", SqlDbType.Int);
        prm.Value = Rst.StatusID;
        // Status Name
        prm = com.Parameters.Add("@StatusName", SqlDbType.VarChar, 20);
        prm.Value = Rst.StatusName;
        // Status Description
        prm = com.Parameters.Add("@StatusDesc", SqlDbType.VarChar, 100);
        prm.Value = Rst.StatusDesc;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = Rst.TransBy;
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
    /// To delete Request Status
    /// </summary>
    /// <param name="statusid"></param>
    /// <returns></returns>
    public static int DeleteRequestStatus(int statusid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_REQUESTSTATUS", con);
        com.CommandType = CommandType.StoredProcedure;
        // Category ID
        com.Parameters.Add("@StatusID", SqlDbType.Int);
        com.Parameters["@StatusID"].Value = statusid;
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

    /// <summary>
    /// To Delete Multiple Records
    /// </summary>
    /// <param name="objReqStat"></param>
    /// <returns></returns>
    public static Hashtable RemoveRequsetStatus(RequestStatus[] objReqStat)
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

            for (int i = 0; i < objReqStat.Length; i++)
            {
                com = new SqlCommand("DELETE_REQUESTSTATUS", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@StatusID", SqlDbType.Int);
                prm.Value = objReqStat[i].StatusID;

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
