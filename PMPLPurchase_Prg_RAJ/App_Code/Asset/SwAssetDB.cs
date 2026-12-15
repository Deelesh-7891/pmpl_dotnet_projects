using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Text;

/// <summary>
/// Summary description for SwAssetDB
/// </summary>
public class SwAssetDB
{
    public SwAssetDB()
    {
        //
    }
    /// <summary>
    /// To get software details
    /// </summary>
    /// <param name="prodid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSwAssetData(int prodid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString;

        if (prodid > 0)
            queryString = "SELECT DISTINCT ProdID,ProdName,ProdDesc,Version,SwType,No_License,No_Installation,"
                          + "Status FROM [SwAssetMaster] WHERE ProdID = @ProdID ORDER BY ProdName";
        else
            queryString = "SELECT DISTINCT ProdID,ProdName,ProdDesc,Version,SwType,No_License,No_Installation,"
                         + "Status FROM [SwAssetMaster] ORDER BY ProdName";


        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (prodid > 0)
        {
            dbParam.ParameterName = "@ProdID";
            dbParam.Value = prodid;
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
    /// To get software license details
    /// </summary>
    /// <param name="prodid"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSwLisenceData(int prodId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT S.SwLicID,S.ProdID,S.VendID,V.VendName,S.No_License,Convert(varchar,S.PurchDate,103) AS PurchDate,Convert(varchar,S.ExpDate,103) AS ExpDate,Convert(varchar,S.RenewDate,103) AS RenewDate,(SELECT CASE WHEN IsNull(ExpDate, GetDate())<GetDate() THEN '1' ELSE '0' END) AS Status FROM SwLicenseDetails S INNER JOIN VendorMaster V ON S.VendID=V.VendID ORDER BY S.ExpDate;";
        if (prodId > 0)
        {
            queryString = "SELECT S.SwLicID,S.ProdID,S.VendID,V.VendName,S.No_License,Convert(varchar,S.PurchDate,103) AS PurchDate,Convert(varchar,S.ExpDate,103) AS ExpDate,Convert(varchar,S.RenewDate,103) AS RenewDate,(SELECT CASE WHEN IsNull(ExpDate, GetDate())<GetDate() THEN '1' ELSE '0' END) AS Status FROM SwLicenseDetails S INNER JOIN VendorMaster V ON S.VendID=V.VendID WHERE S.ProdID=@ProdID ORDER BY S.ExpDate";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        if (prodId > 0)
        {
            System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@ProdID";
            dbParam.Value = prodId;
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
    /// To get software and it's license details
    /// </summary>
    /// <param name="prodId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetSwLisenceDetails(int prodId, string sortExpression)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT ProdID,ProdName,ProdDesc,Version,SwType,No_License,No_Installation,RemainLicense,Status FROM [SwAssetMaster] ORDER BY ProdName;";
        queryString += "SELECT S.SwLicID,S.ProdID,S.VendID,V.VendName,S.No_License,Convert(varchar,S.PurchDate,103) AS PurchDate,Convert(varchar,S.ExpDate,103) AS ExpDate,Convert(varchar,S.RenewDate,103) AS RenewDate,(SELECT CASE WHEN IsNull(ExpDate, GetDate())<GetDate() THEN '1' ELSE '0' END) AS IsExpired FROM SwLicenseDetails S INNER JOIN VendorMaster V ON S.VendID=V.VendID ORDER BY " + sortExpression;
        if (prodId > 0)
        {
            queryString = "SELECT DISTINCT ProdID,ProdName,ProdDesc,Version,SwType,ISNULL(No_License,0) as No_License,ISNULL(No_Installation,0) as No_Installation,ISNULL(RemainLicense,0) as RemainLicense,Status FROM [SwAssetMaster] WHERE ProdID=@ProdID;";
            queryString += "SELECT S.SwLicID,S.ProdID,S.VendID,V.VendName,ISNULL(S.No_License,0) as No_License,Convert(varchar,S.PurchDate,103) AS PurchDate,Convert(varchar,S.ExpDate,103) AS ExpDate,Convert(varchar,S.RenewDate,103) AS RenewDate,(SELECT CASE WHEN IsNull(ExpDate, GetDate())<GetDate() THEN '1' ELSE '0' END) AS IsExpired FROM SwLicenseDetails S INNER JOIN VendorMaster V ON S.VendID=V.VendID WHERE S.ProdID=@ProdID ORDER BY " + sortExpression;
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        if (prodId > 0)
        {
            System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@ProdID";
            dbParam.Value = prodId;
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
    /// add/update SwAsset master 
    /// </summary>
    /// <param name="vend"></param>
    /// <returns></returns>
    public static int AddSwAsset(SwAsset swasset, SwLicense swlicense)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("ADD_SWASSET", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;


        //-----
        prm = com.Parameters.Add("@ProdID", SqlDbType.Int);
        prm.Value = swasset.ProdID;

        //-----
        prm = com.Parameters.Add("@ProdName", SqlDbType.NVarChar, 50);
        prm.Value = swasset.ProdName;

        //-----
        prm = com.Parameters.Add("@ProdDesc", SqlDbType.NVarChar, 50);
        if (swasset.ProdDesc == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = swasset.ProdDesc;

        //-----
        prm = com.Parameters.Add("@Version", SqlDbType.NVarChar, 10);
        prm.Value = swasset.Version;

        //-----
        prm = com.Parameters.Add("@SwType", SqlDbType.NVarChar, 10);
        prm.Value = swasset.SwType;

        //-----
        prm = com.Parameters.Add("@No_License", SqlDbType.Int);
        if (swasset.No_License == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = swasset.No_License;

        //-----
        prm = com.Parameters.Add("@No_Installation", SqlDbType.Int);
        if (swasset.No_Installation == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = swasset.No_Installation;


        //-----
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = swasset.TransBy;

        //-----

        //-----
        prm = com.Parameters.Add("@VendID", SqlDbType.Int);
        if (swlicense.VendID ==0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
        prm.Value = swlicense.VendID;

        //-----
        prm = com.Parameters.Add("@PurchDate", SqlDbType.DateTime);
        if (swlicense.PurchDate == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
        else
        prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.PurchDate);


        //-----
        prm = com.Parameters.Add("@ExpDate", SqlDbType.DateTime);
        if (swlicense.ExpDate == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
        else
            prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.ExpDate);

        //-----
        prm = com.Parameters.Add("@RenewDate", SqlDbType.DateTime);
        if (swlicense.RenewDate == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
        else
            prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.RenewDate);

        //-----
        prm = com.Parameters.Add("@POAttachID", SqlDbType.NVarChar);
        if (swlicense.POAttachID == 0)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = swlicense.POAttachID;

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
    public static int UpdateSwAsset(SwAsset swasset)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("UPDATE_SWASSEST", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;


        //-----
        prm = com.Parameters.Add("@ProdID", SqlDbType.Int);
        prm.Value = swasset.ProdID;

        //-----
        prm = com.Parameters.Add("@ProdName", SqlDbType.NVarChar, 50);
        prm.Value = swasset.ProdName;

        //-----
        prm = com.Parameters.Add("@ProdDesc", SqlDbType.NVarChar, 50);
        if (swasset.ProdDesc == string.Empty)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = swasset.ProdDesc;

        //-----
        prm = com.Parameters.Add("@Version", SqlDbType.NVarChar, 10);
        prm.Value = swasset.Version;

        //-----
        prm = com.Parameters.Add("@SwType", SqlDbType.NVarChar, 10);
        prm.Value = swasset.SwType;

        //-----
        prm = com.Parameters.Add("@No_License", SqlDbType.Int);
        if (swasset.No_License == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = swasset.No_License;

        //-----
        prm = com.Parameters.Add("@No_Installation", SqlDbType.Int);
        if (swasset.No_Installation == 0)
            prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        else
            prm.Value = swasset.No_Installation;


        //-----
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = swasset.TransBy;

        //-----

        ////-----
        //prm = com.Parameters.Add("@VendID", SqlDbType.Int);
        //prm.Value = swlicense.VendID;

        ////-----
        //prm = com.Parameters.Add("@PurchDate", SqlDbType.DateTime);
        //prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.PurchDate);


        ////-----
        //prm = com.Parameters.Add("@ExpDate", SqlDbType.DateTime);
        //if (swlicense.ExpDate == null)
        //    prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
        //else
        //    prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.ExpDate);

        ////-----
        //prm = com.Parameters.Add("@RenewDate", SqlDbType.DateTime);
        //if (swlicense.RenewDate == null)
        //    prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
        //else
        //    prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.RenewDate);

        ////-----
        //prm = com.Parameters.Add("@POAttachID", SqlDbType.Int);
        //if (swlicense.POAttachID == 0)
        //    prm.Value = System.Data.SqlDbType.Int;
        //else
        //    prm.Value = swlicense.POAttachID;

        ////-----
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
    public static int RenewSwAsset(SwLicense swlicense)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("Renew_SWLicense", con);
        com.CommandType = CommandType.StoredProcedure;
        SqlParameter prm;


        ////-----
        //prm = com.Parameters.Add("@ProdID", SqlDbType.Int);
        //prm.Value = swasset.ProdID;

        ////-----
        //prm = com.Parameters.Add("@ProdName", SqlDbType.NVarChar, 50);
        //prm.Value = swasset.ProdName;

        ////-----
        //prm = com.Parameters.Add("@ProdDesc", SqlDbType.NVarChar, 50);
        //if (swasset.ProdDesc == string.Empty)
        //    prm.Value = System.Data.SqlTypes.SqlString.Null;
        //else
        //    prm.Value = swasset.ProdDesc;

        ////-----
        //prm = com.Parameters.Add("@Version", SqlDbType.NVarChar, 10);
        //prm.Value = swasset.Version;

        ////-----
        //prm = com.Parameters.Add("@SwType", SqlDbType.NVarChar, 10);
        //prm.Value = swasset.SwType;

        ////-----
        //prm = com.Parameters.Add("@No_License", SqlDbType.Int);
        //if (swasset.No_License == 0)
        //    prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        //else
        //    prm.Value = swasset.No_License;

        ////-----
        //prm = com.Parameters.Add("@No_Installation", SqlDbType.Int);
        //if (swasset.No_Installation == 0)
        //    prm.Value = System.Data.SqlTypes.SqlInt32.Null;
        //else
        //    prm.Value = swasset.No_Installation;


        ////-----
        //prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        //prm.Value = swasset.TransBy;

        //-----
        prm = com.Parameters.Add("@SwLicID", SqlDbType.Int);
        prm.Value = swlicense.SwLicID;
        //-----
        prm = com.Parameters.Add("@ProdID", SqlDbType.Int);
        prm.Value = swlicense.ProdID;

        //-----
        prm = com.Parameters.Add("@VendID", SqlDbType.Int);
        prm.Value = swlicense.VendID;

        //-----
        prm = com.Parameters.Add("@PurchDate", SqlDbType.DateTime);
        prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.PurchDate);
        //-----
        prm = com.Parameters.Add("@No_License", SqlDbType.Int);
        prm.Value = swlicense.No_License;

        //-----
        prm = com.Parameters.Add("@ExpDate", SqlDbType.DateTime);
        if (swlicense.ExpDate == null)
            prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
        else
            prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.ExpDate);

        //-----
        prm = com.Parameters.Add("@RenewDate", SqlDbType.DateTime);
        if (swlicense.RenewDate == null)
            prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
        else
            prm.Value = Cls_ValidateDate.Validate_DateConCat(swlicense.RenewDate);

        //-----
        prm = com.Parameters.Add("@POAttachID", SqlDbType.NVarChar);
        if (swlicense.POAttachID == 0)
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        else
            prm.Value = swlicense.POAttachID;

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
    public static int Status_SWAsset(SwAsset SW)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("UPDATE_STATUS_SWAsset", con);
        com.CommandType = CommandType.StoredProcedure;
        // ID
        com.Parameters.Add("@ProdID", SqlDbType.Int);
        com.Parameters["@ProdID"].Value = SW.ProdID;

        // Status
        com.Parameters.Add("@Status", SqlDbType.Int);
        com.Parameters["@Status"].Value = SW.Status;
        // TrancBy
        com.Parameters.Add("@TransBy", SqlDbType.Int);
        com.Parameters["@TransBy"].Value = SW.TransBy;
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

    public static DataSet GetSoftwareReportData(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "select sa.prodid,sa.prodname,sa.version,sa.swtype,Convert(varchar,sl.PurchDate,103) as PurchDate,sl.vendid,vm.vendname, case sa.Status when 1 then 'Active' else 'In Active' end as Status"
                        + " from swassetmaster as sa "
                        + " left join swlicensedetails as sl on sa.prodid=sl.prodid "
                        + " left join vendormaster as vm on vm.vendid=sl.vendid  where (1=1) ";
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
}