using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for DepartmentDB
/// </summary>
public class DepartmentDB
{
	public DepartmentDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Department data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetDepartmentData()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
                
        //string queryString = "select DP.deptid,DP.deptname,DP.DeptDesc,DP.locid,DP.plantid,DP.Status,LC.locname,P.plantname from [departmentmaster] DP"
        //                    + " left outer join [locationmaster] LC on DP.locid = LC.locid"
        //                    + " left outer join [plantmaster] P on DP.plantid = P.plantid order by DP.deptname";

        string queryString = "SELECT Deptid,Deptname,deptdesc,Status FROM [departmentmaster] ORDER BY Deptname";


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
    /// To retireve plant data by department id
    /// </summary>
    /// <param name="deptid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetDepartmentData(int deptid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (deptid > 0)
            queryString = "SELECT Deptid,Deptname,deptdesc,Status FROM [departmentmaster] WHERE (Deptid=@deptid) ORDER BY Deptname";
        else
            queryString = "SELECT Deptid,Deptname,deptdesc,Status FROM [departmentmaster] ORDER BY Deptname";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (deptid > 0)
        {
            dbParam.ParameterName = "@deptid";
            dbParam.Value = deptid;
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
    /// add/update plant master 
    /// </summary>
    /// <param name="pl"></param>
    /// <returns></returns>
    public static int AddUpdateDepartment(Department Dpmt)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_UPDATE_DEPARTMENT", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;
        // Department ID
        prm = com.Parameters.Add("@DeptID", SqlDbType.Int);
        prm.Value = Dpmt.DeptID;

        // Department Name
        prm = com.Parameters.Add("@DeptName", SqlDbType.VarChar, 50);
        if (Dpmt.DeptName == string.Empty)
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }
        else
        {
            prm.Value = Dpmt.DeptName;
        }

        // Department Desc
        prm = com.Parameters.Add("@DeptDesc", SqlDbType.VarChar, 100);
        prm.Value = Dpmt.DeptDesc;

        //-----
        //prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        //if (Dpmt.LocID == 0)
        //    prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        //else
        //    prm.Value = Dpmt.LocID;

        ////-----
        //prm = com.Parameters.Add("@PlantID", SqlDbType.Int);
        //if (Dpmt.PlantID == 0)
        //    prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        //else
        //    prm.Value = Dpmt.PlantID;

        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = Dpmt.TransBy;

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
    /// To update department status
    /// </summary>
    /// <param name="htUser"></param>
    /// <returns></returns>
    public static int SetDepartmentStatus(Hashtable htUser)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE [DepartmentMaster] SET [Status]=@status,[UpdatedBy]=@transby,[UpdatedOn]=getdate() WHERE ([DeptID] = @deptId)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        // department Id
        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@deptId";
        dbParam.Value = htUser["deptId"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // status
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@status";
        dbParam.Value = htUser["status"].ToString();
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);
        // transby
        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transby";
        dbParam.Value = htUser["transby"].ToString();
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

    public static Hashtable RemoveDepartment(Department[] objDept)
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

            for (int i = 0; i < objDept.Length; i++)
            {
                com = new SqlCommand("DELETE_DEPARTMENT", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@DeptID", SqlDbType.Int);
                prm.Value = objDept[i].DeptID;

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
        return ht;
    }

    public static int DeleteDepartment(int deptid)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("DELETE_DEPARTMENT", con);
        com.CommandType = CommandType.StoredProcedure;
        // Plant ID
        com.Parameters.Add("@DeptID", SqlDbType.Int);
        com.Parameters["@DeptID"].Value = deptid;
        //
        com.Parameters.Add("@Success", SqlDbType.Int);
        com.Parameters["@Success"].Direction = ParameterDirection.Output;
        int result = 0;
        if (con.State != ConnectionState.Open)
            con.Open();
        com.ExecuteNonQuery();
        try
        {
            result = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        }
        finally
        {
            con.Close();
        }
        return result;
    }
}
