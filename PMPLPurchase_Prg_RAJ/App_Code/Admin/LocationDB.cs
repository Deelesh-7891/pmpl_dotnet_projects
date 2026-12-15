using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for LocationDB
/// </summary>
public class LocationDB
{
	public LocationDB()
	{
        //
	}
   /// <summary>
    /// To retrieve all Location data
   /// </summary>
   /// <returns></returns>
    public static System.Data.DataSet GetLocationData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT LocID,LocName,LocDesc,Status FROM [LocationMaster]";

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
    /// To retireve Location data by location ID
   /// </summary>
   /// <param name="lcid"></param>
   /// <returns></returns>
    public static System.Data.DataSet GetLocationData(int lcid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (lcid > 0)
            queryString = "SELECT DISTINCT LocID,LocName,LocDesc,Status FROM [LocationMaster] WHERE ([LocID] = @lcid)";
        else
            queryString = "SELECT DISTINCT LocID,LocName,LocDesc,Status FROM [LocationMaster]";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (lcid > 0)
        {
            dbParam.ParameterName = "@lcid";
            dbParam.Value = lcid;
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
    /// To get list of Location
   /// </summary>
   /// <returns></returns>
    public static System.Data.DataSet GetLocationList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT LocID,LocName FROM [LocationMaster] WHERE Status=1;";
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
    /// add/update Location master 
   /// </summary>
   /// <param name="lc"></param>
   /// <returns></returns>
    public static int AddUpdateLocation(Location lc)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_LOCATION", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;

        // Location Code
        prm = com.Parameters.Add("@loc_code", SqlDbType.NVarChar, 50);
        prm.Value = lc.LocationCode;
        // Location Name
        prm = com.Parameters.Add("@loc_name", SqlDbType.NVarChar, 50);
        prm.Value = lc.Name;
        // Location Address
        prm = com.Parameters.Add("@address", SqlDbType.NVarChar, 100);
        prm.Value = lc.Address;
        //Location City
        prm = com.Parameters.Add("@city", SqlDbType.NVarChar, 50);
        prm.Value = lc.City;
        //Location State
        prm = com.Parameters.Add("@state", SqlDbType.NVarChar,50);
        prm.Value = lc.State;
        //Location Status
        prm = com.Parameters.Add("@loc_status", SqlDbType.NVarChar, 50);
        prm.Value = lc.LocationStatus;

        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = lc.TransBy;

        prm = com.Parameters.Add("@status", SqlDbType.Bit);
        prm.Value = lc.Status;

        prm = com.Parameters.Add("@TransMode", SqlDbType.Char, 2);
        prm.Value = lc.TransMode;

        //-----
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
    /// To change location status
   /// </summary>
   /// <param name="lc"></param>
   /// <returns></returns>
    public static int Status_Location(Location lc)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("UPDATE_STATUS_LOCATION", con);
        com.CommandType = CommandType.StoredProcedure;
        // ID
        //com.Parameters.Add("@ID", SqlDbType.Int);
        //com.Parameters["@ID"].Value = lc.LocID;        
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = lc.Status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = lc.TransBy;
        // Success
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        con.Close();
        return result;
    }

    /// <summary>
    /// To Delete Multiple Records
    /// </summary>
    /// <param name="objCat"></param>
    /// <returns></returns>
    public static Hashtable RemoveLocation(Location[] objLoc)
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

            for (int i = 0; i < objLoc.Length; i++)
            {
                com = new SqlCommand("DELETE_LOCATION", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                //prm = com.Parameters.Add("@LocID", SqlDbType.Int);
                //prm.Value = objLoc[i].LocID;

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

    public static int DeleteLocation(int locid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_LOCATION", con);
        com.CommandType = CommandType.StoredProcedure;
        // Category ID
        com.Parameters.Add("@LocID", SqlDbType.Int);
        com.Parameters["@LocID"].Value = locid;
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
