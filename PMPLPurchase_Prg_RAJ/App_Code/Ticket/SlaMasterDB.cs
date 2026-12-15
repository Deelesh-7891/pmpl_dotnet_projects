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
using System.Collections;

/// <summary>
/// Summary description for SlaMasterDB
/// </summary>
public class SlaMasterDB
{
    public SlaMasterDB()
    {
        //
    }
    /// <summary>
    /// To retrieve all SlaMaster data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetSLAData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT SLAID,SLAName,(Convert(varchar, IsNull(RespTimeD,0)) + 'Days ' + Convert(varchar, IsNull(RespTimeH,0)) + 'Hrs ' + Convert(varchar, IsNull(RespTimeM,0)) + 'Mins') AS ResponseTime,(Convert(Varchar,IsNull(ResoTimeD,0)) + 'Days ' + Convert(Varchar,IsNull(ResoTimeH,0)) + 'Hrs ' + Convert(Varchar,IsNull(ResoTimeM,0)) + 'Min') AS ResolutionTime,Status FROM SLAMaster";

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
    /// To retreive all Sla Data w.r.t slaname
    /// </summary>
    /// <param name="solnid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSLAData(string slaName)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT * FROM Vw_SLADetails";
        if (slaName != string.Empty)
        {
            queryString += " WHERE SLAName=@SLAName";
        }
        queryString += " ORDER BY RunOrder;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (slaName != string.Empty)
        {
            dbParam.ParameterName = "@SLAName";
            dbParam.Value = slaName;
            dbParam.DbType = System.Data.DbType.StringFixedLength;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    /// <summary>
    /// To add/update SLA
    /// </summary>
    /// <param name="Sla"></param>
    /// <returns></returns>
    public static Hashtable AddUpdateSla(SlaMaster Sla)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_SLAMASTER", con);
        com.CommandType = CommandType.StoredProcedure;
        // SLA Id
        SqlParameter prm = com.Parameters.Add("@SlaID", SqlDbType.Int);
        prm.Value = Sla.SLAId;
        prm.Direction = ParameterDirection.InputOutput;
        // SLAName
        prm = com.Parameters.Add("@SLAName", SqlDbType.VarChar, 25);
        prm.Value = Sla.SLAName;
        // SLA Description
        prm = com.Parameters.Add("@SLADesc", SqlDbType.VarChar, 100);
        if (Sla.SLADesc == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = Sla.SLADesc;
        // ResponseTime Days
        prm = com.Parameters.Add("@RespTimeD", SqlDbType.Int);
        if (Sla.RespTimeD == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.RespTimeD;
        // ResponseTime Hours
        prm = com.Parameters.Add("@RespTimeH", SqlDbType.Int);
        if (Sla.RespTimeH == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.RespTimeH;
        // ResponseTime Minutes
        prm = com.Parameters.Add("@RespTimeM", SqlDbType.Int);
        if (Sla.RespTimeM == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.RespTimeM;
        // ResolutionTime Days
        prm = com.Parameters.Add("@ResoTimeD", SqlDbType.Int);
        if (Sla.ResoTimeD == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoTimeD;
        // ResolutionTime Hours
        prm = com.Parameters.Add("@ResoTimeH", SqlDbType.Int);
        if (Sla.ResoTimeH == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoTimeH;
        // ResolutionTime Minutes
        prm = com.Parameters.Add("@ResoTimeM", SqlDbType.Int);
        if (Sla.ResoTimeM == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoTimeM;
        //-----
        prm = com.Parameters.Add("@Irresp_OpHrs", SqlDbType.Bit);
        if (Sla.Irresp_OpHrs == false)
            prm.Value = System.Data.SqlTypes.SqlBoolean.Null;
        else
            prm.Value = Sla.Irresp_OpHrs;
        //-----
        prm = com.Parameters.Add("@RespL1Escal", SqlDbType.Bit);
        prm.Value = Sla.RespL1Escal;
        // ResponseL1EscalTo
        prm = com.Parameters.Add("@RespL1EscalTo", SqlDbType.Int);
        if (Sla.RespL1EscalTo == 0)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = Sla.RespL1EscalTo;
        //-----
        prm = com.Parameters.Add("@RespL1EscalDays", SqlDbType.TinyInt);
        if (Sla.RespL1EscalDays == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.RespL1EscalDays;
        //-----
        prm = com.Parameters.Add("@RespL1EscalHrs", SqlDbType.TinyInt);
        if (Sla.RespL1EscalHrs == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.RespL1EscalHrs;
        //-----
        prm = com.Parameters.Add("@RespL1EscalMins", SqlDbType.TinyInt);
        if (Sla.RespL1EscalMins == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.RespL1EscalMins;
        //-----
        prm = com.Parameters.Add("@ResoL1Escal", SqlDbType.Bit);
        prm.Value = Sla.ResoL1Escal;
        //-----
        prm = com.Parameters.Add("@ResoL1EscalTo", SqlDbType.Int);
        if (Sla.ResoL1EscalTo == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL1EscalTo;
        //-----
        prm = com.Parameters.Add("@ResoL1EscalDays", SqlDbType.TinyInt);
        if (Sla.ResoL1EscalDays == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL1EscalDays;
        //-----
        prm = com.Parameters.Add("@ResoL1EscalHrs", SqlDbType.TinyInt);
        if (Sla.ResoL1EscalHrs == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL1EscalHrs;
        //-----
        prm = com.Parameters.Add("@ResoL1EscalMins", SqlDbType.TinyInt);
        if (Sla.ResoL1EscalMins == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL1EscalMins;
        //-----
        prm = com.Parameters.Add("@ResoL2Escal", SqlDbType.Bit);
        prm.Value = Sla.ResoL2Escal;
        //-----
        prm = com.Parameters.Add("@ResoL2EscalTo", SqlDbType.Int);
        if (Sla.ResoL2EscalTo == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL2EscalTo;
        //-----
        prm = com.Parameters.Add("@ResoL2EscalDays", SqlDbType.TinyInt);
        if (Sla.ResoL2EscalDays == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL2EscalDays;
        //-----
        prm = com.Parameters.Add("@ResoL2EscalHrs", SqlDbType.TinyInt);
        if (Sla.ResoL2EscalHrs == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL2EscalHrs;
        //-----
        prm = com.Parameters.Add("@ResoL2EscalMins", SqlDbType.TinyInt);
        if (Sla.ResoL2EscalMins == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL2EscalMins;
        prm = com.Parameters.Add("@ResoL3Escal", SqlDbType.Bit);
        prm.Value = Sla.ResoL3Escal;
        //-----
        prm = com.Parameters.Add("@ResoL3EscalTo", SqlDbType.Int);
        if (Sla.ResoL3EscalTo == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL3EscalTo;
        //-----
        prm = com.Parameters.Add("@ResoL3EscalDays", SqlDbType.TinyInt);
        if (Sla.ResoL3EscalDays == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL3EscalDays;
        //-----
        prm = com.Parameters.Add("@ResoL3EscalHrs", SqlDbType.TinyInt);
        if (Sla.ResoL3EscalHrs == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL3EscalHrs;
        //-----
        prm = com.Parameters.Add("@ResoL3EscalMins", SqlDbType.TinyInt);
        if (Sla.ResoL3EscalMins == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL3EscalMins;
        //-----
        prm = com.Parameters.Add("@ResoL4Escal", SqlDbType.Bit);
        prm.Value = Sla.ResoL4Escal;
        //-----
        prm = com.Parameters.Add("@ResoL4EscalTo", SqlDbType.Int);
        if (Sla.ResoL4EscalTo == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL4EscalTo;
        //-----
        prm = com.Parameters.Add("@ResoL4EscalDays", SqlDbType.TinyInt);
        if (Sla.ResoL4EscalDays == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL4EscalDays;
        //-----
        prm = com.Parameters.Add("@ResoL4EscalHrs", SqlDbType.TinyInt);
        if (Sla.ResoL4EscalHrs == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL4EscalHrs;
        //-----
        prm = com.Parameters.Add("@ResoL4EscalMins", SqlDbType.TinyInt);
        if (Sla.ResoL4EscalMins == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.ResoL4EscalMins;
        //-----
        prm = com.Parameters.Add("@RunOrder", SqlDbType.TinyInt);
        prm.Value = Sla.RunOrder;
        // CatID
        prm = com.Parameters.Add("@CatID", SqlDbType.Int);
        if (Sla.CatID == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.CatID;
        // DeptID
        prm = com.Parameters.Add("@DeptID", SqlDbType.Int);
        if (Sla.DeptID == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.DeptID;
        // LevelID
        prm = com.Parameters.Add("@LevelID", SqlDbType.Int);
        if (Sla.LevelID == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.LevelID;
        // Priority id
        prm = com.Parameters.Add("@Priority", SqlDbType.Int);
        if (Sla.Priority == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.Priority;
        // UserID
        prm = com.Parameters.Add("@UserID", SqlDbType.Int);
        if (Sla.UserID == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = Sla.UserID;
        // Operator
        prm = com.Parameters.Add("@Operator", SqlDbType.VarChar, 3);
        if (Sla.Operator == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = Sla.Operator;
        //-----
        prm = com.Parameters.Add("@TransBy", SqlDbType.TinyInt);
        prm.Value = Sla.TransBy;
        //-----
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;
        //
        Hashtable ht = new Hashtable();
        con.Open();
        try
        {
            com.ExecuteNonQuery();
            int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
            ht.Add("Result", result);
            if(result==1)
                ht.Add("SlaID", com.Parameters["@SlaID"].Value.ToString());
        }
        finally
        {
            con.Close();
        }
        return ht;
    }
    /// <summary>
    /// To update department status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetSlaStatus(Hashtable htsla)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [SLAMaster] SET [Status]=@status,[UpdatedBy]=@transby,[UpdatedOn]=getdate() WHERE ([SLAName] = @slaname)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@slaname";
        dbParam.Value = htsla["slaname"].ToString();
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = htsla["status"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transby";
        dbParam.Value = htsla["transby"].ToString();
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

    public static string DeleteSLA(string  slaname)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_SLA", con);
        com.CommandType = CommandType.StoredProcedure;
        // Level ID
        com.Parameters.Add("@SLAName", SqlDbType.VarChar,25);
        com.Parameters["@SLAName"].Value = slaname;
        // Success
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        string result = "0";
        if (con.State != ConnectionState.Open)
            con.Open();
        try
        {
            com.ExecuteNonQuery();
            result =(com.Parameters["@Success"].Value.ToString());
        }
        finally
        {
            con.Close();
        }
        return result;
    }
    public static Hashtable RemoveSLA(SlaMaster[] objsla)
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

            for (int i = 0; i < objsla.Length; i++)
            {
                com = new SqlCommand("DELETE_SLA", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@SLAName", SqlDbType.VarChar,25);
                prm.Value = objsla[i].SLAName;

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
public class SlaRulesDB
{
    public SlaRulesDB()
    {

    }
    /// <summary>
    /// add/update SLARules
    /// </summary>
    /// <param name="Sla"></param>
    /// <returns></returns>
    public static int AddUpdateSlaRule(SlaRules[] Slarule)
    {
        string strSuccess = string.Empty;
        bool itemSuccess = false;
        SqlConnection con = new SqlConnection(Constants.conString);
        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        int result = 0;
        //
        for (int i = 0; i < Slarule.Length; i++)
        {
            SqlCommand com = new SqlCommand("ADD_UPDATE_SLARules", con, InvTransaction);
            com.CommandType = CommandType.StoredProcedure;
            //
            SqlParameter prm = com.Parameters.Add("@RuleID", SqlDbType.VarChar, 25);
            prm.Value = Slarule[i].RuleID;            
            //
            prm = com.Parameters.Add("@SLAName", SqlDbType.VarChar, 25);
            prm.Value = Slarule[i].SLAName;
            // 
            prm = com.Parameters.Add("@Crit_Name", SqlDbType.VarChar, 15);
            prm.Value = Slarule[i].Crit_Name;
            //
            prm = com.Parameters.Add("@Crit_Value", SqlDbType.VarChar, 15);
            prm.Value = Slarule[i].Crit_Value;
            //
            prm = com.Parameters.Add("@Crit_Op", SqlDbType.VarChar, 5);
            if (Slarule[i].Crit_Op == string.Empty)
                prm.Value = System.Data.SqlTypes.SqlString.Null;
            else
                prm.Value = Slarule[i].Crit_Op;
            //-----
            prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
            prm.Direction = ParameterDirection.Output;
            com.ExecuteNonQuery();
            strSuccess = com.Parameters["@Success"].Value.ToString();
            if (strSuccess == "1")
            {
                itemSuccess = true;
            }
            else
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
        return result;
    }
}