using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Text;
using System.Configuration;

/// <summary>
/// Summary description for cls_dumy
/// </summary>
public class cls_dumy
{
	public cls_dumy()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public static DataSet GetSvcReportcrptData(string strStatus)
    {

        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT distinct S.SRID,S.CatID,S.ReqStatusName,S.PrName,S.CatName,S.SubCatID,S.SubCatName,SM.TypeDesc as SystemType,S.ItemID,SH.SystemName,S.ReqItem,S.SRSubject,S.SRDesc,S.RequestMode,S.ModeName,S.LevelID,S.LevelName,S.PrID,S.ReqStatusID,S.SystemID,SH.SystemName,S.UserID,S.RequesterName,S.DeptName,S.AssignedTo,S.AssignedToName,S.RespDueByTime,S.DueByTime,S.SLAName,S.TemplateID,S.Resolution,S.CreatedOn,S.CreatedBy,S.CreatedByName,U.EmpCode,U.DesigID,U.Mobile,U.ContactNo,U.Extn,U.EmailID,D.DesigName,L.LocName,L.LocID,ST.StoreID,ST.StoreName FROM Vw_SvcRequest S INNER JOIN UserMaster U ON U.UserID=S.UserID INNER JOIN DesignationMaster D ON U.DesigID=D.DesigID INNER JOIN SysCreateHeader SH on S.SystemID=SH.SystemID INNER JOIN LocationMaster L on SH.locid=L.locid INNER JOIN SystemTypeMaster SM On SH.SystemType=SM.TypeID inner join StoreMaster ST  on ST.LocID=L.LocID";
        //string queryString = "select top 5 count(srid) as srid,catname from vw_svcrequest group by catname;";
        //queryString = queryString + "select top 5 count(srid) as srid,catname, reqstatusname from vw_svcrequest where  reqstatusname='CLOSED' group by catname,reqstatusname";


        //string queryString = "select top 5 count(srid) as srid,catname from vw_svcrequest group by catname UNION select count(srid) as srid, 'Others' from vw_svcrequest where catname not in (select top 5 catname from vw_svcrequest group by catname);";
        //queryString = queryString + "select top 5 count(srid) as srid,catname, reqstatusname from vw_svcrequest Where  reqstatusname='" + strStatus + "' group by catname,reqstatusname UNION select count(srid) as srid, 'Others' As CatName, '" + strStatus + "' As reqstatusname from vw_svcrequest where reqstatusname='" + strStatus + "' And catname not in (select top 5 catname from vw_svcrequest Where  reqstatusname='" + strStatus + "' group by catname,reqstatusname)";
        //queryString = queryString + "select top 5 count(srid) as srid,catname, reqstatusname from vw_svcrequest Where  reqstatusname='CLOSED' group by catname,reqstatusname UNION select count(srid) as srid, 'Others' As CatName, 'CLOSED' As reqstatusname from vw_svcrequest where reqstatusname='CLOSED' And catname not in (select top 5 catname from vw_svcrequest Where  reqstatusname='CLOSED' group by catname,reqstatusname)";

        string queryString = "select top 5 count(srid) as srid,catname from Vw_Graph group by catname UNION select count(srid) as srid, 'Others' from Vw_Graph where catname not in (select top 5 catname from Vw_Graph group by catname);";
        //queryString = queryString + "select top 5 count(srid) as srid,catname, reqstatusname from Vw_Graph Where  reqstatusname='" + strStatus + "' group by catname,reqstatusname UNION select count(srid) as srid, 'Others' As CatName, '" + strStatus + "' As reqstatusname from Vw_Graph where reqstatusname='" + strStatus + "' And catname not in (select top 5 catname from Vw_Graph Where  reqstatusname='" + strStatus + "' group by catname,reqstatusname)";
        queryString = queryString + "select top 5 count(srid) as srid,catname, reqstatusname from Vw_Graph Where  " + strStatus + "  group by catname,reqstatusname UNION select count(srid) as srid, 'Others' As CatName, '" + strStatus + "' As reqstatusname from Vw_Graph " + strStatus + " And catname not in (select top 5 catname from Vw_Graph  " + strStatus + "  group by catname,reqstatusname)";
        //queryString = queryString + "select top 5 count(srid) as srid,catname, reqstatusname from vw_svcrequest Where  reqstatusname='CLOSED' group by catname,reqstatusname UNION select count(srid) as srid, 'Others' As CatName, 'CLOSED' As reqstatusname from vw_svcrequest where reqstatusname='CLOSED' And catname not in (select top 5 catname from vw_svcrequest Where  reqstatusname='CLOSED' group by catname,reqstatusname)";




        // string queryString = "select top (5) SRID,assignedtoname,SubCatName from vw_svcrequest";


        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        DataTable dt = new DataTable();
        //dataAdapter.Fill(dt);
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    //-------------------------------arti------------------------------------------------
    #region Arti
    public static DataSet GetSvcReportcrptData(StringBuilder sbCond, int tp)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;//"select top 5 count(srid) as srid,catname from vw_svcrequest";
      
        //if (sbCond.ToString() != string.Empty)
        if (tp == 0)
        {
            //queryString = queryString + sbCond.ToString();

            //queryString = queryString + sbCond.ToString() + " group by catname UNION select count(srid) as srid, 'Others' from vw_svcrequest";
            //queryString = queryString + sbCond.ToString() + " AND catname not in (select top 5 catname from vw_svcrequest";
            
            // Commented By prince
            //----  queryString = "select Top 5 Count(srid) As srid,catname from vw_svcrequest";

            queryString = "select Top 5 Count(srid) As srid,catname from Vw_Graph";
            queryString += " " + sbCond.ToString() +  " group by catname";
        }
        else
        {
            //queryString += " " + sbCond.Replace(" WHERE ", " AND ").ToString() + " group by catname"; 

            //---- Commented By prince

            //queryString = "Select Top 5 Count(srid) As srid,catname from vw_svcrequest " + sbCond.ToString() + " group by catname UNION select count(srid) as srid, 'Others' from vw_svcrequest " + sbCond.ToString() + " And catname not in (select top 5 catname from vw_svcrequest " + sbCond.ToString() + " group by catname);";

            //------
            queryString = "Select Top 5 Count(srid) As srid,catname from Vw_Graph " + sbCond.ToString() + " group by catname UNION select count(srid) as srid, 'Others' from Vw_Graph " + sbCond.ToString() + " And catname not in (select top 5 catname from Vw_Graph " + sbCond.ToString() + " group by catname);";
        }
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static DataSet GetSvcReportlocationData(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;//"select top 5 count(srid) as srid,catname from vw_svcrequest";

        //if (sbCond.ToString() != string.Empty)
        if (sbCond.ToString() != string.Empty)
        {
            queryString = "select Top 5 Count(srid) As srid,LocName from Vw_Graph group by locName";
            
        }
        else
        {
            queryString += " " + sbCond.Replace(" WHERE ", " AND ").ToString() + " group by locname"; 

            //---- Commented By prince

            //queryString = "Select Top 5 Count(srid) As srid,Locname from vw_svcrequest " + sbCond.ToString() + " group by LocName UNION select count(srid) as srid, 'Others' from vw_svcrequest " + sbCond.ToString() + " And catname not in (select top 5 catname from vw_svcrequest " + sbCond.ToString() + " group by catname);";

            //------
           // queryString = "Select Top 5 Count(srid) As srid,catname from Vw_Graph " + sbCond.ToString() + " group by catname UNION select count(srid) as srid, 'Others' from Vw_Graph " + sbCond.ToString() + " And catname not in (select top 5 catname from Vw_Graph " + sbCond.ToString() + " group by catname);";
        }
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static DataSet GetSvcReportcrptLocPieData(StringBuilder cond, string locname)
    {

        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = null;

        if (cond.ToString() == string.Empty)
        {
           queryString = "select count(srid) as srid, reqstatusname from Vw_Graph  Where locname='" + locname + "' group by reqstatusname";
        }
        else
        {
            queryString = "select count(srid) as srid, reqstatusname from Vw_Graph  " + cond.ToString()  + "  and  locname='" + locname + " ' group by reqstatusname";
        }
  
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        DataTable dt = new DataTable();
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static DataSet GetSvcReportcrptSvcEnggPieData(StringBuilder cond, string svcengname)
    {

        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = null;

        if (cond.ToString() == string.Empty)
        {
            queryString = "select count(srid) as srid, reqstatusname  from Vw_Graph  Where AssignedToName='" + svcengname + "' group by reqstatusname";
        }
        else
        {
            queryString = "select count(srid) as srid,  reqstatusname from Vw_Graph  " + cond.ToString() + "  and  AssignedToName='" + svcengname + " ' group by reqstatusname";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        DataTable dt = new DataTable();
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static DataSet GetSvcReportcrptPriorityPieData(StringBuilder cond, string monthname)
    {

        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = null;

        if (cond.ToString() == string.Empty)
        {
            queryString = "select count(srid) as srid, prname from Vw_Graph  Where monthname='" + monthname + "' group by prname";
        }
        else
        {
            queryString = "select count(srid) as srid, prname from Vw_Graph  " + cond.ToString() + "  and  monthname='" + monthname + " ' group by prname";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        DataTable dt = new DataTable();
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static DataSet GetSvcReportcrptStorePieData(StringBuilder cond, string storename)
    {

        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = null;

        if (cond.ToString() == string.Empty)
        {
            queryString = "select count(srid) as srid, reqstatusname from Vw_Graph  Where storename='" + storename + "' group by reqstatusname";
        }
        else
        {
            queryString = "select count(srid) as srid, reqstatusname from Vw_Graph  " + cond.ToString() + "  and  storename='" + storename + " ' group by reqstatusname";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        DataTable dt = new DataTable();
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    //public static DataTable GetDataTableStore(StringBuilder sbCond)
    //{
    //    SqlCommand com;
    //    string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
    //    SqlConnection con = con = new SqlConnection(connString);
    //    DataTable dtData = new DataTable();
    //    com = new SqlCommand("SP_TICKETINGSTOREWISE", con);
    //    com.CommandType = CommandType.StoredProcedure;
    //    if (sbCond.ToString() == string.Empty)
    //    {
    //        com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
    //    }
    //    else
    //    {
    //        com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
    //    }
        
    //    //com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

    //    if (con.State != ConnectionState.Open)
    //        con.Open();
    //    SqlDataAdapter sda = new SqlDataAdapter(com);
    //    sda.Fill(dtData);
    //    con.Close();
    //    return dtData;
    //}
    public static DataTable GetDataTableLocation(StringBuilder sbCond)
    {
        SqlCommand com;
        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        SqlConnection con = con = new SqlConnection(connString);
        DataTable dtData = new DataTable();
        com = new SqlCommand("SP_TICKETINGLOCATIONWISETEMP", con);
        com.CommandType = CommandType.StoredProcedure;
        if (sbCond.ToString() == string.Empty)
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
        }
        else
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
        }

        //com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

        if (con.State != ConnectionState.Open)
            con.Open();
        SqlDataAdapter sda = new SqlDataAdapter(com);
        sda.Fill(dtData);
        con.Close();
        return dtData;
    }
    public static DataTable GetDataTablePriority(StringBuilder sbCond)
    {
        SqlCommand com;
        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        SqlConnection con = con = new SqlConnection(connString);
        DataTable dtData = new DataTable();
        com = new SqlCommand("SP_TICKETINGPRIORITYWISE", con);
        com.CommandType = CommandType.StoredProcedure;
        if (sbCond.ToString() == string.Empty)
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
        }
        else
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
        }

        //com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

        if (con.State != ConnectionState.Open)
            con.Open();
        SqlDataAdapter sda = new SqlDataAdapter(com);
        sda.Fill(dtData);
        con.Close();
        return dtData;
    }
    public static DataTable GetDataTableStore(StringBuilder sbCond)
    {
        SqlCommand com;
        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        SqlConnection con = con = new SqlConnection(connString);
        DataTable dtData = new DataTable();
        com = new SqlCommand("SP_TICKETINGSTOREWISE", con);
        com.CommandType = CommandType.StoredProcedure;
        if (sbCond.ToString() == string.Empty)
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
        }
        else
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
        }

        //com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

        if (con.State != ConnectionState.Open)
            con.Open();
        SqlDataAdapter sda = new SqlDataAdapter(com);
        sda.Fill(dtData);
        con.Close();
        return dtData;
    }
    //public static DataTable GetDataTableStore(StringBuilder sbCond)
    //{
    //    SqlCommand com;
    //    string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
    //    SqlConnection con = con = new SqlConnection(connString);
    //    DataTable dtData = new DataTable();
    //    com = new SqlCommand("SP_TICKETINGSTOREWISE", con);
    //    com.CommandType = CommandType.StoredProcedure;
    //    if (sbCond.ToString() == string.Empty)
    //    {
    //        com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
    //    }
    //    else
    //    {
    //        com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
    //    }

    //    //com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

    //    if (con.State != ConnectionState.Open)
    //        con.Open();
    //    SqlDataAdapter sda = new SqlDataAdapter(com);
    //    sda.Fill(dtData);
    //    con.Close();
    //    return dtData;
    //}
    //public static DataTable GetDataTablePriority(StringBuilder sbCond)
    //{
    //    SqlCommand com;
    //    string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
    //    SqlConnection con = con = new SqlConnection(connString);
    //    DataTable dtData = new DataTable();
    //    com = new SqlCommand("SP_TICKETINGPRIORITYWISE", con);
    //    com.CommandType = CommandType.StoredProcedure;
    //    if (sbCond.ToString() == string.Empty)
    //    {
    //        com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
    //    }
    //    else
    //    {
    //        com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
    //    }

    //    //com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

    //    if (con.State != ConnectionState.Open)
    //        con.Open();
    //    SqlDataAdapter sda = new SqlDataAdapter(com);
    //    sda.Fill(dtData);
    //    con.Close();
    //    return dtData;
    //}
    public static DataSet GetSvcRequesterReport(StringBuilder sbCond, int tp)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;
        if (tp == 0)
        {
            queryString = "select Top 5 Count(srid) As srid,requestername from Vw_Graph";
            queryString += " " + sbCond.ToString() + " group by requestername";
        }
        else
        {
            queryString = "Select Top 5 Count(srid) As srid,requestername from Vw_Graph " + sbCond.ToString() + " group by requestername UNION select count(srid) as srid, 'Others' from Vw_Graph " + sbCond.ToString() + " And requestername not in (select top 5 requestername from Vw_Graph " + sbCond.ToString() + " group by requestername);";
        }
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static DataTable GetDataTableRequester(StringBuilder sbCond, int tp)
    {

        SqlCommand com;
        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        SqlConnection con = con = new SqlConnection(connString);
        DataTable dtData = new DataTable();
        com = new SqlCommand("REQUESRERREPORT", con);
        com.CommandType = CommandType.StoredProcedure;
        if (sbCond.ToString() == string.Empty)
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
        }
        else
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
        }
        
        com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

        if (con.State != ConnectionState.Open)
            con.Open();
        SqlDataAdapter sda = new SqlDataAdapter(com);
        sda.Fill(dtData);
        con.Close();
        return dtData;
    }

    public static DataTable GetDataTableSvcEngg(StringBuilder sbCond)
    {

        SqlCommand com;
        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        SqlConnection con = con = new SqlConnection(connString);
        DataTable dtData = new DataTable();
        com = new SqlCommand("[SP_TICKETINGSERVICEENGG.WISE]", con);
        com.CommandType = CommandType.StoredProcedure;
        if (sbCond.ToString() == string.Empty)
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
        }
        else
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
        }

