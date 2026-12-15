using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for ModeData
/// </summary>
public class ModeDB
{
	public ModeDB()
	{
        //
	}
    /// <summary>
    /// To get mode data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetModeData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);       
        string queryString = "SELECT ModeID,ModeName,Modedesc FROM ModeMaster  ORDER BY ModeName;";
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
    /// To get mode data by Mode id
    /// </summary>
    /// <param name="modeid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetModeData(int modeid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (modeid > 0)
            queryString = "SELECT ModeID,ModeName,Modedesc FROM ModeMaster  ORDER BY ModeName WHERE (ModeID = @ModeID) ORDER BY ModeName;";
        else
            queryString = "SELECT ModeID,ModeName,Modedesc FROM ModeMaster  ORDER BY ModeName;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (modeid > 0)
        {
            dbParam.ParameterName = "@modeid";
            dbParam.Value = modeid;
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
    /// add/update mode master 
   /// </summary>
   /// <param name="m1"></param>
   /// <returns></returns>
    public static int AddUpdateMode(Mode m1)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_MODE", con);
        com.CommandType = CommandType.StoredProcedure;
        // Mode ID
        SqlParameter prm = com.Parameters.Add("@ModeID", SqlDbType.Int);
        prm.Value =m1.ModeID;
        // Mode Name
        prm = com.Parameters.Add("@ModeName", SqlDbType.VarChar, 15);
        prm.Value = m1.ModeName;
        // Mode Description
        prm = com.Parameters.Add("@ModeDesc", SqlDbType.VarChar, 50);
        prm.Value = m1.ModeDesc;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = m1.TransBy;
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
    /// To delete Mode records
   /// </summary>
   /// <param name="modeid"></param>
   /// <returns></returns>
    public static int Delete_Mode(int modeid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_MODE", con);
        com.CommandType = CommandType.StoredProcedure;
        // ModeID
        com.Parameters.Add("@ModeID", SqlDbType.Int);
        com.Parameters["@ModeID"].Value = modeid;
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
    public static Hashtable RemoveMode(Mode[] objMode)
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

            for (int i = 0; i < objMode.Length; i++)
            {
                com = new SqlCommand("DELETE_MODE", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@ModeID", SqlDbType.Int);
                prm.Value = objMode[i].ModeID;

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
