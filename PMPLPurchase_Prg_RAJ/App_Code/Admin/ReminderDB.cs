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
/// Summary description for ReminderDB
/// </summary>
public class ReminderDB
{
	public ReminderDB()
	{
		//
	}
    /// <summary>
    ///  to get reminder data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetReminderList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT RMID,ReminderName,ReminderDesc,Convert(varchar,ReminderDate,103)+' '+ ReminderTimeHH+':'+ReminderTimeMM as ReminderDate FROM Reminder";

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
    /// To get reminder data by reminder id
    /// </summary>
    /// <param name="remid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetReminderByID(int remid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (remid > 0)
            queryString = "SELECT RMID,ReminderName,ReminderDesc,Convert(varchar,ReminderDate,103) as ReminderDate,ReminderTimeHH,ReminderTimeMM FROM Reminder where (RMID=@remid)";
        else
            queryString = string.Empty;

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (remid > 0)
        {
            dbParam.ParameterName = "@remid";
            dbParam.Value = remid;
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
    ///  To Add Update reminder data
    /// </summary>
    /// <param name="rm"></param>
    /// <returns></returns>
    public static int AddUpdateReminder(Reminder rm)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_REMINDER", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Reminder ID
        prm = com.Parameters.Add("@RMID", SqlDbType.Int);
        prm.Value = rm.RMID;
        // Reminder Name
        prm = com.Parameters.Add("@ReminderName", SqlDbType.VarChar, 50);
        prm.Value =  rm.ReminderName;
        // Reminder Description
        prm = com.Parameters.Add("@ReminderDesc", SqlDbType.VarChar, 250);
        prm.Value =  rm.ReminderDesc;
        // Reminder Date
        prm = com.Parameters.Add("@ReminderDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(rm.ReminderDate);
        // Reminder Time in hour
        prm = com.Parameters.Add("@ReminderTimeHH", SqlDbType.VarChar, 50);
        prm.Value =  rm.ReminderTimeHH;
        // reminder time in minute
        prm = com.Parameters.Add("@ReminderTimeMM", SqlDbType.VarChar, 50);
        prm.Value =  rm.ReminderTimeMM;
        // transBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = rm.TransBy;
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
    /// To delete reminder data
    /// </summary>
    /// <param name="rmid"></param>
    /// <returns></returns>
    public static int DeleteReminder(int rmid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "Delete From [Reminder] WHERE ([RMID] = @rmid)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // reminder id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@rmid";
        dbParam.Value = rmid;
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
