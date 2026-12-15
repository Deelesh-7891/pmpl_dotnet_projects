using System;
using System;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for SystemAllocationDB
/// </summary>
public class SystemAllocationDB
{
	public SystemAllocationDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public static System.Data.DataSet GetAllocatedSystem(string sysid)
    {
        string connString = Constants.conString;
        string queryString = "";
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT SysAllID,UserID,SystemID,LocID,DeptID,Status FROM SystemAllocation ORDER BY SystemID";
        if (sysid != "")
        {
            queryString = "SELECT SA.SysAllID,SA.UserID,SA.SystemID,SA.LocID,SA.DeptID,SA.AllocDate,SA.Status,L.LocName,DM.DeptName,UM.EmpCode + '('+(UM.empname + ' ' +  (CASE WHEN UM.person1MN is not null then UM.person1MN else ' ' end) + ' ' + (CASE WHEN UM.person1LN is not null then UM.person1LN else ' ' end))+')' as EmpName"
                           + " FROM SystemAllocation SA INNER JOIN LocationMaster L ON SA.LocID=L.LocID"
                           + " INNER JOIN DepartmentMaster DM ON SA.DeptID=DM.DeptID"
                           + " INNER JOIN UserMaster UM ON SA.UserID=UM.UserID AND SA.Status=1 where SystemID ='" + sysid + "'";

        }
        else
        {
            queryString = "SELECT SA.SysAllID,SA.UserID,SA.SystemID,SA.LocID,SA.DeptID,SA.AllocDate,SA.Status,L.LocName,DM.DeptName,UM.EmpCode + '('+(UM.empname + ' ' +  (CASE WHEN UM.person1MN is not null then UM.person1MN else ' ' end) + ' ' + (CASE WHEN UM.person1LN is not null then UM.person1LN else ' ' end))+')' as EmpName"
                           + " FROM SystemAllocation SA INNER JOIN LocationMaster L ON SA.LocID=L.LocID"
                           + " INNER JOIN DepartmentMaster DM ON SA.DeptID=DM.DeptID"
                           + " INNER JOIN UserMaster UM ON SA.UserID=UM.UserID AND SA.Status=1 ORDER BY SystemID";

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
    public static int AddUpdateSystemAllocation(SystemAllocation Sa)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_SYSTEMALLOCATION", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        
        //-----
        prm = com.Parameters.Add("@SysAllID", SqlDbType.Int);
        prm.Value = Sa.SysAllID;
        
        //-----
        prm = com.Parameters.Add("@UserID", SqlDbType.Int);
        prm.Value = Sa.UserID;

        //-----
        prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar,30);
        prm.Value = Sa.SystemID;

        //-----
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = Sa.LocID;

        //-----
        prm = com.Parameters.Add("@DeptID", SqlDbType.Int);
        prm.Value = Sa.DeptID;
        //-----
        prm = com.Parameters.Add("@AllocDate", SqlDbType.DateTime);
        prm.Value = Sa.AllocDate;
        //-----
        prm = com.Parameters.Add("@TransMode", SqlDbType.Char,2);
        prm.Value = Sa.TransMode;


        //-----
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = Sa.TransBy;

        //-----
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
    public static int Status_AssignSystem(SystemAllocation Sys)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("UPDATE_STATUS_SYSALLOCATION", con);
        com.CommandType = CommandType.StoredProcedure;
        // ItemCode
        com.Parameters.Add("@SysAllID", SqlDbType.Int);
        com.Parameters["@SysAllID"].Value = Sys.SysAllID;
        // ItemGroup
        com.Parameters.Add("@SystemID", SqlDbType.VarChar, 20);
        com.Parameters["@SystemID"].Value = Sys.SystemID;
        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = Sys.Status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = Sys.TransBy;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        int result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        con.Close();
        return result;
    }
}
