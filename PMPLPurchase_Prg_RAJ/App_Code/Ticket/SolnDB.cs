using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for SolnDB
/// </summary>
public class SolnDB
{
	public SolnDB()
	{
		//
	}

    /// <summary>
    /// To retreive all Solutions Details by status
    /// </summary>
    /// <param name="status"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSolnData(string status,string keysearch)
    {
        string connString = Constants.conString;//Contents,
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT SolID,Title,Topic,Keywords,Comments,Attachment,PublishInSSP,No_Views,Status,Convert(varchar,CreatedOn,103) AS CreatedOn,CreatedBy,(select ((empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end))) from usermaster where UserID=Solution.CreatedBy) AS CreatedByName,Convert(varchar,ApprovedOn,103) AS ApprovedOn,ApprovedBy FROM Solution where 1=1";
        if (status != "0")
            queryString += " AND Status=@status AND PublishInSSP=1";
        if(keysearch !="")
            queryString += " AND (Title like @keysearch OR Contents like @keysearch OR Topic like @keysearch OR Keywords like @keysearch OR Comments like @keysearch)";
        queryString += " ORDER BY SolID;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        if (keysearch != "0")
        {
            System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@keysearch";
            dbParam.Value ="%"+ keysearch + "%"; 
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }
        if (status != "")
        {
            System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@status";
            dbParam.Value = status;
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
    /// To retreive all Solution Data w.r.t SolnID
    /// </summary>
    /// <param name="solnId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSolnData(int solnId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT SolID,Title,Contents,Topic,Keywords,Comments,Attachment,ISNULL(PublishInSSP,0) as PublishInSSP,No_Views,Status,ApprovedOn,ApprovedBy FROM Solution ORDER BY SolID;";

        if (solnId > 0)
        {
            queryString = "SELECT SolID,Title,Contents,Topic,Keywords,Comments,Attachment,ISNULL(PublishInSSP,0) as PublishInSSP,No_Views,Status,ApprovedOn,ApprovedBy FROM Solution WHERE SolID=@solnid;";
            queryString += "SELECT AttachID,AttachName,FileName,Size,'U' AS Status FROM KBAttachment WHERE SolID=@solnid;";
        }
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (solnId > 0)
        {
            dbParam.ParameterName = "@solnid";
            dbParam.Value = solnId;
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
    /// To Delete Solution record w.r.t SolID
    /// </summary>
    /// <param name="solId"></param>
    /// <returns></returns>
    public static int DeleteSolnData(int solId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM KBAttachment WHERE  SolID=@SolID;";
        queryString += "DELETE FROM Solution WHERE SolID=@SolID;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@SolID";
        dbParam.Value = solId;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        //
        int rowsAffected = 0;
        dbConn.Open();
        try
        {
            rowsAffected = dbCommand.ExecuteNonQuery();
        }
        finally
        {
            dbConn.Close();
        }
        return rowsAffected;
    }
    /// <summary>
    /// To Approve Solution
    /// </summary>
    /// <param name="status"></param>
    /// <param name="solid"></param>
    /// <param name="transBy"></param>
    /// <returns></returns>
    public static int ApproveSolnData(string status, int solid, int transBy)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE Solution SET Status=@status,ApprovedOn=GetDate(),ApprovedBy=@transBy WHERE SolID=@solId;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = status;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        //
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@solId";
        dbParam.Value = solid;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        //
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transBy";
        dbParam.Value = transBy;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        //
        int rowsAffected = 0;
        dbConn.Open();
        try
        {
            rowsAffected = dbCommand.ExecuteNonQuery();
        }
        finally
        {
            dbConn.Close();
        }
        return rowsAffected;
    }
    /// <summary>
    /// To add/update Solution Data
    /// </summary>
    /// <param name="soln"></param>
    /// <returns></returns>
    public static Hashtable AddUpdateSoln(Solution soln)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_SOLUTION", con);
        com.CommandType = CommandType.StoredProcedure;
        // SolID
        SqlParameter prm = com.Parameters.Add("@SolID", SqlDbType.Int);
        prm.Value = soln.SolID;
        prm.Direction = ParameterDirection.InputOutput;
        // Title
        prm = com.Parameters.Add("@Title", SqlDbType.NVarChar, 100);
        prm.Value = soln.Title;
        // Contents
        prm = com.Parameters.Add("@Contents", SqlDbType.NVarChar, 3000);
        prm.Value = soln.Contents;
        // Topic
        prm = com.Parameters.Add("@Topic", SqlDbType.NVarChar,50);
        prm.Value = soln.Topic;
        // Keywords
        prm = com.Parameters.Add("@Keywords", SqlDbType.NVarChar,150);
        prm.Value = soln.Keywords;
        // Comments
        prm = com.Parameters.Add("@Comments", SqlDbType.NVarChar, 500);
        if (soln.Comments != string.Empty)
        {
            prm.Value = soln.Comments;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null; 
        }
        // Publish in self-service portal
        prm = com.Parameters.Add("@PublishInSSP", SqlDbType.Bit);
        if (soln.PublishInSSP == true)
        {
            prm.Value = soln.PublishInSSP;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlBoolean.False;
        }
        // no of views
        prm = com.Parameters.Add("@No_Views", SqlDbType.Int);
        if (soln.No_Views > 0)
        {
            prm.Value = soln.No_Views;
        }
        else
        {
            prm.Value = 0;
        }
        // Status
        prm = com.Parameters.Add("@Status", SqlDbType.NVarChar, 15);
        prm.Value = soln.Status;
        //------
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = soln.TransBy;
        //-----
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;

        Hashtable ht = new Hashtable();
        con.Open();
        try
        {
            com.ExecuteNonQuery();
            int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
            ht.Add("Result", result);
            if (result == 1)
            {
                ht.Add("SolID", com.Parameters["@SolID"].Value.ToString());
            }
        }
        finally
        {
            con.Close();
        }
        return ht;
    }
    /// <summary>
    /// To add/update solution attachment data
    /// </summary>
    /// <param name="kbattach"></param>
    /// <returns></returns>
    public static Hashtable AddUpdateKBAttach(KBAttachment kbattach)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_KBAttach", con);
        com.CommandType = CommandType.StoredProcedure;
        // AttachID
        SqlParameter prm = com.Parameters.Add("@AttachID", SqlDbType.NVarChar, 30);
        prm.Value = kbattach.AttachID;
        prm.Direction = ParameterDirection.InputOutput;
        // Solution ID
        prm = com.Parameters.Add("@SolID", SqlDbType.Int);
        prm.Value = kbattach.SolID;
        // File Name
        prm = com.Parameters.Add("@FileName", SqlDbType.NVarChar, 100);
        prm.Value = kbattach.FileName;
        // File Extn
        prm = com.Parameters.Add("@FileExtn", SqlDbType.NVarChar, 6);
        prm.Value = kbattach.FileExtn;
        // File Size
        prm = com.Parameters.Add("@Size", SqlDbType.NVarChar, 50);
        prm.Value = kbattach.Size;
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;

        Hashtable ht = new Hashtable();
        con.Open();
        try
        {
            com.ExecuteNonQuery();
            int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
            ht.Add("Result", result);
            if (result == 1)
            {
                ht.Add("AttachID", com.Parameters["@AttachID"].Value.ToString());
            }
        }
        finally
        {
            con.Close();
        }
        return ht;
    }
    /// <summary>
    /// To delete solution attachment
    /// </summary>
    /// <param name="attachId"></param>
    /// <returns></returns>
    public static int DeleteKBAttach(string attachId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM KBAttachment WHERE AttachID=@attachId;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@attachId";
        dbParam.Value = attachId;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        //
        int rowsAffected = 0;
        dbConn.Open();
        try
        {
            rowsAffected = dbCommand.ExecuteNonQuery();
        }
        finally
        {
            dbConn.Close();
        }
        return rowsAffected;
    }
}

