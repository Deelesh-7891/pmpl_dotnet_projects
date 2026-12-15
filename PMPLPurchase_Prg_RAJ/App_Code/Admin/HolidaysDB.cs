using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for HolidaysDB
/// </summary>
public class HolidaysDB
{
	public HolidaysDB()
	{
		//
	}
    /// <summary>
    /// To retrieve all Holidays data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetHoliData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT HM.HoliID,HM.LocID,LM.LocName,Convert(varchar,HM.HDate,103) AS HDate,HM.HDesc,"
        + "HM.IsRecurring,HM.Status FROM HolidayMaster HM INNER JOIN  LocationMaster LM ON HM.LocID=LM.LocID";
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
    /// To retireve holidays data by holiid
    /// </summary>
    /// <param name="holiid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetHoliData(int holiid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (holiid > 0)
            queryString = "SELECT DISTINCT HoliID,LocID,HDate,HDesc,IsRecurring,Status FROM [HolidayMaster]"
                         + "WHERE ([HoliID] = @holiid)";
        else
            queryString = "SELECT DISTINCT HoliID,LocID,HDate,HDesc,IsRecurring,Status FROM [HolidayMaster]";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (holiid > 0)
        {
            dbParam.ParameterName = "@vendid";
            dbParam.Value = holiid;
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
    /// add/update holiday master 
    /// </summary>
    /// <param name="holiday"></param>
    /// <returns></returns>
    public static int AddUpdateHoliday(Holidays holiday)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_HOLIDAYS", con);
        com.CommandType = CommandType.StoredProcedure;
        //Holi ID
        SqlParameter prm = com.Parameters.Add("@HoliID", SqlDbType.Int);
        prm.Value = holiday.HoliID;
        // LocID
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = holiday.LocID;
        // HDate
        prm = com.Parameters.Add("@HDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(holiday.HDate);
        // HDesc
        prm = com.Parameters.Add("@HDesc", SqlDbType.NVarChar, 60);
        prm.Value = holiday.HDesc;
        // IsRecurring
        prm = com.Parameters.Add("@IsRecurring", SqlDbType.Bit);
        prm.Value = holiday.IsRecurring;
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
    /// To update holiday status
    /// </summary>
    /// <param name="htholiday"></param>
    /// <returns></returns>
    public static int SetHolidaysStatus(Hashtable htholiday)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [HolidayMaster] SET [Status]=@status WHERE ([HoliID] = @holiid)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // holi id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@holiid";
        dbParam.Value = htholiday["holiid"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // status
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = htholiday["status"].ToString();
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
    public static int DeleteHoliday(int holiID)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM HolidayMaster WHERE HoliID=@holiID;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // Holiday id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@holiID";
        dbParam.Value = holiID;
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
    public static Hashtable RemoveHolidays(Holidays[] objHolidays)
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

            for (int i = 0; i < objHolidays.Length; i++)
            {
                com = new SqlCommand("DELETE_HOLIDAYS", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@HoliID", SqlDbType.Int);
                prm.Value = objHolidays[i].HoliID;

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
