using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Text;

/// <summary>
/// Summary description for SvcRequestDB
/// </summary>
public class SvcRequestDB
{
	public SvcRequestDB()
	{
		//
	}

    /// <summary>
    /// To get service request details
    /// </summary>
    /// <param name="svcReqId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSvcReqData(string svcReqId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT SRID,CatID,CatName,SubCatID,SubCatName,ItemID,ReqItem,SRSubject,SRDesc,RequestMode,ModeName,LevelID,LevelName,PrID,PrName,ReqStatusID,ReqStatusName,UserID,RequesterName,DeptName,AssignedTo,AssignedToName,RespDueByTime,DueByTime,SLAName,TemplateID,Resolution,CreatedOn,CreatedBy,CreatedByName FROM Vw_SvcRequest WHERE SRID=@SRID;";             
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@SRID";
        dbParam.Value = svcReqId;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    /// <summary>
    /// To view Top 5 Request History Userwise
    /// </summary>
    /// <param name="uid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetReqHistory(int uid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT I.ItemCode,I.ItemName,I.ItemGroup,IG.ItemGrpName,I.Status FROM [ItemMaster] I INNER JOIN ItemGroupMaster IG ON I.ItemGroup=IG.ItemGrpCode WHERE I.Status=1 ORDER BY I.ItemName;";
        //string queryString = "select top 5 sv.SRID,sv.SRSubject,sv.SRDesc from svcrequest sv "
        //                    + " inner join systemallocation sa on sv.userid=sa.userid"
        //                    + " where sa.status=1";

        string queryString = "select top 5 sv.SRID,sv.SRSubject,sv.SRDesc from svcrequest sv  where 1=1";
                      
        if (uid > 0)
        {
            queryString += " and sv.userid=@uid";
        }
        queryString += " order by sv.createdon desc";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam;

