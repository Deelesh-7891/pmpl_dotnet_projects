using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for LevelData
/// </summary>
public class LevelDB
{
	public LevelDB()
	{
		//
	}
    /// <summary>
    /// To get Level data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetLevelData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);       
        string queryString = "SELECT LevelID,LevelName,Leveldesc FROM LevelMaster  ORDER BY LevelName;";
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
    /// To retireve level data by level id
    /// </summary>
    /// <param name="levelid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetLevelData(int levelid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;
        if (levelid > 0)
            queryString = "SELECT LevelID,LevelName,Leveldesc FROM LevelMaster  ORDER BY LevelName WHERE (LevelID = @LevelID) ORDER BY LevelName;";
        else
            queryString = "SELECT LevelID,LevelName,Leveldesc FROM LevelMaster  ORDER BY LevelName;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (levelid > 0)
        {
            dbParam.ParameterName = "@levelid";
            dbParam.Value = levelid;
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
    ///  add/update level master 
    /// </summary>
    /// <param name="l1"></param>
    /// <returns></returns>
    public static int AddUpdateLevel(Level l1)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_LEVEL", con);
        com.CommandType = CommandType.StoredProcedure;
        // LevelID
        SqlParameter prm = com.Parameters.Add("@LevelID", SqlDbType.Int);
        prm.Value = l1.LevelID;
        // Level Name
        prm = com.Parameters.Add("@LevelName", SqlDbType.VarChar, 15);
        prm.Value = l1.LevelName;
        // Level Description
        prm = com.Parameters.Add("@LevelDesc", SqlDbType.VarChar,50);
        prm.Value = l1.LevelDesc;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = l1.TransBy;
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
    ///  To delete level records
    /// </summary>
    /// <param name="levelid"></param>
    /// <returns></returns>
    public static int Delete_Level(int levelid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_LEVEL", con);
        com.CommandType = CommandType.StoredProcedure;
        // Level ID
        com.Parameters.Add("@LevelID", SqlDbType.Int);
        com.Parameters["@LevelID"].Value = levelid;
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
    public static Hashtable RemoveLevel(Level[] objLevel)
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

            for (int i = 0; i < objLevel.Length; i++)
            {
                com = new SqlCommand("DELETE_LEVEL", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@LevelID", SqlDbType.Int);
                prm.Value = objLevel[i].LevelID;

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