        //com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

        if (con.State != ConnectionState.Open)
            con.Open();
        SqlDataAdapter sda = new SqlDataAdapter(com);
        sda.Fill(dtData);
        con.Close();
        return dtData;
    }

    //-------------------------------****------------------------------------------------
    #endregion 
    public static DataSet GetSvcRepPie(StringBuilder sbcond, string catname)
    {
        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;

        //tp=0 for Not Other and tp=1 for Other
        if (catname != "Others")
        {
            if (sbcond.ToString() == string.Empty)
            {
                queryString = "select  count(srid) as srid,reqstatusname from Vw_Graph  where  catname=@catname group by reqstatusname";
            }
            else
            {
                queryString = "select  count(srid) as srid,reqstatusname from Vw_Graph " + sbcond.ToString() + " and  catname=@catname group by reqstatusname";
            }

        }
        else
        {
            if (sbcond.ToString() == string.Empty)
            {
               queryString= "select  count(srid) as srid,reqstatusname from Vw_Graph where catname not in (select top 5 catname from Vw_Graph group by catname) group by reqstatusname";
            }
            else
            {
                queryString = "select  count(srid) as srid,reqstatusname from Vw_Graph " + sbcond.ToString() + " and catname not in (select top 5 catname from Vw_Graph group by catname) group by reqstatusname";
            }
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@catname";
        dbParam.Value = catname;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        DataTable dt = new DataTable();
        //dataAdapter.Fill(dt);
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;

    }
    public static DataSet GetSvcReportcrptData1(string catname)
    {

        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT distinct S.SRID,S.CatID,S.ReqStatusName,S.PrName,S.CatName,S.SubCatID,S.SubCatName,SM.TypeDesc as SystemType,S.ItemID,SH.SystemName,S.ReqItem,S.SRSubject,S.SRDesc,S.RequestMode,S.ModeName,S.LevelID,S.LevelName,S.PrID,S.ReqStatusID,S.SystemID,SH.SystemName,S.UserID,S.RequesterName,S.DeptName,S.AssignedTo,S.AssignedToName,S.RespDueByTime,S.DueByTime,S.SLAName,S.TemplateID,S.Resolution,S.CreatedOn,S.CreatedBy,S.CreatedByName,U.EmpCode,U.DesigID,U.Mobile,U.ContactNo,U.Extn,U.EmailID,D.DesigName,L.LocName,L.LocID,ST.StoreID,ST.StoreName FROM Vw_SvcRequest S INNER JOIN UserMaster U ON U.UserID=S.UserID INNER JOIN DesignationMaster D ON U.DesigID=D.DesigID INNER JOIN SysCreateHeader SH on S.SystemID=SH.SystemID INNER JOIN LocationMaster L on SH.locid=L.locid INNER JOIN SystemTypeMaster SM On SH.SystemType=SM.TypeID inner join StoreMaster ST  on ST.LocID=L.LocID";
        string queryString = string.Empty;
        if (catname != "Others")
        {
            //queryString = "select  count(srid) as srid,reqstatusname from vw_svcrequest where catname=@catname group by reqstatusname";
            queryString = "select  count(srid) as srid,reqstatusname from Vw_Graph where catname=@catname group by reqstatusname";
        }
        else
        {
            //queryString = "select  count(srid) as srid,reqstatusname from vw_svcrequest where catname not in (select top 5 catname from vw_svcrequest group by catname) group by reqstatusname";
            queryString = "select  count(srid) as srid,reqstatusname from Vw_Graph where catname not in (select top 5 catname from Vw_Graph group by catname) group by reqstatusname";
        }
        //queryString = queryString + "select top 5 count(srid) as srid,catname, reqstatusname from vw_svcrequest where  reqstatusname='CLOSED' group by catname,reqstatusname";

        // string queryString = "select top (5) SRID,assignedtoname,SubCatName from vw_svcrequest";


        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@catname";
        dbParam.Value = catname;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);



        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        DataTable dt = new DataTable();
        //dataAdapter.Fill(dt);
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static DataTable GetDataTable(StringBuilder sbCond, int tp)
    {

        SqlCommand com;
        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        SqlConnection con = con = new SqlConnection(connString);
        DataTable dtData = new DataTable();
        com = new SqlCommand("Performance3", con);
        com.CommandType = CommandType.StoredProcedure;
        if (sbCond.ToString() == string.Empty)
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = System.Data.SqlTypes.SqlString.Null;
        }
        else
        {
            com.Parameters.Add("@Status", SqlDbType.VarChar, 2000).Value = sbCond.ToString();
        }
        com.Parameters.Add("@tp", SqlDbType.Int).Value = tp;

        if (con.State != ConnectionState.Open)
            con.Open();
        com.CommandTimeout = 1000;
        SqlDataAdapter sda = new SqlDataAdapter(com);
        //con.ConnectionTimeout = 1000;
        sda.Fill(dtData);
        con.Close();
        return dtData;
    }
    public static DataTable GetDataTable1(StringBuilder sbCond)
    {

        SqlCommand com;
        string connString = ConfigurationManager.ConnectionStrings["SqlConnString"].ConnectionString;
        SqlConnection con = con = new SqlConnection(connString);
        DataTable dtData = new DataTable() ;
        com = new SqlCommand("Performance1", con);
        com.CommandType = CommandType.StoredProcedure;
        com.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = sbCond;

        if (con.State != ConnectionState.Open)
            con.Open();
        SqlDataAdapter sda = new SqlDataAdapter(com);
        sda.Fill(dtData);
        con.Close();
        return dtData;
    }
}