        if (uid != 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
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
    /// To get service request details and attachment details
    /// </summary>
    /// <param name="reqId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSvcReqData1(string reqId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT S.SRID,S.CatID,S.CatName,S.SubCatID,S.SubCatName,S.ItemID,S.ReqItem,S.SRSubject,S.SRDesc,S.RequestMode,S.ModeName,S.LevelID,S.LevelName,S.PrID,S.PrName,"
            + "S.ReqStatusID,S.ReqStatusName,S.SystemID,S.UserID,S.RequesterName,S.DeptName,S.AssignedTo,S.AssignedToName,S.RespDueByTime,S.DueByTime,S.SLAName,S.TemplateID,S.Resolution,"
            + "S.CreatedOn,S.CreatedBy,S.CreatedByName,U.EmpCode,U.DesigID,U.Mobile,U.ContactNo,U.Extn,U.EmailID,D.DesigName"
            + " FROM Vw_SvcRequest S INNER JOIN UserMaster U ON U.UserID=S.UserID INNER JOIN DesignationMaster D ON U.DesigID=D.DesigID WHERE SRID=@SRID;";
        queryString += "SELECT AttachID,AttachName,[FileName],[Size],'U' AS Status FROM SRAttachment WHERE SRID=@SRID;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@SRID";
        dbParam.Value = reqId;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To get service request details, attachment details and history details
    /// </summary>
    /// <param name="reqId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetReqHistoryData(string reqId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT S.SRID,S.CatID,S.CatName,S.SubCatID,S.SubCatName,S.ItemID,S.ReqItem,S.SRSubject,S.SRDesc,S.RequestMode,S.ModeName,S.LevelID,S.LevelName,S.PrID,S.PrName,"
           + "S.ReqStatusID,S.ReqStatusName,S.UserID,S.RequesterName,S.DeptName,S.AssignedTo,S.AssignedToName,S.RespDueByTime,S.DueByTime,S.SLAName,S.TemplateID,S.Resolution,"
           + "(select TempName from RequestTemplate where TempID=S.TemplateID) as TempName,"
           + "S.CreatedOn,S.CreatedBy,S.CreatedByName,S.SystemID,U.EmpCode,U.DesigID,U.Mobile,U.ContactNo,U.Extn,U.EmailID,D.DesigName"
           + " FROM Vw_SvcRequest S INNER JOIN UserMaster U ON U.UserID=S.UserID INNER JOIN DesignationMaster D ON U.DesigID=D.DesigID WHERE SRID=@SRID;";
        queryString += "SELECT AttachID,AttachName,[FileName],[Size] FROM SRAttachment WHERE SRID=@SRID;";
        queryString += "SELECT SRID,UpdatedOn,(SELECT EmpName FROM UserMaster WHERE UserID=ReqHistory.UpdatedBy) AS UpdatedBy,Reason FROM ReqHistory WHERE SRID=@SRID;";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@SRID";
        dbParam.Value = reqId;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To get Email ID of Admin by RoleID
    /// </summary>
    /// <param name="roleId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetEmailIDAdmin(string roleId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "select EmailID,Mobile from usermaster  where roleid=@roleId";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@roleId";
        dbParam.Value = roleId;

        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetMobileList(string empcode)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "select EmailID,Mobile from usermaster  where empcode in (@empcode)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@empcode";
        dbParam.Value = empcode;

        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetSvcReqList(StringBuilder sbCriteria)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT SRID,CatID,CatName,SubCatID,SubCatName,ItemID,ReqItem,SRSubject,SRDesc,RequestMode,ModeName,LevelID,LevelName,PrID,PrName,ReqStatusID,ReqStatusName,UserID,RequesterName,DeptName,AssignedTo,AssignedToName,RespDueByTime,SLAName,TemplateID,Resolution,CreatedOn,CreatedBy,CreatedByName,DueByTime,(case when duebytime> updatedon and ReqStatusID=2 then '1' else '0' end)as Performance,(cast(ISNULL(TimeTaken,0)/60 as varchar(20)) + ' hrs '+ cast(ISNULL(TimeTaken,0)%60 as varchar(20)) + ' mins' ) as TimeTaken  FROM Vw_SvcRequest WHERE 1=1";
        if (sbCriteria.ToString() != string.Empty)
            queryString += sbCriteria.ToString();

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    //public static System.Data.DataSet GetSvcReqList(StringBuilder sbCriteria)
    //{
    //    string connString = Constants.conString;
    //    System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

    //    string queryString = "SELECT SRID,CatID,CatName,SubCatID,SubCatName,ItemID,ReqItem,SRSubject,SRDesc,RequestMode,ModeName,LevelID,LevelName,PrID,PrName,ReqStatusID,ReqStatusName,UserID,RequesterName,DeptName,AssignedTo,AssignedToName,RespDueByTime,DueByTime,SLAName,TemplateID,Resolution,CreatedOn,CreatedBy,CreatedByName FROM Vw_SvcRequest WHERE 1=1";
    //    if (sbCriteria.ToString() != string.Empty)
    //        queryString += sbCriteria.ToString();

    //    System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
    //    dbCommand.CommandText = queryString;
    //    dbCommand.Connection = dbConnection;

    //    System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
    //    dataAdapter.SelectCommand = dbCommand;
    //    System.Data.DataSet dataSet = new System.Data.DataSet();
    //    dataAdapter.Fill(dataSet);
    //    return dataSet;
    //}
    public static System.Data.DataSet GetReqTemplateData(string tempId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT CatID,SubCatID,ItemCode,TempSubject,TempDesc FROM RequestTemplate WHERE TempID=@tempid AND Status=1";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@tempid";
        dbParam.Value = tempId;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To get SvcReportData
    /// </summary>
    /// <param name="sbCond"></param>
    /// <returns></returns>
    public static DataSet GetSvcReportData(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT row_number() over (order by S.SRID) as SrNo, S.SRID,S.CatID,S.ReqStatusName,S.PrName,S.CatName,S.SubCatID,S.SubCatName,SM.TypeDesc as SystemType,S.ItemID,SH.SystemName,S.ReqItem,S.SRSubject,S.SRDesc,S.RequestMode,S.ModeName,S.LevelID,S.LevelName,S.PrID,S.ReqStatusID,S.SystemID,SH.SystemName,S.UserID,S.RequesterName,S.DeptName,S.AssignedTo,S.AssignedToName,S.RespDueByTime,S.DueByTime,S.SLAName,S.TemplateID,S.Resolution,Convert(varchar,S.CreatedOn,103) as CreatedOn,S.CreatedBy,S.CreatedByName,U.EmpCode,U.DesigID,U.Mobile,U.ContactNo,U.Extn,U.EmailID,D.DesigName,L.LocName FROM Vw_SvcRequest S INNER JOIN UserMaster U ON U.UserID=S.UserID INNER JOIN DesignationMaster D ON U.DesigID=D.DesigID INNER JOIN SysCreateHeader SH on S.SystemID=SH.SystemID INNER JOIN LocationMaster L on SH.locid=L.locid INNER JOIN SystemTypeMaster SM On SH.SystemType=SM.TypeID";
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
    public static DataSet GetSvcReport_Data(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT * from Vw_Graph";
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

    public static DataSet GetSvcReportData_Home()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT S.SRID,S.CatID,S.ReqStatusName,S.PrName,S.CatName,S.SubCatID,S.SubCatName,SM.TypeDesc as SystemType,S.ItemID,SH.SystemName,S.ReqItem,S.SRSubject,S.SRDesc,S.RequestMode,S.ModeName,S.LevelID,S.LevelName,S.PrID,S.ReqStatusID,S.SystemID,SH.SystemName,S.UserID,S.RequesterName,S.DeptName,S.AssignedTo,S.AssignedToName,S.RespDueByTime,S.DueByTime,S.SLAName,S.TemplateID,S.Resolution,Convert(varchar,S.CreatedOn,103) as CreatedOn,S.CreatedBy,S.CreatedByName,U.EmpCode,U.DesigID,U.Mobile,U.ContactNo,U.Extn,U.EmailID,D.DesigName,L.LocName FROM Vw_SvcRequest S INNER JOIN UserMaster U ON U.UserID=S.UserID INNER JOIN DesignationMaster D ON U.DesigID=D.DesigID INNER JOIN SysCreateHeader SH on S.SystemID=SH.SystemID INNER JOIN LocationMaster L on SH.locid=L.locid INNER JOIN SystemTypeMaster SM On SH.SystemType=SM.TypeID  where S.CreatedOn between DATEADD(mm, DATEDIFF(m,0,getdate()),0) and DATEADD(s,-1,DATEADD(mm, DATEDIFF(m,0,GETDATE())+1,0))";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static DataSet GetSvcReportData_Home(string queryString)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static DataSet GetSvcReportcrptData(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT distinct S.SRID,S.CatID,S.ReqStatusName,S.PrName,S.CatName,S.SubCatID,S.SubCatName,SM.TypeDesc as SystemType,S.ItemID,SH.SystemName,S.ReqItem,S.SRSubject,S.SRDesc,S.RequestMode,S.ModeName,S.LevelID,S.LevelName,S.PrID,S.ReqStatusID,S.SystemID,SH.SystemName,S.UserID,S.RequesterName,S.DeptName,S.AssignedTo,S.AssignedToName,S.RespDueByTime,S.DueByTime,S.SLAName,S.TemplateID,S.Resolution,S.CreatedOn,S.CreatedBy,S.CreatedByName,U.EmpCode,U.DesigID,U.Mobile,U.ContactNo,U.Extn,U.EmailID,D.DesigName,L.LocName,L.LocID,ST.StoreID,ST.StoreName FROM Vw_SvcRequest S INNER JOIN UserMaster U ON U.UserID=S.UserID INNER JOIN DesignationMaster D ON U.DesigID=D.DesigID INNER JOIN SysCreateHeader SH on S.SystemID=SH.SystemID INNER JOIN LocationMaster L on SH.locid=L.locid INNER JOIN SystemTypeMaster SM On SH.SystemType=SM.TypeID inner join StoreMaster ST  on ST.LocID=L.LocID";
        string queryString = "SELECT distinct S.SRID,S.CatID,S.ReqStatusName,S.PrName,S.CatName,S.SubCatID,S.SubCatName,S.ItemID,S.ReqItem,S.SRSubject,S.SRDesc,S.RequestMode,S.ModeName,S.LevelID,S.LevelName,S.PrID,S.ReqStatusID,S.SystemID,SH.SystemName,SM.TypeDesc as SystemType,L.LocName,ST.StoreName,L.LocID,ST.StoreID,S.UserID,S.RequesterName,S.DeptName,S.AssignedTo,S.AssignedToName,S.RespDueByTime,S.DueByTime,S.SLAName,S.TemplateID,S.Resolution,S.CreatedOn,(DATENAME(month,S.CreatedOn) + '-' + cast(datepart(year,S.CreatedOn) as varchar(20))) as monthname,DATENAME(month,S.CreatedOn) as mnyear, datepart(year,S.CreatedOn) as yearname,S.CreatedBy,S.CreatedByName,S.UserID,U.EmpCode,U.DesigID,D.DesigName,U.Mobile,U.ContactNo,U.Extn,U.EmailID" 
                        + " FROM Vw_SvcRequest S"
                        + " INNER JOIN UserMaster U ON U.UserID=S.UserID"
                        + " INNER JOIN DesignationMaster D ON U.DesigID=D.DesigID"
                        + " INNER JOIN SystemAllocation SA on S.SystemID=SA.SystemID"
                        + " INNER JOIN SysCreateHeader SH on SA.SystemID=SH.SystemID" 
                        + " INNER JOIN SystemTypeMaster SM On SH.SystemType=SM.TypeID"
                        + " INNER JOIN LocationMaster L on SH.locid=L.locid"
                        +" INNER JOIN StoreMaster ST  on ST.StoreID=SH.StoreID";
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
    /// To Bind System location
    /// </summary>
    /// <param name="tempId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSystemInfo(string SysID)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT LocName FROM LocationMaster WHERE LocID=(SELECT LocID FROM SystemAllocation WHERE SystemID=@SysID)";
        string queryString = "SELECT SH.SystemID,SH.LocID,SH.StoreID,LM.LocName FROM sysCreateHeader SH INNER JOIN LocationMaster LM ON SH.LocID=LM.LocID WHERE SH.SystemID=@SysID";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@SysID";
        dbParam.Value = SysID;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetSvcEngInfo(int uid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT LocName FROM LocationMaster WHERE LocID=(SELECT LocID FROM SystemAllocation WHERE SystemID=@SysID)";
        string queryString = "select empcode,deptname,designame,Mobile from usermaster"
                            + " inner join departmentmaster on usermaster.deptid=departmentmaster.deptid"
                            + " inner join designationmaster on usermaster.desigid=designationmaster.desigid"
                            + " where roleid='SER' and userid=@uid;";
        //queryString += " SELECT UserID FROM UserMaster WHERE RoleID='SER' and @uid in (select TechnicianID from leaveschedule where getdate() between FromDate and ToDate)";
        queryString += " SELECT UserID FROM UserMaster WHERE RoleID='SER' and @uid in (select TechnicianID from leaveschedule where getdate() >= FromDate and getdate() <= ToDate)";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@uid";
        dbParam.Value = uid;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To Delete Service request record w.r.t SRID
    /// </summary>
    /// <param name="srId"></param>
    /// <returns></returns>
    public static int DeleteSvcRequest(string srId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM SvcRequest WHERE SRID=@srid;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@srid";
        dbParam.Value = srId;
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
    /// <summary>
    /// To Assign service request
    /// </summary>
    /// <param name="assinedToID"></param>
    /// <param name="srid"></param>
    /// <param name="transBy"></param>
    /// <returns></returns>
    public static int AssignSvcReqData(int assinedToID, string srid, DateTime RespDueByTime, DateTime DueByTime, int transBy)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "UPDATE SvcRequest SET AssignedTo=@assinedToID,UpdatedOn=GetDate(),UpdatedBy=@transBy WHERE SRID=@srid;";
        string queryString = "UPDATE SvcRequest SET AssignedTo=@assinedToID,RequestStatus=(select StatusID from StatusMaster where StatusName='ASSIGNED'),RespDueByTime=@RespDueByTime,DueByTime=@DueByTime,UpdatedOn=GetDate(),UpdatedBy=@transBy WHERE SRID=@srid;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;
        // assignto
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@assinedToID";
        dbParam.Value = assinedToID;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // srid
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@srid";
        dbParam.Value = srid;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);
        // RespDueByTime
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@RespDueByTime";
        //if (RespDueByTime ==null )
        //{
        //    dbParam.Value = System.Data.SqlTypes.SqlDateTime.Null;

        //}
        //else
        //{
            dbParam.Value = RespDueByTime;
        //}       
        dbParam.DbType = System.Data.DbType.DateTime;
        dbCommand.Parameters.Add(dbParam);
        // DueByTime
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@DueByTime";
        //if (RespDueByTime==null)
        //{
        //    dbParam.Value = System.Data.SqlTypes.SqlDateTime.Null;

        //}
        //else
        //{
            dbParam.Value = DueByTime;
        //}       
        dbParam.DbType = System.Data.DbType.DateTime;
        dbCommand.Parameters.Add(dbParam);
        // transeby 
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transBy";
        dbParam.Value = transBy;
        dbParam.DbType = System.Data.DbType.String;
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
    public static Hashtable AddUpdateRequest(SvcRequest svcReq)
    {
        //string connString = Constants.conString;
        SqlConnection dbConn = new SqlConnection(Constants.conString);
        SqlCommand dbCommand = new SqlCommand();
        dbCommand.CommandType = CommandType.StoredProcedure;
        dbCommand.CommandText = "ADD_UPDATE_SVCREQUEST";
        dbCommand.Connection = dbConn;
        // SvcRequest/SRID
        dbCommand.Parameters.Add("@SRID", SqlDbType.VarChar, 20);
        dbCommand.Parameters["@SRID"].Value = svcReq.SRId;
        dbCommand.Parameters["@SRID"].Direction = ParameterDirection.InputOutput;
        // Category ID
        dbCommand.Parameters.Add("@CatID", SqlDbType.Int);
        dbCommand.Parameters["@CatID"].Value = svcReq.CatId;
        // SubCategory ID
        dbCommand.Parameters.Add("@SubCatID", SqlDbType.Int);
        if (svcReq.SubCatId == 0)
            dbCommand.Parameters["@SubCatID"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            dbCommand.Parameters["@SubCatID"].Value = svcReq.SubCatId;
        // ItemID
        dbCommand.Parameters.Add("@ItemID", SqlDbType.Int);
        if (svcReq.ItemId == 0)
            dbCommand.Parameters["@ItemID"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            dbCommand.Parameters["@ItemID"].Value = svcReq.ItemId;
        // SR Subject
        dbCommand.Parameters.Add("@SRSubject", SqlDbType.VarChar, 100);
        dbCommand.Parameters["@SRSubject"].Value = svcReq.SRSubject;
        // SR Description
        dbCommand.Parameters.Add("@SRDesc", SqlDbType.VarChar, 1000);
        dbCommand.Parameters["@SRDesc"].Value = svcReq.SRDesc;
        // RequestMode ID
        dbCommand.Parameters.Add("@RequestMode", SqlDbType.Int);
        dbCommand.Parameters["@RequestMode"].Value = svcReq.RequestMode;
        // Level ID
        dbCommand.Parameters.Add("@LevelID", SqlDbType.Int);
        if (svcReq.LevelID == 0)
            dbCommand.Parameters["@LevelID"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            dbCommand.Parameters["@LevelID"].Value = svcReq.LevelID;
        // Priority ID
        dbCommand.Parameters.Add("@Priority", SqlDbType.Int);
        if (svcReq.Priority == 0)
            dbCommand.Parameters["@Priority"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            dbCommand.Parameters["@Priority"].Value = svcReq.Priority;
        // Requester id (EmpCode)
        dbCommand.Parameters.Add("@EmpCode", SqlDbType.VarChar, 20);
        dbCommand.Parameters["@EmpCode"].Value = svcReq.EmpCode;
        // System id ()
        dbCommand.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
        dbCommand.Parameters["@SystemID"].Value = svcReq.SystemID;
        // RequestStatus
        dbCommand.Parameters.Add("@RequestStatus", SqlDbType.Int);
        dbCommand.Parameters["@RequestStatus"].Value = svcReq.RequestStatus;
        // Assigned to (UserID)
        dbCommand.Parameters.Add("@AssignedTo", SqlDbType.Int);
        if (svcReq.AssignedTo == 0)
            dbCommand.Parameters["@AssignedTo"].Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            dbCommand.Parameters["@AssignedTo"].Value = svcReq.AssignedTo;
        // DueByTime
        //dbCommand.Parameters.Add("@DueByTime", SqlDbType.VarChar, 20);
        //dbCommand.Parameters["@DueByTime"].Value = svcReq.DueByTime;
        //// Resolution
        //dbCommand.Parameters.Add("@Resolution", SqlDbType.VarChar, 500);
        //dbCommand.Parameters["@Resolution"].Value = svcReq.Resolution;
        //// SLAName
        //dbCommand.Parameters.Add("@SLAName", SqlDbType.VarChar, 25);
        //dbCommand.Parameters["@SLAName"].Value = svcReq.SLAName;
        // Template Id
        dbCommand.Parameters.Add("@TemplateID", SqlDbType.VarChar, 50);
        if (String.IsNullOrEmpty(svcReq.TemplateId))
            dbCommand.Parameters["@TemplateID"].Value = System.Data.SqlTypes.SqlString.Null;
        else
            dbCommand.Parameters["@TemplateID"].Value = svcReq.TemplateId;
        //
        dbCommand.Parameters.Add("@TransBy", SqlDbType.Int);
        dbCommand.Parameters["@TransBy"].Value = svcReq.TransBy;
        //
        dbCommand.Parameters.Add("@Success", SqlDbType.Int);
        dbCommand.Parameters["@Success"].Direction = ParameterDirection.Output;

        Hashtable ht = new Hashtable();
        dbConn.Open();
        try
        {
            dbCommand.ExecuteNonQuery();
            int result = Convert.ToInt32(dbCommand.Parameters["@Success"].Value);
            ht.Add("Result", result);
            ht.Add("SRID", dbCommand.Parameters["@SRID"].Value.ToString());
        }
        finally
        {
            dbConn.Close();
        }
        return ht;
    }
    public static Hashtable AddUpdateAttach(SRAttachment attach)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_SRAttach", con);
        com.CommandType = CommandType.StoredProcedure;
        // AttachID
        com.Parameters.Add("@AttachID", SqlDbType.NVarChar, 30);
        com.Parameters["@AttachID"].Value = attach.AttachID;
        com.Parameters["@AttachID"].Direction = ParameterDirection.InputOutput;
        // Solution ID
        com.Parameters.Add("@SRID", SqlDbType.VarChar, 20);
        com.Parameters["@SRID"].Value = attach.SRID;
        // FileName
        com.Parameters.Add("@FileName", SqlDbType.NVarChar, 100);
        com.Parameters["@FileName"].Value = attach.FileName;
        // FileExtn
        com.Parameters.Add("@FileExtn", SqlDbType.NVarChar, 6);
        com.Parameters["@FileExtn"].Value = attach.FileExtn;
        // File size
        com.Parameters.Add("@Size", SqlDbType.NVarChar, 50);
        com.Parameters["@Size"].Value = attach.Size;
        //-----
        com.Parameters.Add("@Success", SqlDbType.TinyInt);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;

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
    /// To Update Service Request status details
    /// </summary>
    /// <param name="srid"></param>
    /// <param name="resolution"></param>
    /// <param name="reqStatus"></param>
    /// <param name="reason"></param>
    /// <param name="transBy"></param>
    /// <returns></returns>
    public static int UpdateSvcRequest(string srid, string resolution, int reqStatus, string reason, int transBy)
    {
        /*string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE SvcRequest SET Resolution=@Resolution,RequestStatus=@RequestStatus,UpdatedOn=GetDate(),UpdatedBy=@transBy WHERE SRID=@srid;";
        queryString += " INSERT INTO ReqHistory (SRID,UpdatedOn,UpdatedBy,Reason) Values (@srid,GetDate(),@transBy,@reason);";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;

        // request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@srid";
        dbParam.Value = srid;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        // Resolution
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@Resolution";
        dbParam.Value = resolution;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);
        //requestStatus
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@RequestStatus";
        dbParam.Value = reqStatus;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        //Reason
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@Reason";
        dbParam.Value = reason;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);
        // transeby 
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transBy";
        dbParam.Value = transBy;
        dbParam.DbType = System.Data.DbType.String;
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
        return rowsAffected;*/

        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_SERENGTIME", con);
        com.CommandType = CommandType.StoredProcedure;

        SqlParameter prm = com.Parameters.Add("@SRID", SqlDbType.VarChar,20);
        prm.Value = srid;

        prm = com.Parameters.Add("@Resolution", SqlDbType.VarChar, 500);
        if (resolution != string.Empty)
        {
            prm.Value = resolution;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }

        prm = com.Parameters.Add("@RequestStatus", SqlDbType.Int);
        prm.Value = reqStatus;

        prm = com.Parameters.Add("@Reason", SqlDbType.VarChar,250);
        if (resolution != string.Empty)
        {
            prm.Value = reason;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }
        prm = com.Parameters.Add("@UserId", SqlDbType.Int);
        prm.Value = transBy;

        prm = com.Parameters.Add("@Success", SqlDbType.Int);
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
    /// To Update SystemCreateHeader
    /// </summary>
    /// <param name="SystemID"></param>
    /// <param name="systemConfig"></param>
    /// <param name="transBy"></param>
    /// <returns></returns>
    public static int UpdateSysCreateHead(string SystemID,string systemConfig, int transBy)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE SysCreateHeader SET SystemConfig=@systemConfig,UpdatedOn=GetDate(),UpdatedBy=@transBy WHERE SystemID=@SystemID;";
        //queryString += " INSERT INTO ReqHistory (SRID,UpdatedOn,UpdatedBy,Reason) Values (@srid,GetDate(),@transBy,@reason);";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;

        // SystemID
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@SystemID";
        dbParam.Value = SystemID;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        // SystemConfig
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@systemConfig";
        dbParam.Value = systemConfig;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);        
        // transeby 
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transBy";
        dbParam.Value = transBy;
        dbParam.DbType = System.Data.DbType.String;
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
    /// To Get SystemConFig
    /// </summary>
    /// <param name="SystemID"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSysCreateHeader(string SystemID)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "select  SystemConfig  from SysCreateHeader where SystemID=@SystemID";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@SystemID";
        dbParam.Value = SystemID;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static int UpdateRequestStatus(string srid, string reqStatus, string reason, int transBy)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE SvcRequest SET RequestStatus=(SELECT StatusID FROM StatusMaster WHERE StatusName=@RequestStatus),UpdatedOn=GetDate(),UpdatedBy=@transBy WHERE SRID=@srid;";
        queryString += " INSERT INTO ReqHistory (SRID,UpdatedOn,UpdatedBy,Reason) Values (@srid,GetDate(),@transBy,@reason);";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConn;

        // Request id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@srid";
        dbParam.Value = srid;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        // RequestStatus
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@RequestStatus";
        dbParam.Value = reqStatus;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);
        // Reason
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@Reason";
        dbParam.Value = reason;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);
        // Transaction By 
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transBy";
        dbParam.Value = transBy;
        dbParam.DbType = System.Data.DbType.String;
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
    /// To delet request attachment from database
    /// </summary>
    /// <param name="attachId"></param>
    /// <returns></returns>
    public static int DeleteSRAttach(string attachId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConn = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "DELETE FROM SRAttachment WHERE AttachID=@attachId;";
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

    public static System.Data.DataSet GetSvcReqData(int UserID)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "select U.EmpName,U.Mobile,U.Extn,U.ContactNo,U.EmailID,U.EmpCode,D.DesigName,DE.DeptName,(empname + ' ' +  (CASE WHEN person1MN is not null then person1MN else ' ' end) + ' ' + (CASE WHEN person1LN is not null then person1LN else ' ' end)) AS FullName from usermaster U inner join DesignationMaster D On u.DesigID=D.DesigID inner join departmentmaster DE on DE.DeptID=U.DeptID WHERE U.UserID=@UserID;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@UserID";
        dbParam.Value = UserID;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetSLAName(string srid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "select slaname from svcrequest WHERE SRID=@srid";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@srid";
        dbParam.Value = srid;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// TO Get Response time and Resolution time
    /// </summary>
    /// <param name="slaname"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetRespResTime(string slaname)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "select distinct (SELECT DATEADD(mi, IsNull(RespTimeD,0)*24*60 + IsNull(RespTimeH,0)*60 + IsNull(RespTimeM,0), getdate()) as [RespDueByTime]  FROM SLAMaster WHERE SLAName=@slaname) AS RespDueByTime,(SELECT DATEADD(mi, IsNull(ResoTimeD,0)*24*60 + IsNull(ResoTimeH,0)*60 + IsNull(ResoTimeM,0),  getdate()) FROM SLAMaster WHERE SLAName=@slaname)as DueByTime  from svcrequest WHERE SLAName=@slaname";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@slaname";
        dbParam.Value = slaname;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetAssignToEmail(Int32 UserID)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "select EmailID from UserMaster  where UserID=@UserID";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@UserID";
        dbParam.Value = UserID;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
}

public class MailTrackDB
{
    public MailTrackDB()
    {
    }
    public static int AddUpdateMailTrack(MailTrack mailtrack)
    {
        int result = 0;
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_MailTrack", con);
        com.CommandType = CommandType.StoredProcedure;
        // SID
        com.Parameters.Add("@SID", SqlDbType.Int);
        com.Parameters["@SID"].Value = mailtrack.SID;
         // SRID
        com.Parameters.Add("@SRID", SqlDbType.VarChar, 20);
        com.Parameters["@SRID"].Value = mailtrack.SRID;
        // Body
        com.Parameters.Add("@Body", SqlDbType.VarChar, 2500);
        com.Parameters["@Body"].Value = mailtrack.Body;
        // FromName
        com.Parameters.Add("@FromName", SqlDbType.VarChar, 250);
        com.Parameters["@FromName"].Value = mailtrack.FromName;
        // FromEmail
        com.Parameters.Add("@FromEmail", SqlDbType.VarChar, 250);
        com.Parameters["@FromEmail"].Value = mailtrack.FromEmail;
        // ToEmail
        com.Parameters.Add("@ToEmail", SqlDbType.VarChar, 250);
        com.Parameters["@ToEmail"].Value = mailtrack.ToEmail;
        // CcEmail
        com.Parameters.Add("@CcEmail", SqlDbType.VarChar, 250);
        if (mailtrack.CcEmail == string.Empty)
            com.Parameters["@CcEmail"].Value = System.Data.SqlTypes.SqlString.Null;
        else
        com.Parameters["@CcEmail"].Value = mailtrack.CcEmail;
        // BccEmail
        com.Parameters.Add("@BccEmail", SqlDbType.VarChar, 250);
        if (mailtrack.BccEmail == string.Empty)
            com.Parameters["@BccEmail"].Value = System.Data.SqlTypes.SqlString.Null;
        else
            com.Parameters["@BccEmail"].Value = mailtrack.BccEmail;
        //Success
        com.Parameters.Add("@Success", SqlDbType.TinyInt);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        // transe by]
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = mailtrack.TransBy;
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
        return result ;
    }
    public static System.Data.DataSet GetMailTrackDetails(string srid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "select * from MailTrack where SRID=@SRID order by CreatedON desc;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@SRID";
        dbParam.Value = srid;
        dbParam.DbType = System.Data.DbType.StringFixedLength;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
}
