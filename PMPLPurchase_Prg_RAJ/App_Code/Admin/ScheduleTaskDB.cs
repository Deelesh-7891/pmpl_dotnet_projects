using System;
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
using System.Text;

/// <summary>
/// Summary description for ScheduleTaskDB
/// </summary>
public class ScheduleTaskDB
{
	public ScheduleTaskDB()
	{
		//
	}
    /// <summary>
    ///  To Get Schedule task list
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetScheduleTaskList(string role, int uid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;
        if (role == Constants.roleAdmin)
        {
            queryString = "SELECT TaskID,TaskTitle,TaskDesc,Convert(varchar,SchStrtDate,103)+' '+ SchStrtTimeHH+':'+SchStrtTimeMM as ScheduleStart,"
                                + "Convert(varchar,SchEndDate,103)+' '+ SchEndTimeHH+':'+SchEndTimeMM as ScheduleEnd,"
                                + " TechnicianID,SchStatus,(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) as EmpName"
                                + " FROM TaskScheduling INNER JOIN UserMaster ON TaskScheduling.TechnicianID=UserMaster.UserID";
        }
        else
        {
            MyProfile myprofile = new MyProfile();
            queryString = "SELECT TaskID,TaskTitle,TaskDesc,Convert(varchar,SchStrtDate,103)+' '+ SchStrtTimeHH+':'+SchStrtTimeMM as ScheduleStart,"
                                + "Convert(varchar,SchEndDate,103)+' '+ SchEndTimeHH+':'+SchEndTimeMM as ScheduleEnd,"
                                + " TechnicianID,SchStatus,(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) as EmpName"
                                + " FROM TaskScheduling INNER JOIN UserMaster ON TaskScheduling.TechnicianID=UserMaster.UserID where TaskScheduling.TechnicianID=@uid";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (uid > 0)
        {
            dbParam.ParameterName = "@uid";
            dbParam.Value = uid;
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
    /// To get Schedule task report data
    /// </summary>
    /// <param name="sbcondi"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetScheduleTaskReport(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT row_number() over (order by TaskID) as SrNo,TaskID,TaskTitle,TaskDesc,Convert(varchar,SchStrtDate,103)+' '+ SchStrtTimeHH+':'+SchStrtTimeMM as SchStrtDate,"
                            + "Convert(varchar,SchEndDate,103)+' '+ SchEndTimeHH+':'+SchEndTimeMM as ScheduleEnd,"
                            + " TechnicianID,SchStatus,EmpName + ' ( '+ EmpCode +' ) ' as EmpName"
                            + " FROM TaskScheduling INNER JOIN UserMaster ON TaskScheduling.TechnicianID=UserMaster.UserID";
        if (sbCond.ToString() != string.Empty)
            queryString += " " + sbCond.ToString() + ";";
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
    ///  To get schedule task list by taskid
    /// </summary>
    /// <param name="tskid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetScheduleTaskByID(int tskid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString=string.Empty;

        if (tskid > 0)
        {
            queryString = "SELECT TaskID,TaskTitle,TaskDesc,Convert(varchar,SchStrtDate,103) as SchStrtDate,SchStrtTimeHH,SchStrtTimeMM,Convert(varchar,SchEndDate,103) as SchEndDate,SchEndTimeHH,SchEndTimeMM,"
                          + " TaskPeriod,TechnicianID,SchStatus,Comments,"
                          + "TPMon,TPTue,TPWed,TPThurs,TPFri,TPSat "
                          + " FROM TaskScheduling where (TaskID=@tskid)";
            //+ " FROM TaskScheduling INNER JOIN UserMaster ON UserMaster.UserID=TaskScheduling.TechnicianID where (TaskID=@tskid)";
        }
        else
        {
            queryString = string.Empty;
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (tskid > 0)
        {
            dbParam.ParameterName = "@tskid";
            dbParam.Value = tskid;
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
    /// Add update Scedule task list
    /// </summary>
    /// <param name="st"></param>
    /// <returns></returns>
    public static int AddUpdateReminder(ScheduleTask st)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_NewTskSch", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // TaskID
        prm = com.Parameters.Add("@TaskID", SqlDbType.Int);
        prm.Value = st.TaskID;
        // Task Title
        prm = com.Parameters.Add("@TaskTitle", SqlDbType.VarChar, 50);
        prm.Value = st.TaskTitle;
        // Task Description
        prm = com.Parameters.Add("@TaskDesc", SqlDbType.VarChar, 1000);
        prm.Value = st.TaskDesc;
        // SchStart Date
        prm = com.Parameters.Add("@SchStrtDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(st.SchStrtDate);
        // SchStrtTime HH
        prm = com.Parameters.Add("@SchStrtTimeHH", SqlDbType.VarChar, 50);
        prm.Value = st.SchStrtTimeHH;
        // SchStrtTimeMM
        prm = com.Parameters.Add("@SchStrtTimeMM", SqlDbType.VarChar, 50);
        prm.Value = st.SchStrtTimeMM;
        // SchEndDate
        prm = com.Parameters.Add("@SchEndDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(st.SchEndDate);
        // SchEndTimeHH
        prm = com.Parameters.Add("@SchEndTimeHH", SqlDbType.VarChar, 50);
        prm.Value = st.SchEndTimeHH;
        // SchEndTimeMM
        prm = com.Parameters.Add("@SchEndTimeMM", SqlDbType.VarChar, 50);
        prm.Value = st.SchEndTimeMM;
        
        //// ActStartDate
        //prm = com.Parameters.Add("@ActStartDate", SqlDbType.DateTime);
        //prm.Value = Cls_ValidateDate.Validate_DateConCat(st.ActStartDate);
        //// ActStartTimeHH
        //prm = com.Parameters.Add("@ActStartTimeHH", SqlDbType.VarChar, 50);
        //prm.Value = st.ActStartTimeHH;
        //// ActStartTimeMM
        //prm = com.Parameters.Add("@ActStartTimeMM", SqlDbType.VarChar, 50);
        //prm.Value = st.ActStartTimeMM;
        //// ActEndDate
        //prm = com.Parameters.Add("@ActEndDate", SqlDbType.DateTime);
        //prm.Value = Cls_ValidateDate.Validate_DateConCat(st.ActEndDate);
        //// ActEndTimeHH
        //prm = com.Parameters.Add("@ActEndTimeHH", SqlDbType.VarChar, 50);
        //prm.Value = st.ActEndTimeHH;
        //// ActEndTimeMM
        //prm = com.Parameters.Add("@ActEndTimeMM", SqlDbType.VarChar, 50);
        //prm.Value = st.ActEndTimeMM;


        //Task Period
        prm = com.Parameters.Add("@TaskPeriod", SqlDbType.VarChar, 10);
        prm.Value = st.TaskPeriod;

        //Monday
        prm = com.Parameters.Add("@TPMon", SqlDbType.TinyInt);
        prm.Value = st.TPMon;

        //Tuesday
        prm = com.Parameters.Add("@TPTue", SqlDbType.TinyInt);
        prm.Value = st.TPTue;

        //Wednesday
        prm = com.Parameters.Add("@TPWed", SqlDbType.TinyInt);
        prm.Value = st.TPWed;

        //Thursday
        prm = com.Parameters.Add("@TPThurs", SqlDbType.TinyInt);
        prm.Value = st.TPThurs;

        //Friday
        prm = com.Parameters.Add("@TPFri", SqlDbType.TinyInt);
        prm.Value = st.TPFri;

        //Saturday
        prm = com.Parameters.Add("@TPSat", SqlDbType.TinyInt);
        prm.Value = st.TPSat;

        


        // TechnicianID
        prm = com.Parameters.Add("@TechnicianID", SqlDbType.Int);
        prm.Value = st.TechnicianID;
        // SchStatus
        prm = com.Parameters.Add("@SchStatus", SqlDbType.VarChar, 50);
        prm.Value = st.SchStatus;
        // Comments
        prm = com.Parameters.Add("@Comments", SqlDbType.VarChar, 1000);
        if (st.Comments == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = st.Comments;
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
    /// To delete Schedule data
   /// </summary>
   /// <param name="schid"></param>
   /// <returns></returns>
    public static int DeleteSchedular(int schid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "Delete From [TaskScheduling] WHERE ([TaskID] = @schid)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // Schid
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@schid";
        dbParam.Value = schid;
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
