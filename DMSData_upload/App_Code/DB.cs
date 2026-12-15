using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Data.SqlClient;

/// <summary>
/// Summary description for DB
/// </summary>
public class DB
{
    SqlConnection con;
    SqlCommand cmd;
    SqlDataAdapter adp;
    string str = "";
    SqlDataReader dr;

    public DB()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public string GetConnectionString()
    {
        //string str = ConfigurationManager.ConnectionStrings["cis1"].ConnectionString;
        string str = "Data Source=192.168.2.222;initial catalog=PMPL_AMSDB;User Id = sa;Password = #Jiya%Kaise^Jaaye@you!Bin;";
        return str;
    }

    public string GetConnectionString_222()
    {
        //string str = ConfigurationManager.ConnectionStrings["cis2"].ConnectionString;
        string str = "Data Source=192.168.2.222;initial catalog=msil_DB;User Id = sa;Password = #Jiya%Kaise^Jaaye@you!Bin;";
        return str;
    }

    public string GetConnectionStringTest()
    {
        //string str = ConfigurationManager.ConnectionStrings["cis"].ConnectionString;
        string str = "Data Source=192.168.2.222;initial catalog=PMPL_AMSDB;User Id = sa;Password = #Jiya%Kaise^Jaaye@you!Bin;";
        return str;
    }

    public string GetConnectionStringmsil_db()
    {
        //string str = ConfigurationManager.ConnectionStrings["cis3"].ConnectionString;
        string str = "Data Source=192.168.2.222;initial catalog=Tata_db_PMLP;User Id = sa;Password = #Jiya%Kaise^Jaaye@you!Bin;";
        return str;
    }

    public string GetConnectionStringEway()
    {
        //string str = ConfigurationManager.ConnectionStrings["cis5"].ConnectionString;
        string str = "Data Source=192.168.2.247;initial catalog=EwayBill_DB;User Id = sa;Password = #Jiya%Kaise^Jaaye@hUM!Tum@143143;";
        return str;
    }
    public bool Exist(string sql)
    {
        bool flag;
        con = new SqlConnection(GetConnectionString());
        con.Open();
        cmd = new SqlCommand(sql, con);
        adp = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adp.Fill(ds);
        con.Close();

        if (ds.Tables[0].Rows.Count > 0)
            flag = true;
        else
            flag = false;
        return flag;
    }

    public bool ExistTest(string sql)
    {
        bool flag;
        con = new SqlConnection(GetConnectionStringTest());
        con.Open();
        cmd = new SqlCommand(sql, con);
        adp = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adp.Fill(ds);
        con.Close();

        if (ds.Tables[0].Rows.Count > 0)
            flag = true;
        else
            flag = false;
        return flag;
    }


