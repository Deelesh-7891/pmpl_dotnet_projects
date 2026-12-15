using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for RequestTemplateDB
/// </summary>
public class RequestTemplateDB
{
	public RequestTemplateDB()
	{
		//
	}
    /// <summary>
    ///  To Get Request template list
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetRequestTemplateList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT TempID,TempName,TempComment,TempStatus,TempSubject,Status FROM RequestTemplate";
               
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
    ///  To get request template list by tempid
    /// </summary>
    /// <param name="tempid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetTemplateByID(int tempid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (tempid > 0)
            queryString = "SELECT TempID,TempName,TempComment,TempStatus,CatID,SubCatID,ItemCode,TempSubject,TempDesc,TempResolution,Status FROM RequestTemplate where (TempID=@tempid)";
        else
            queryString = string.Empty;

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (tempid > 0)
        {
            dbParam.ParameterName = "@tempid";
            dbParam.Value = tempid;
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
    ///  To add update request template
    /// </summary>
    /// <param name="rt"></param>
    /// <returns></returns>
    public static int AddUpdateRequestTemplate(RequestTemplate rt)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_REQ_TEMPLATE", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // TempID
        prm = com.Parameters.Add("@TempID", SqlDbType.Int);
        prm.Value = rt.TempID;
        // TempName
        prm = com.Parameters.Add("@TempName", SqlDbType.VarChar, 20);
        prm.Value = rt.TempName;
        // TempComment
        prm = com.Parameters.Add("@TempComment", SqlDbType.VarChar, 50);
        if ( rt.TempComment == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = rt.TempComment;
        // Temp Status
        prm = com.Parameters.Add("@TempStatus", SqlDbType.VarChar, 20);
        prm.Value = rt.TempStatus;
        // Category ID
        prm = com.Parameters.Add("@CatID", SqlDbType.Int);
        prm.Value = rt.CatID;
        // SubCategory ID
        prm = com.Parameters.Add("@SubCatID", SqlDbType.Int);
        prm.Value = rt.SubCatID;
        // Item Code
        prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
        prm.Value = rt.ItemCode;
        // TempSubject
        prm = com.Parameters.Add("@TempSubject", SqlDbType.VarChar, 100);
        prm.Value = rt.TempSubject;
        // TempDesc
        prm = com.Parameters.Add("@TempDesc", SqlDbType.VarChar);
        prm.Value = rt.TempDesc;
        // TempResolution"
        prm = com.Parameters.Add("@TempResolution", SqlDbType.VarChar);
        prm.Value = rt.TempResolution;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = rt.TransBy;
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
    /// To Update Request template status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetRequestTemplateStatus(Hashtable htUser)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [RequestTemplate] SET [Status]=@status,[UpdatedBy]=@transby,[UpdatedOn]=getdate() WHERE ([TempID] = @tempid)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // tempid
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@tempid";
        dbParam.Value = htUser["tempid"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // status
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
}
