using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for ScheduleLeaveDB
/// </summary>
public class ScheduleLeaveDB
{
	public ScheduleLeaveDB()
	{
		//
	}
    /// <summary>
    ///  To get schedule leave list
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetScheduleLeaveList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT LSID,LeaveType,Convert(varchar,FromDate,103) as FromDate,Convert(varchar,ToDate,103) as ToDate,"
                            + " TechnicianID,(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) + ' ( '+ EmpCode +' ) ' as EmpName"
                            + " FROM LeaveSchedule INNER JOIN UserMaster ON LeaveSchedule.TechnicianID=UserMaster.UserID";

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
    /// TO get Schedule leave list by leaveid
    /// </summary>
    /// <param name="lvid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetLeaveByID(int lvid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;
        if (lvid > 0)
            queryString = "SELECT LSID,TechnicianID,LeaveType,Convert(varchar,FromDate,103) as FromDate,Convert(varchar,ToDate,103) as ToDate,Comments FROM LeaveSchedule where (LSID=@lvid)";
        else
            queryString = string.Empty;
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (lvid > 0)
        {
            dbParam.ParameterName = "@lvid";
            dbParam.Value = lvid;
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
    /// To Add Update Schedule list
    /// </summary>
    /// <param name="sl"></param>
    /// <returns></returns>
    public static int AddUpdateScheduleLeave(ScheduleLeave sl)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_LEAVESCH", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // LSID
        prm = com.Parameters.Add("@LSID", SqlDbType.Int);
        prm.Value = sl.LSID;
        // TechnicianID
        prm = com.Parameters.Add("@TechnicianID", SqlDbType.Int);
        prm.Value = sl.TechnicianID;
        // LeaveType
        prm = com.Parameters.Add("@LeaveType", SqlDbType.VarChar, 50);
        prm.Value = sl.LeaveType;
        // FromDate
        prm = com.Parameters.Add("@FromDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(sl.FromDate);
        // ToDate
        prm = com.Parameters.Add("@ToDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(sl.ToDate);
        // Comments
        prm = com.Parameters.Add("@Comments", SqlDbType.VarChar, 1000);
        if (sl.Comments == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = sl.Comments;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = sl.TransBy;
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
    ///  To delete leave data by leaveid
    /// </summary>
    /// <param name="lvid"></param>
    /// <returns></returns>
    public static int DeleteLeave(int lvid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "Delete From [LeaveSchedule] WHERE ([LSID] = @lvid)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // leaveid
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@lvid";
        dbParam.Value = lvid;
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
