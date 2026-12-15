using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for PlantDB
/// </summary>
public class PlantDB
{
	public PlantDB()
	{	
	    //
	}
    /// <summary>
    /// To retrieve all Plant  data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetPlantData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT DISTINCT PlantID,PlantName,Status FROM [PlantMaster]";
        string queryString = "SELECT P.PlantID,P.PlantName,P.LocID,L.LocName,P.Status FROM PlantMaster P INNER JOIN LocationMaster L ON P.LocID=L.LocID ORDER BY P.PlantName;";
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
    /// To retireve plant data by plant id
   /// </summary>
   /// <param name="plantid"></param>
   /// <returns></returns>
    public static System.Data.DataSet GetPlantData(int plantid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (plantid > 0)
            queryString="SELECT P.PlantID,P.PlantName,P.LocID,L.LocName,P.Status FROM PlantMaster P INNER JOIN LocationMaster L ON P.LocID=L.LocID WHERE (P.PlantID = @plantid) ORDER BY P.PlantName;";
        else
            queryString = "SELECT P.PlantID,P.PlantName,P.LocID,L.LocName,P.Status FROM PlantMaster P INNER JOIN LocationMaster L ON P.LocID=L.LocID ORDER BY P.PlantName;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (plantid > 0)
        {
            dbParam.ParameterName = "@plantid";
            dbParam.Value = plantid;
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
    /// add/update plant master 
   /// </summary>
   /// <param name="pl"></param>
   /// <returns></returns>
    public static int AddUpdatePlant(Plant pl)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_PLANT", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Plant ID
        prm = com.Parameters.Add("@PlantID", SqlDbType.Int);
        prm.Value = pl.PlantID;
        // Plant Name
        prm = com.Parameters.Add("@PlantName", SqlDbType.VarChar, 25);
        prm.Value = pl.PlantName;
        // Loc ID
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = pl.LocID;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = pl.TransBy;
        //Success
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
    /// To change Plant status
  /// </summary>
  /// <param name="pl"></param>
  /// <returns></returns>
    public static int Status_Plant(Plant pl)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("UPDATE_STATUS_PLANT", con);
        com.CommandType = CommandType.StoredProcedure;
        // Plant ID
        com.Parameters.Add("@PlantID", SqlDbType.Int);
        com.Parameters["@PlantID"].Value = pl.PlantID;
        // Location ID
        com.Parameters.Add("@LocID", SqlDbType.Int);
        com.Parameters["@LocID"].Value = pl.LocID;
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = pl.Status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = pl.TransBy;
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

    public static Hashtable RemovePlant(Plant[] objPlant)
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

            for (int i = 0; i < objPlant.Length; i++)
            {
                com = new SqlCommand("DELETE_PLANT", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@PlantID", SqlDbType.Int);
                prm.Value = objPlant[i].PlantID;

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

    public static int DeletePlant(int plantid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_PLANT", con);
        com.CommandType = CommandType.StoredProcedure;
        // Plant ID
        com.Parameters.Add("@PlantID", SqlDbType.Int);
        com.Parameters["@PlantID"].Value = plantid;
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
