using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for ProblemTypeDB
/// </summary>
public class ProblemTypeDB
{
	public ProblemTypeDB()
	{
        //
	}
    /// <summary>
    /// To retrieve all ProblemType  data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetProblemTypeData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT ProbID,ProbDesc,Status FROM [ProblemTypeMaster]";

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
    /// To retireve ProblemType data by probid
    /// </summary>
    /// <param name="probid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetProblemTypeData(int probid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (probid > 0)
            queryString = "SELECT DISTINCT ProbID,ProbDesc,Status FROM [ProblemTypeMaster] WHERE ([ProbID] = @probid)";
        else
            queryString = "SELECT DISTINCT ProbID,ProbDesc,Status FROM [ProblemTypeMaster]";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (probid > 0)
        {
            dbParam.ParameterName = "@probid";
            dbParam.Value = probid;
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
    /// To get list of ProblemType
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetProblemTypeList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT ProbID,ProbDesc FROM [ProblemTypeMaster] WHERE Status=1;";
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
    ///  add/update ProblemType master
    /// </summary>
    /// <param name="pb"></param>
    /// <returns></returns>
    public static int AddUpdateProbType(ProblemType pb)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_PROBLEMTYPE", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Problem ID
        prm = com.Parameters.Add("@ProbID", SqlDbType.Int);
        prm.Value = pb.ProbID;
        // Problem description
        prm = com.Parameters.Add("@ProbDesc", SqlDbType.VarChar, 50);
        prm.Value = pb.ProbDesc;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = pb.TransBy;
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
    /// To update problemtype statusTo update problemtype status
   /// </summary>
   /// <param name="htUser"></param>
   /// <returns></returns>
    public static int SetProblemTypeStatus(Hashtable htUser)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [ProblemTypeMaster] SET [Status]=@status,[UpdatedBy]=@transby,[UpdatedOn]=getdate() WHERE ([ProbID] = @probID)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // ProbID
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@probID";
        dbParam.Value = htUser["probID"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // Status
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = htUser["status"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // Transby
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
}
