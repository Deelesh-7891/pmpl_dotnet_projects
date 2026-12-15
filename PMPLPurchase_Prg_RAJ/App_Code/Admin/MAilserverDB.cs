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

/// <summary>
/// Summary description for MAilserverDB
/// </summary>
public class MAilserverDB
{
	public MAilserverDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// add mailserver address
    /// </summary>
    /// <param name="MS"></param>
    /// <returns></returns>
    public static DataSet AddUpdateMailserver(Mailserver MS)
    {
        DataSet dtData = new DataSet();
        
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("SMTP_MAIL", con);
        com.CommandType = CommandType.StoredProcedure;
        // SMTPID
        SqlParameter prm = com.Parameters.Add("@SMTPID", SqlDbType.Int);
        prm.Value = MS.SMTPID;
        // SMTPMailServer IP ADDRESS
        prm = com.Parameters.Add("@SMTPMailServer", SqlDbType.VarChar, 15);
        prm.Value = MS.SMTPMailServer;
        // SMTPUserName
        prm = com.Parameters.Add("@SMTPUserName", SqlDbType.VarChar, 50);
        prm.Value = MS.SMTPUserName;
        // SMTPPassword
        prm = com.Parameters.Add("@SMTPPassword", SqlDbType.VarChar,25);
        prm.Value = MS.SMTPPassword;
        // EmailTo
        prm = com.Parameters.Add("@EmailTo", SqlDbType.VarChar, 60);
        prm.Value = MS.EmailTo;
        // ErrorEmailFrom
        prm = com.Parameters.Add("@ErrorEmailFrom", SqlDbType.VarChar, 60);
        prm.Value = MS.ErrorEmailFrom;
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.TinyInt);
        prm.Direction = ParameterDirection.Output;

        if (con.State != ConnectionState.Open)
            con.Open();
        SqlDataAdapter sda = new SqlDataAdapter(com);
        sda.Fill(dtData);
        con.Close();
        return dtData;

        //int result = 0;
        //con.Open();
        //try
        //{
        //    com.ExecuteNonQuery();
        //    result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        //}
        //finally
        //{
        //    con.Close();
        //}
        //return result;
    }
    /// <summary>
    ///  TO GET DATASET
    /// </summary>
    /// <returns></returns>
    public DataTable GetDataTable()
    {
        DataTable dtData = new DataTable();
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("SMTP_MAIL", con);
        com = new SqlCommand("SMTP_MAIL", con);
        com.CommandType = CommandType.StoredProcedure;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;

        if (con.State != ConnectionState.Open)
            con.Open();
        SqlDataAdapter sda = new SqlDataAdapter(com);
        sda.Fill(dtData);
        con.Close();
        return dtData;
    }
    public static System.Data.DataSet GetSMTPMAILData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT * FROM MailServer;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
}
