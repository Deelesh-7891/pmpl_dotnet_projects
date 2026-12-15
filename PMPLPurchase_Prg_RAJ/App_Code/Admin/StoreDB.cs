using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for StoreDB
/// </summary>
public class StoreDB
{    
	public StoreDB()
	{
        //
	}
    /// <summary>
    /// To retrieve all Store data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetStoreData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT S.StoreID,S.StoreName,S.LocId,L.LocName,S.Status FROM StoreMaster S INNER JOIN LocationMaster L ON S.LocID=L.LocID ORDER BY S.StoreName";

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
    /// To retireve store data by storeid
    /// </summary>
    /// <param name="storeid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetStoreData(int storeid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (storeid > 0)
            queryString = "SELECT S.StoreID,S.StoreName,S.LocId,L.LocName,S.Status FROM StoreMaster S INNER JOIN LocationMaster L ON S.LocID=L.LocID where (S.StoreID=@storeid) ORDER BY S.StoreName";
        else
            queryString = "SELECT S.StoreID,S.StoreName,S.LocId,L.LocName,S.Status FROM StoreMaster S INNER JOIN LocationMaster L ON S.LocID=L.LocID ORDER BY S.StoreName";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (storeid > 0)
        {
            dbParam.ParameterName = "@storeid";
            dbParam.Value = storeid;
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
    /// add/update store master 
    /// </summary>
    /// <param name="st"></param>
    /// <returns></returns>
    public static int AddUpdateStore(Store st)
    {        
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_STORE", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Store ID
        prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
        prm.Value = st.StoreID;
        // Store Name
        prm = com.Parameters.Add("@StoreName", SqlDbType.VarChar, 25);
        prm.Value = st.StoreName;
        // Loc ID
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = st.LocID;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = st.TransBy;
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
    /// To change Store status
    /// </summary>
    /// <param name="st"></param>
    /// <returns></returns>
    public static int Status_Store(Store st)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("UPDATE_STATUS_STORE", con);
        com.CommandType = CommandType.StoredProcedure;
        // Plant ID
        com.Parameters.Add("@StoreID", SqlDbType.Int);
        com.Parameters["@StoreID"].Value = st.StoreID;

        // Location ID
        com.Parameters.Add("@LocID", SqlDbType.Int);
        com.Parameters["@LocID"].Value = st.LocID;

        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = st.Status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = st.TransBy;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        con.Close();
        return result;
    }
    public static int Delete_Store(int storeid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_STORE", con);
        com.CommandType = CommandType.StoredProcedure;
        // Store ID
        com.Parameters.Add("@StoreID", SqlDbType.Int);
        com.Parameters["@StoreID"].Value = storeid;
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
    public static Hashtable RemoveStore(Store[] objStore)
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

            for (int i = 0; i < objStore.Length; i++)
            {
                com = new SqlCommand("DELETE_STORE", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
                prm.Value = objStore[i].StoreID;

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
