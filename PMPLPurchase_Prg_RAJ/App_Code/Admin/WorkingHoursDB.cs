using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for WorkingHoursDB
/// </summary>
public class WorkingHoursDB
{
 public WorkingHoursDB()
	{
        //
	}
  /// <summary>
    /// To retrieve all WorkingHours data
    /// </summary>
    /// <returns></returns>
  public static System.Data.DataSet GetWorkingHoursData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT WHID,LocID,Wt24hrs,WtStartTimeHH,"
        +"WtStartTimeMM,WtEndTimeHH,WtEndTimeMM,WdMon,WdTue,WdWed,WdThu,WdFri,"
        + "WdSat,WdSun FROM [WorkingHour] ORDER BY LocID";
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
    ///  To retireve WorkingHours data by whid
   /// </summary>
   /// <param name="locId"></param>
   /// <returns></returns>
  public static System.Data.DataTable GetWorkingHours(int  locId)
    {
        string connString = Constants.conString;
        string queryString = "SELECT * FROM WorkingHour";
        SqlConnection dbconnection = new SqlConnection(connString);
        if (locId != 0)
            queryString = "SELECT * FROM WorkingHour WHERE (LocID=@locId)";
        SqlCommand dbcommand = new SqlCommand();
        dbcommand.CommandText = queryString;
        dbcommand.Connection = dbconnection;
        SqlParameter dbParam = new SqlParameter();
        if (locId != 0)
        {
            dbParam.ParameterName = "@locId";
            dbParam.Value = locId;
            dbParam.DbType = System.Data.DbType.Int32;
            dbcommand.Parameters.Add(dbParam);
        }
        SqlDataAdapter dataAdapter = new SqlDataAdapter();
        dataAdapter.SelectCommand = dbcommand;
        DataTable dt = new DataTable();
        dataAdapter.Fill(dt);
        return dt;        
    }
  /// <summary>
    ///  To get workinghours data by location id
    /// </summary>
    /// <param name="locid"></param>
    /// <returns></returns>
  public static System.Data.DataSet GetWorkingHoursData(int locid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (locid > 0)
            queryString = "SELECT DISTINCT WHID,LocID,Wt24hrs,WtStartTimeHH,"
                        + "WtStartTimeMM,WtEndTimeHH,WtEndTimeMM,WdMon,WdTue,WdWed,WdThu,WdFri,"
                        + "WdSat,WdSun FROM [WorkingHour] WHERE ([LocID] = @locid) ORDER BY LocID";
        else
            queryString = "SELECT DISTINCT WHID,LocID,Wt24hrs,WtStartTimeHH,"
                        + "WtStartTimeMM,WtEndTimeHH,WtEndTimeMM,WdMon,WdTue,WdWed,WdThu,WdFri,"
                        + "WdSat,WdSun FROM [WorkingHour] ORDER BY LocID";


        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (locid > 0)
        {
            dbParam.ParameterName = "@locid";
            dbParam.Value = locid;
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
    /// add/update WorkingHours 
   /// </summary>
   /// <param name="workHours"></param>
   /// <returns></returns>
  public static int AddUpdateWorkingHours(WorkingHours workHours)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_WORKINGHOUR", con);
        com.CommandType = CommandType.StoredProcedure;
        // LocID
        com.Parameters.Add("@LocID", SqlDbType.Int);
        com.Parameters["@LocID"].Value = workHours.LocID;
        // Wt24hrs
        com.Parameters.Add("@Wt24hrs", SqlDbType.Bit);
        com.Parameters["@Wt24hrs"].Value = workHours.Wt24hrs;
        // WtStartTimeHH
        com.Parameters.Add("@WtStartTimeHH", SqlDbType.TinyInt);
        if (workHours.WtStartTimeHH == 0)
            com.Parameters["@WtStartTimeHH"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            com.Parameters["@WtStartTimeHH"].Value = workHours.WtStartTimeHH;
        // WtStartTimeMM
        com.Parameters.Add("@WtStartTimeMM", SqlDbType.TinyInt);
        if (workHours.WtStartTimeMM == 0)
            com.Parameters["@WtStartTimeMM"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            com.Parameters["@WtStartTimeMM"].Value = workHours.WtStartTimeMM;
        // WtEndTimeHH
        com.Parameters.Add("@WtEndTimeHH", SqlDbType.TinyInt);
        if (workHours.WtEndTimeHH == 0)
            com.Parameters["@WtEndTimeHH"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            com.Parameters["@WtEndTimeHH"].Value = workHours.WtEndTimeHH;
        //WtEndTimeMM
        com.Parameters.Add("@WtEndTimeMM", SqlDbType.TinyInt);
        if (workHours.WtEndTimeMM == 0)
            com.Parameters["@WtEndTimeMM"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            com.Parameters["@WtEndTimeMM"].Value = workHours.WtEndTimeMM;
        //WdMon
        com.Parameters.Add("@WdMon", SqlDbType.Bit);
        if (workHours.WdMon == false)
            com.Parameters["@WdMon"].Value = System.Data.SqlTypes.SqlBoolean.Null;
        else
            com.Parameters["@WdMon"].Value = workHours.WdMon;
        // WdTue
        com.Parameters.Add("@WdTue", SqlDbType.Bit);
        if (workHours.WdTue == false)
            com.Parameters["@WdTue"].Value = System.Data.SqlTypes.SqlBoolean.Null;
        else
            com.Parameters["@WdTue"].Value = workHours.WdTue;
        // WdWed
        com.Parameters.Add("@WdWed", SqlDbType.Bit);
        if (workHours.WdWed == false)
            com.Parameters["@WdWed"].Value = System.Data.SqlTypes.SqlBoolean.Null;
        else
            com.Parameters["@WdWed"].Value = workHours.WdWed;
        // WdThu
        com.Parameters.Add("@WdThu", SqlDbType.Bit);
        if (workHours.WdThu == false)
            com.Parameters["@WdThu"].Value = System.Data.SqlTypes.SqlBoolean.Null;
        else
            com.Parameters["@WdThu"].Value = workHours.WdThu;
        // WdFri
        com.Parameters.Add("@WdFri", SqlDbType.Bit);
        if (workHours.WdFri == false)
            com.Parameters["@WdFri"].Value = System.Data.SqlTypes.SqlBoolean.Null;
        else
            com.Parameters["@WdFri"].Value = workHours.WdFri;
        // WdSat
        com.Parameters.Add("@WdSat", SqlDbType.Bit);
        if (workHours.WdSat == false)
            com.Parameters["@WdSat"].Value = System.Data.SqlTypes.SqlBoolean.Null;
        else
            com.Parameters["@WdSat"].Value = workHours.WdSat;
        // WdSun
        com.Parameters.Add("@WdSun", SqlDbType.Bit);
        if (workHours.WdSun == false)
            com.Parameters["@WdSun"].Value = System.Data.SqlTypes.SqlBoolean.Null;
        else
            com.Parameters["@WdSun"].Value = workHours.WdSun;
        // Success
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;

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
  
}
