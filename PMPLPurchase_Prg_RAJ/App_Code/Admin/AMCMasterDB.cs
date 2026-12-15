using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for AMCMasterDB
/// </summary>
public class AMCMasterDB
{
	public AMCMasterDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    /// <summary>
    /// To gegt AMCMaster data
    /// </summary>
    /// <param name="aid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetAMCMasterData(int aid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT SolID,Title,Contents,Topic,Keywords,Comments,Attachment,ISNULL(PublishInSSP,0) as PublishInSSP,No_Views,Status,ApprovedOn,ApprovedBy FROM Solution ORDER BY SolID;";
        string querystring = "Select AttachID,AID,AttachName,FileName,Size from AMC_Attachment";

        if (aid > 0)
        {
            querystring = "Select AttachID,AID,AttachName,FileName,Size from AMC_Attachment where AID=@AID;";

           // queryString = "SELECT SolID,Title,Contents,Topic,Keywords,Comments,Attachment,ISNULL(PublishInSSP,0) as PublishInSSP,No_Views,Status,ApprovedOn,ApprovedBy FROM Solution WHERE SolID=@solnid;";
            //queryString += "SELECT AttachID,AttachName,FileName,Size,'U' AS Status FROM KBAttachment WHERE SolID=@solnid;";
        }
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = querystring;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (aid > 0)
        {
            dbParam.ParameterName = "@aid";
            dbParam.Value =aid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static int Delete_AMC(int amcid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_AMCGROUP", con);
        com.CommandType = CommandType.StoredProcedure;
        // Level ID
        com.Parameters.Add("@AMCID", SqlDbType.Int);
        com.Parameters["@AMCID"].Value = amcid;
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
 ///  To delete AMCMaster Data
 /// </summary>
 /// <param name="aid"></param>
 /// <returns></returns>
    public static int DeleteSingleAMC(int aid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM AMC_Master WHERE AID=@aid";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@aid";
        dbParam.Value = aid;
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

    public static int DeleteAMCMaster(int aid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM AMC_Attachment WHERE  AID=@aid;";
        queryString += "DELETE FROM AMC_Master WHERE AID=@aid;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@aid";
        dbParam.Value = aid;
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
   ///  To add/Update Amcmaster
   /// </summary>
   /// <param name="amcmaster"></param>
   /// <returns></returns>    
    public static Hashtable AddUpdateAMCMaster(AMCMaster[] amcmaster)
    {
        string strSuccess = string.Empty;
        bool itemSuccess = true;
        int result = 0;
        Hashtable ht = new Hashtable();
        SqlConnection con = new SqlConnection(Constants.conString);

        try
        {
            con.Open();
            SqlTransaction InvTransaction = con.BeginTransaction();
            SqlCommand com;
            SqlParameter prm;
            int count = 0;

            for (int i = 0; i < amcmaster.Length; i++)
            {
                com = new SqlCommand("ADD_UPDATE_NEWAMC", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //SolID
                prm = com.Parameters.Add("@AID", SqlDbType.Int);
                prm.Value = amcmaster[i].AID;
                // Title
                prm = com.Parameters.Add("@AMCID", SqlDbType.Int);
                prm.Value = amcmaster[i].AMCID;
                // Contents
                prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
                prm.Value = amcmaster[i].SystemID;
                // Topic
                prm = com.Parameters.Add("@ISAMC", SqlDbType.Bit);
                prm.Value = amcmaster[i].ISAMC;
                // Keywords
                prm = com.Parameters.Add("@Amc_Amount", SqlDbType.Decimal);
                prm.Value = amcmaster[i].Amc_Amount;
                //--- Mode
                prm = com.Parameters.Add("@Mode", SqlDbType.Char,1);
                prm.Value = amcmaster[i].Mode;
                //------------------
                prm = com.Parameters.Add("@Cnt", SqlDbType.Int);
                //prm.Direction = ParameterDirection.Input;
                prm.Value = count;

                // SerialNum
                prm = com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
                //prm.Value = amcmaster[i].SerialNum;
                if (amcmaster[i].SerialNum != string.Empty)
                    prm.Value = amcmaster[i].SerialNum;
                else
                    prm.Value = System.Data.SqlTypes.SqlString.Null;

                // ProductNo
                prm = com.Parameters.Add("@ProductNo", SqlDbType.VarChar, 50);
                //prm.Value = amcmaster[i].ProductNo;
                if (amcmaster[i].ProductNo != string.Empty)
                    prm.Value = amcmaster[i].ProductNo;
                else
                    prm.Value = System.Data.SqlTypes.SqlString.Null;

                //------------------
                prm = com.Parameters.Add("@Success", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;

                //try
                //{

                com.ExecuteNonQuery();
                strSuccess = com.Parameters["@Success"].Value.ToString();                
                count++;
                //if (strSuccess == "1")
                //{
                //    //ht.Add("Result", com.Parameters["@AttachID"].Value.ToString());
                //}
                if (result == 1)
                {
                    ht.Add("AID", com.Parameters["@AID"].Value.ToString());
                }
                if (strSuccess == "1")
                {
                    itemSuccess = true;
                }
                else if (strSuccess == "0")
                {
                    itemSuccess = false;
                    break;
                }
            }

            if (itemSuccess)
            {
                result = 1;
               
                InvTransaction.Commit();
            }
            else
            {
                result = 0;
                InvTransaction.Rollback();
            }
        }
        finally
        {
            con.Close();
        }
        ht.Add("Result", result);
        return ht;

    }    
    
   /// <summary>
   ///  To add/update AMC attachment
   /// </summary>
   /// <param name="amcattach"></param>
   /// <returns></returns>
    public static Hashtable AddUpdateAMCAttach(AMCAttachment amcattach)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_AMCAttachFile", con);
        com.CommandType = CommandType.StoredProcedure;
        // AttachID
        SqlParameter prm = com.Parameters.Add("@AttachID", SqlDbType.NVarChar, 30);
        prm.Value = amcattach.AttachID;
        prm.Direction = ParameterDirection.InputOutput;
        // AID
        prm = com.Parameters.Add("@AMCID", SqlDbType.Int);
        prm.Value = amcattach.AMCID;
        // File Name
        prm = com.Parameters.Add("@FileName", SqlDbType.NVarChar, 100);
        prm.Value = amcattach.FileName;
        // File Extn
        prm = com.Parameters.Add("@FileExtn", SqlDbType.NVarChar, 6);
        prm.Value = amcattach.FileExtn;
        // File Size
        prm = com.Parameters.Add("@Size", SqlDbType.NVarChar, 50);
        prm.Value = amcattach.Size;

        // Count
        prm = com.Parameters.Add("@Cnt", SqlDbType.Int);
        prm.Value = amcattach.Cnt;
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
    public static int DeleteAMCAttach(string attachId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM AMC_Attachment WHERE AttachID=@attachId;";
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