    public int ExecuteData(string sql)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        cmd = new SqlCommand(sql, con);
        int res = cmd.ExecuteNonQuery();
        con.Close();
        return res;
    }

    public int ExecuteData_222(string sql)
    {
        con = new SqlConnection(GetConnectionString_222());
        con.Open();
        cmd = new SqlCommand(sql, con);
        int res = cmd.ExecuteNonQuery();
        con.Close();
        return res;
    }

    public int ExecuteDataMSIL(string sql)
    {
        con = new SqlConnection(GetConnectionStringmsil_db());
        con.Open();
        cmd = new SqlCommand(sql, con);
        int res = cmd.ExecuteNonQuery();
        con.Close();
        return res;
    }

    public int ExecuteDataEway(string sql)
    {
        con = new SqlConnection(GetConnectionStringEway());
        con.Open();
        cmd = new SqlCommand(sql, con);
        int res = cmd.ExecuteNonQuery();
        con.Close();
        return res;
    }

    public int ExecuteDataTest(string sql)
    {
        con = new SqlConnection(GetConnectionStringTest());
        con.Open();
        cmd = new SqlCommand(sql, con);
        int res = cmd.ExecuteNonQuery();
        con.Close();
        return res;
    }

    public SqlDataReader getDataReader(string commandString)
    {
        this.str = System.Configuration.ConfigurationManager.ConnectionStrings["cis1"].ToString();
        this.con = new SqlConnection(str);
        cmd.CommandText = commandString;
        cmd.Connection = con;
        if (con.State == ConnectionState.Closed)
        con.Open();
        dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
        return dr;
    }

    public SqlDataReader getDataReaderTest(string commandString)
    {
        this.str = System.Configuration.ConfigurationManager.ConnectionStrings["cis"].ToString();
        this.con = new SqlConnection(str);
        cmd.CommandText = commandString;
        cmd.Connection = con;
        if (con.State == ConnectionState.Closed)
            con.Open();
        dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
        return dr;
    }

    public int ExecuteData(SqlCommand sqlCommand)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        sqlCommand.Connection = con;
        int res = sqlCommand.ExecuteNonQuery();
        con.Close();
        return res;
    }

    public DataSet GetData(string sql)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        cmd = new SqlCommand(sql, con);
        adp = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adp.Fill(ds);
        con.Close();
        return ds;
    }

    public DataSet GetData_222(string sql)
    {
        con = new SqlConnection(GetConnectionString_222());
        con.Open();
        cmd = new SqlCommand(sql, con);
        adp = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adp.Fill(ds);
        con.Close();
        return ds;
    }

    public DataSet GetDataTest(string sql)
    {
        con = new SqlConnection(GetConnectionStringTest());
        con.Open();
        cmd = new SqlCommand(sql, con);
        adp = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adp.Fill(ds);
        con.Close();
        return ds;
    }

    
    public DataSet GetDataset(string Sp, string param1, string value1)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        SqlDataAdapter ad = new SqlDataAdapter();
        ad.SelectCommand = new SqlCommand();
        ad.SelectCommand.CommandText = Sp;
        ad.SelectCommand.CommandType = CommandType.StoredProcedure;
        ad.SelectCommand.Connection = con;
        ad.SelectCommand.Parameters.Add(param1, value1);
        DataSet ds = new DataSet();
        ad.Fill(ds);
        con.Close();
        return ds;

    }
    public DataSet GetDataset(string Sp, string param1, Int64 value1)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        SqlDataAdapter ad = new SqlDataAdapter();
        ad.SelectCommand = new SqlCommand();
        ad.SelectCommand.CommandText = Sp;
        ad.SelectCommand.CommandType = CommandType.StoredProcedure;
        ad.SelectCommand.Connection = con;
        ad.SelectCommand.Parameters.Add(param1, value1);
        DataSet ds = new DataSet();
        ad.Fill(ds);
        con.Close();
        return ds;

    }
    public DataSet GetDataset(string Sp, string param1, string value1, string param2, string value2)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        SqlDataAdapter ad = new SqlDataAdapter();
        ad.SelectCommand = new SqlCommand();
        ad.SelectCommand.CommandText = Sp;
        ad.SelectCommand.CommandType = CommandType.StoredProcedure;
        ad.SelectCommand.Connection = con;
        ad.SelectCommand.Parameters.Add(param1, value1);
        ad.SelectCommand.Parameters.Add(param2, value2);
        DataSet ds = new DataSet();
        ad.Fill(ds);
        con.Close();
        return ds;

    }
    public DataSet GetDataset(string Sp, string param1, string value1, string param2, string value2, string param3, string value3, string param4, string value4)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        SqlDataAdapter ad = new SqlDataAdapter();
        ad.SelectCommand = new SqlCommand();
        ad.SelectCommand.CommandText = Sp;
        ad.SelectCommand.CommandType = CommandType.StoredProcedure;
        ad.SelectCommand.Connection = con;
        ad.SelectCommand.Parameters.Add(param1, value1);
        ad.SelectCommand.Parameters.Add(param2, value2);
        ad.SelectCommand.Parameters.Add(param3, value3);
        ad.SelectCommand.Parameters.Add(param4, value4);
        DataSet ds = new DataSet();
        ad.Fill(ds);
        con.Close();
        return ds;

    }
    public DataSet GetDataset(string Sp, string param1, string value1, string param2, string value2, string param3, string value3, string param4, string value4, string param5, string value5, string param6, string value6)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        SqlDataAdapter ad = new SqlDataAdapter();
        ad.SelectCommand = new SqlCommand();
        ad.SelectCommand.CommandText = Sp;
        ad.SelectCommand.CommandType = CommandType.StoredProcedure;
        ad.SelectCommand.Connection = con;
        ad.SelectCommand.Parameters.Add(param1, value1);
        ad.SelectCommand.Parameters.Add(param2, value2);
        ad.SelectCommand.Parameters.Add(param3, value3);
        ad.SelectCommand.Parameters.Add(param4, value4);
        ad.SelectCommand.Parameters.Add(param5, value5);
        ad.SelectCommand.Parameters.Add(param6, value6);
        DataSet ds = new DataSet();
        ad.Fill(ds);
        con.Close();
        return ds;

    }
    public DataTable GetDataTable(string sql)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        cmd = new SqlCommand(sql, con);
        adp = new SqlDataAdapter(cmd);
        DataTable ds = new DataTable();
        adp.Fill(ds);
        con.Close();
        return ds;
    }
    public string ExecuteScalar(string sql)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        cmd = new SqlCommand(sql, con);
        //string[] str = new string[10];
        string str = Convert.ToString(cmd.ExecuteScalar());
        con.Close();
        return str;
    }
    public SqlDataReader datareader(string sql)
    {
        con = new SqlConnection(GetConnectionString());
        con.Open();
        cmd = new SqlCommand(sql, con);
        SqlDataReader sd = cmd.ExecuteReader();
        //string[] sd1=new string[10];
        //sd1 = Convert.(sd);

        //string[] str = new string[10];
        // string str = Convert.ToString(cmd.ExecuteScalar());
        // con.Close();
        return sd;
    }
    private static int DBNullCheckI(object p)
    {
        throw new NotImplementedException();
    }
}

