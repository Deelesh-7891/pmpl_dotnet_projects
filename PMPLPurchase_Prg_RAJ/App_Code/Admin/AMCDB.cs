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
using System.Collections;
using System.Data.SqlClient;
using System.Text;

/// <summary>
/// Summary description for AMCDB
/// </summary>
public class AMCDB
{
	public AMCDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    ///  To get AMC Group data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetAMCGroupData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT AMCID, AMC_Code,convert(varchar, AMC_From,103) as AMC_From ,convert(varchar, AMC_To,103)as AMC_To  FROM AMC_Group  Order By AMC_Code";
        string queryString = "SELECT AMCID, AMC_Code,convert(varchar, AMC_From,103) as AMC_From ,convert(varchar, AMC_To,103)as AMC_To,AMC_Group.VendID,SAID,VendName,"
                            + " (select count(*) from amc_master where amcid=amc_group.amcid) as Total_System,"
                            + " (select sum(amc_amount)  from amc_master where amcid=amc_group.amcid) as amount"
                            + "  FROM AMC_Group INNER JOIN VendorMaster on AMC_Group.VendID=VendorMaster.VendID  Order By AMC_Code";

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
    ///  To get AMC group details data
    /// </summary>
    /// <param name="amcid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetAMCGroupDetails(int amcid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (amcid > 0)
            queryString = "select SH.SystemID,SH.SystemName,LM.Locname,SM.StoreName from SysCreateHeader SH inner join  amc_master AM on SH.SystemID=AM.SystemID inner join LocationMaster LM on SH.LocID=LM.LocID inner join storemaster SM on SH.StoreID=SM.storeID where AM.AMCID=@amcid";
        else
            queryString = "select SH.SystemID,SH.SystemName,LM.Locname,SM.StoreName from SysCreateHeader SH inner join  amc_master AM on SH.SystemID=AM.SystemID inner join LocationMaster LM on SH.LocID=LM.LocID inner join storemaster SM on SH.StoreID=SM.storeID";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (amcid > 0)
        {
            dbParam.ParameterName = "@amcid";
            dbParam.Value = amcid;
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
    ///  To Bind AmcGrid-prince
    /// </summary>
    /// <param name="amcid"></param>
    /// <returns></returns>
    public static  System.Data.DataSet GetAMCGridData(string systemid,string srno)
    {

        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        
        //string queryString = "select ISNULL(am.aid,0) as aid,am.amcid,am.isamc,am.amc_amount,sh.systemid,sh.systemname,sh.locid,lm.locname,sh1.SerialNum,sh1.MakeType from amc_master am"
        //                + " right outer join syscreateheader sh on am.systemid=sh.systemid"
        //                + " inner join syscreateline1 sh1 on sh.systemid=sh1.systemid"
        //                + " inner join locationmaster lm on lm.locid=sh.locid where sh.systemstatus=1 and sh1.itemstatus='LIVE'";

         string queryString = " select isnull(am.aid,0) as aid,am.amcid,am.isamc,am.amc_amount,sh.systemid,sh.locid,sh.systemname,lm.locname,sh1.serialnum,sh1.maketype from syscreateheader sh"
                            + " inner join syscreateline1 sh1 on sh.systemid=sh1.systemid"
                            + " inner join locationmaster lm on lm.locid=sh.locid"
                            + " left outer join amc_master am on am.systemid=sh1.systemid and (am.serialnum=sh1.serialnum or  sh1.serialnum is null) "
                            + " where  sh1.itemstatus='LIVE' and sh.systemstatus=1";

        //if (systemid == "0")
        //    queryString ="select am.aid,am.amcid,am.isamc,am.amc_amount,sh.systemid,sh.systemname,sh.locid,lm.locname,sh1.SerialNum,sh1.MakeType from amc_master am"
        //                + " right outer join syscreateheader sh on am.systemid=sh.systemid"
        //                + " inner join syscreateline1 sh1 on sh.systemid=sh1.systemid"
        //                + " inner join locationmaster lm on lm.locid=sh.locid where sh.systemstatus=1 and sh1.itemstatus='LIVE' order by sh.systemid";
        if (systemid != "0")
        {
            queryString += " and sh.SystemID=@systemid";//order by sh.systemid";
        }
        if (srno != "0")
        {
            queryString += " and sh1.SerialNum=@srno";
        }
        //if (amcid != 0)
        //{
        //    queryString += " and am.AMCID=@amcid";
        //}
        queryString += " order by sh1.systemid";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam ;//= new System.Data.SqlClient.SqlParameter();
        if (systemid != "0")
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@systemid";
            dbParam.Value =systemid;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }
        if (srno != "0")
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@srno";
            dbParam.Value = srno;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }
        //if (amcid != 0)
        //{
        //    dbParam = new System.Data.SqlClient.SqlParameter();
        //    dbParam.ParameterName = "@amcid";
        //    dbParam.Value = amcid;
        //    dbParam.DbType = System.Data.DbType.Int32;
        //    dbCommand.Parameters.Add(dbParam);
        //}

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
       }

    public static System.Data.DataSet GetAmcHistoryReport(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT AMCID,AMC_CODE,Convert(varchar,AMC_From,103) as AMC_From,Convert(varchar,AMC_To,103) as AMC_To, Systemid,amc_amount,SerialNum,ProductNo from amc_history where 1=1";
                            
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
    public static System.Data.DataSet GetAmcDetailReport(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "select row_number() over (order by amc_group.AMC_CODE) as SrNo,amc_group.amcid,amc_group.AMC_CODE,Convert(varchar,amc_group.AMC_From,103) as AMC_From ,Convert(varchar,amc_group.AMC_To,103) as AMC_To ,amc_master.systemid,amc_master.SerialNum,amc_master.ProductNo,amc_master.amc_amount,vendname from amc_group"
                             + " inner join amc_master on amc_group.AMCID=amc_master.amcid"
                             + " inner join vendormaster on amc_group.vendid=vendormaster.vendid where 1=1";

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
    //public static System.Data.DataSet GetAMCGridData(int amcid)
    //{
    //    string connString = Constants.conString;
    //    System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
    //    string queryString;

    //    if (amcid >0)
    //        queryString = "select am.aid,am.amcid,isnull(am.isamc,0) as isamc ,am.amc_amount,sh.systemid,sh.systemname,sh.locid,lm.locname from amc_master am right outer join syscreateheader sh on am.systemid=sh.systemid inner join locationmaster lm on lm.locid=sh.locid where sh.systemstatus=1 AND am.AMCID=@amcid";
    //    else
    //        queryString = "select am.aid,am.amcid,am.isamc,am.amc_amount,sh.systemid,sh.systemname,sh.locid,lm.locname from amc_master am"
    //                        + " right outer join syscreateheader sh on am.systemid=sh.systemid"
    //                         + " inner join locationmaster lm on lm.locid=sh.locid where sh.systemstatus=1";

    //    System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
    //    dbCommand.CommandText = queryString;
    //    dbCommand.Connection = dbConnection;

    //    System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
    //    if (amcid > 0)
    //    {
    //        dbParam.ParameterName = "@amcid";
    //        dbParam.Value = amcid;
    //        dbParam.DbType = System.Data.DbType.Int32;
    //        dbCommand.Parameters.Add(dbParam);
    //    }

    //    System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
    //    dataAdapter.SelectCommand = dbCommand;
    //    System.Data.DataSet dataSet = new System.Data.DataSet();
    //    dataAdapter.Fill(dataSet);
    //    return dataSet;
    //}
    /// <summary>
    /// To retrive AMCgroup data by amcid
    /// </summary>
    /// <param name="amcid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetAMCGroupData(int amcid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (amcid > 0)
            queryString = "SELECT AMCID, AMC_Code,convert(varchar, AMC_From,103) as AMC_From ,convert(varchar, AMC_To ,103) as AMC_To  FROM AMC_Group WHERE (AMCID=@amcid) Order By AMC_Code";
        else
            queryString = "SELECT AMCID, AMC_Code, convert(varchar, AMC_From,103) as AMC_From,Convert(varchar, AMC_To,103) as AMC_To  FROM AMC_Group Order By AMC_Code";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (amcid > 0)
        {
            dbParam.ParameterName = "@amcid";
            dbParam.Value = amcid;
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
    /// prince
    /// </summary>
    /// <param name="amcid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetAMCDetails(int  amcid, string sysid,string serno)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT AMCID, AMC_Code,convert(varchar, AMC_From,103) as AMC_From ,convert(varchar, AMC_To,103)as AMC_To  FROM AMC_Group   WHERE AMCID=@amcid Order By AMC_Code;";
        //queryString += "SELECT '1' AS sno, am.aid,am.amcid,isnull(am.isamc,0) as isamc ,am.amc_amount,sh.systemid,sh.systemname,sh.locid,lm.locname from amc_master am right outer join syscreateheader sh on am.systemid=sh.systemid inner join locationmaster lm on lm.locid=sh.locid where sh.systemstatus=1;";
        //queryString += "select am.aid,am.amcid,am.isamc,am.amc_amount,sh.systemid,sh.systemname,sh.locid,lm.locname,sh1.SerialNum,sh1.MakeType from amc_master am"
        //                + " right outer join syscreateheader sh on am.systemid=sh.systemid"
        //                + " inner join syscreateline1 sh1 on sh.systemid=sh1.systemid"
        //                + " inner join locationmaster lm on lm.locid=sh.locid where sh.systemstatus=1 and sh1.itemstatus='LIVE' order by sh.systemid;";
        queryString += " select isnull(am.aid,0) as aid,am.amcid,am.isamc,am.amc_amount,sh.systemid,sh.locid,sh.systemname,lm.locname,sh1.serialnum,sh1.maketype from syscreateheader sh"
                            + " inner join syscreateline1 sh1 on sh.systemid=sh1.systemid"
                            + " inner join locationmaster lm on lm.locid=sh.locid"
                            + " left outer join amc_master am on am.systemid=sh1.systemid and (am.serialnum=sh1.serialnum or  sh1.serialnum is null) "
                            + " where  sh1.itemstatus='LIVE' and sh.systemstatus=1";
        if (sysid != "0")
        {
            queryString += " and sh.SystemID=@sysid";
        }
        if (serno != "0")
        {
            queryString += " and sh1.SerialNum=@serno";
        }
        queryString += ";";

        queryString += "SELECT attachid,attachname,[filename],[size],'U' AS Status from AMC_Attachment where AMCID=@amcid ";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@amcid";
        dbParam.Value = amcid;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        if (sysid != "0")
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@sysid";
            dbParam.Value = sysid;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }
        if (serno != "0")
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@serno";
            dbParam.Value = serno;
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
    /// fOR BIND DROPDOWNLIST
    /// </summary>
    /// <param name="amcid"></param>
    /// <returns></returns>  
    public static System.Data.DataSet GetAMCDDLData(int amcid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (amcid > 0)
            queryString = "SELECT convert(varchar, AMC_From,103) as AMC_From,Convert(varchar, AMC_To,103) as AMC_To from AMC_Group where AMCID=@amcid";
        else
            queryString = "SELECT AMC_From,AMC_To from AMC_Group";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (amcid > 0)
        {
            dbParam.ParameterName = "@amcid";
            dbParam.Value = amcid;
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
   ///  To add/Update AmcGroup
   /// </summary>
   /// <param name="amc"></param>
   /// <returns></returns>
    public static int AddUpdateAMCGroup(AMC amc)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_AMCGROUP", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // AMC ID
        prm = com.Parameters.Add("@AMCID", SqlDbType.Int);
        prm.Value = amc.AMCID;
        // AMC CODE
        prm = com.Parameters.Add("@AMC_Code", SqlDbType.VarChar, 25);
        prm.Value = amc.AMC_Code;
        // AMC From
        prm = com.Parameters.Add("@AMC_From", SqlDbType.DateTime);
        prm.Value =Cls_ValidateDate.Validate_DateConCat( amc.AMC_From);
        // AMC TO
        prm = com.Parameters.Add("@AMC_To", SqlDbType.DateTime);
        prm.Value =Cls_ValidateDate.Validate_DateConCat( amc.AMC_To);
        // VendID
        prm = com.Parameters.Add("@VendID", SqlDbType.Int);
        prm.Value = amc.VendID;
        // AMC SRID
        prm = com.Parameters.Add("@SAID", SqlDbType.VarChar, 15);
        prm.Value = amc.SAID;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = amc.TransBy;
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;
        //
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


    public static int AddUpdateAMCGroupHistory(AMC amc)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_AMC_HISTORY", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // AMC ID
        prm = com.Parameters.Add("@AMCID", SqlDbType.Int);
        prm.Value = amc.AMCID;
        
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;
        //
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
    /// TO Delete AMC Group
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int DeleteAMCGroup(int amcid)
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
    ///  To Delete multiple records
    /// </summary>
    /// <param name="objamc"></param>
    /// <returns></returns>
    public static Hashtable RemoveAMC(AMC[] objamc)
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

            for (int i = 0; i < objamc.Length; i++)
            {
                com = new SqlCommand("DELETE_AMCGROUP", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@AMCID", SqlDbType.Int);
                prm.Value = objamc[i].AMCID;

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
