using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Text;

/// <summary>
/// Summary description for NewSystemDB
/// </summary>
public class NewSystemDB
{
	public NewSystemDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public static System.Data.DataSet GetConfigDetail(int uid,string roleid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT I.ItemCode,I.ItemName,I.ItemGroup,IG.ItemGrpName,I.Status FROM [ItemMaster] I INNER JOIN ItemGroupMaster IG ON I.ItemGroup=IG.ItemGrpCode WHERE I.Status=1 ORDER BY I.ItemName;";
        string queryString = "select  EmpName,SA.SystemID,SC.SystemName,SC.SystemType,SC.SystemConfig,ST.TypeDesc from SystemAllocation SA "
                            + " INNER JOIN SysCreateHeader SC ON SA.SystemID=SC.SystemID"
                            + " INNER JOIN SystemTypeMaster ST ON ST.TypeID=SC.SystemType      Inner join usermaster On usermaster.UserID=SA.UserID";

        if (!roleid.Equals("ADM"))
        {
            if (uid > 0)
            {
                queryString += " and SA.UserID=@uid and SA.Status=1";
            }
        }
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
    public static System.Data.DataSet GetConfigDetail(int uid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT I.ItemCode,I.ItemName,I.ItemGroup,IG.ItemGrpName,I.Status FROM [ItemMaster] I INNER JOIN ItemGroupMaster IG ON I.ItemGroup=IG.ItemGrpCode WHERE I.Status=1 ORDER BY I.ItemName;";
        string queryString = "select SA.SystemID,SC.SystemName,SC.SystemType,SC.SystemConfig,ST.TypeDesc from SystemAllocation SA "
                            + " INNER JOIN SysCreateHeader SC ON SA.SystemID=SC.SystemID"
                            + " INNER JOIN SystemTypeMaster ST ON ST.TypeID=SC.SystemType";
        if (uid > 0)
        {
            queryString += " and SA.UserID=@uid and SA.Status=1";
        }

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
    public static System.Data.DataSet GetSystemList()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT DISTINCT SC.SystemID, SC.SystemName, SC.SystemType,ST.TypeDesc,SC.SystemStatus,"
                            + " SC.LocID,LC.LocName,SC.StoreID,SR.Storename"
                            + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID"
                            + " INNER JOIN LocationMaster LC ON SC.LocID=LC.LocID"
                            + " INNER JOIN StoreMaster SR ON SC.StoreID=SR.StoreID  WHERE SystemStatus=1";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetSystemList(int lcid,int stid, string sysid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);

        string queryString = "SELECT DISTINCT SC.SystemID, SC.SystemName, SC.SystemType,ST.TypeDesc,SC.SystemStatus,"
                            + " SC.LocID,LC.LocName,SC.StoreID,SR.Storename"
                            + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID"
                            + " INNER JOIN LocationMaster LC ON SC.LocID=LC.LocID"
                            + " INNER JOIN StoreMaster SR ON SC.StoreID=SR.StoreID  WHERE SystemStatus=1";

        if (lcid > 0)
        {
            queryString += " and SC.LocID=@lcid";
        }
        if (stid > 0)
        {
            queryString += " and SC.StoreID=@stid";
        }
        if (sysid !="")
        {
            queryString += " and SC.SystemID=@sysid";
        }


        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam;

        if (lcid != 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lcid";
            dbParam.Value = lcid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }
        if (stid != 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@stid";
            dbParam.Value = stid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        if (sysid != "")
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@sysid";
            dbParam.Value = sysid;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }


        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static DataSet GetSystemReportData(StringBuilder sbCond, int rtype)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT DISTINCT *, UM.EmpName + ' ' + (CASE WHEN UM.person1MN IS NOT NULL THEN UM.person1MN ELSE ' ' END) + ' ' + (CASE WHEN UM.person1LN IS NOT NULL THEN UM.person1LN ELSE ' ' END) AS FullName FROM SysCreateHeader AS SC INNER JOIN SystemTypeMaster AS ST ON SC.SystemType = ST.TypeID INNER JOIN LocationMaster AS LC ON SC.LocID = LC.LocID INNER JOIN StoreMaster AS SR ON SC.StoreID = SR.StoreID left outer JOIN SystemAllocation SA ON SC.SystemID = SA.SystemID AND LC.LocID = SA.LocID left outer JOIN UserMaster UM ON LC.LocID = UM.LocID AND SA.UserID = UM.UserID left outer JOIN DepartmentMaster DM ON SA.DeptID = DM.DeptID AND UM.DeptID = DM.DeptID WHERE (1=1)";
        string queryString = string.Empty;
        if (rtype == 0)
        {
            queryString = "select '1' as Srno,SH.systemid,ST.TypeDesc,(SC1.systemid + '-'+SC1.mfrserialnum) as Identification,SC1.ItemName,"
                       + "SC1.SerialNum,SC1.ModelNo,SC1.MakeType as 'ProductNo',LM.LocName,SM.StoreName, UM.EmpName + ' ' + (CASE WHEN UM.person1MN IS NOT NULL THEN UM.person1MN ELSE ' ' END) + ' ' + (CASE WHEN UM.person1LN IS NOT NULL THEN UM.person1LN ELSE ' ' END) AS FullName,DM.DeptName,SH.SystemConfig"
                       + " from syscreateheader SH inner join syscreateline1 SC1 on SH.systemid=SC1.systemid "
                       + " inner join systemtypemaster ST on SH.SystemType=ST.TypeID"
                       + " inner join LocationMaster LM on LM.Locid=SH.locid"
                       + " inner join StoreMaster SM on SM.storeid=SH.storeid"
                       + " left outer join systemallocation SA on SC1.systemid=SA.systemid and LM.locid=SA.locid"
                       + " left outer JOIN UserMaster UM ON LM.LocID = UM.LocID AND SA.UserID = UM.UserID "
                       + " left outer JOIN DepartmentMaster DM ON SA.DeptID = DM.DeptID AND UM.DeptID = DM.DeptID "
                       + " where SH.SystemStatus=1 and SC1.ItemStatus='LIVE'";
        }
        else if (rtype == 1)
        {
            queryString = "select '1' as Srno,SH.systemid,ST.TypeDesc,(SC1.systemid + '-'+SC1.mfrserialnum) as Identification,SC1.ItemName,"
                        + " SC1.SerialNum,SC1.ModelNo,SC1.MakeType as 'ProductNo',LM.LocName,SM.StoreName,SH.SystemConfig,  '0' as DeptName, '0' as FullName "
                        + " from syscreateheader SH inner join syscreateline1 SC1 on SH.systemid=SC1.systemid "
                        + "  inner join systemtypemaster ST on SH.SystemType=ST.TypeID "
                        + "  inner join LocationMaster LM on LM.Locid=SH.locid "
                        + "  inner join StoreMaster SM on SM.storeid=SH.storeid "
                        + " where SH.SystemStatus=1 and SC1.ItemStatus='LIVE'and SH.IsUsed=0 ";

        }



                   //+ " order by SH.systemid";
        if (sbCond.ToString() != string.Empty)
            queryString += " " + sbCond.ToString() + " ";
        queryString += " order by SH.systemid,SC1.mfrserialnum";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetHardwareDetails(int lcid, int storeid)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT I.ItemCode,I.ItemName,I.ItemGroup,IG.ItemGrpName,I.Status FROM [ItemMaster] I INNER JOIN ItemGroupMaster IG ON I.ItemGroup=IG.ItemGrpCode WHERE I.Status=1 ORDER BY I.ItemName;";
        string queryString = "SELECT I.ItemCode,I.ItemName,I.ItemGroup,case I.ManageBySerNo when 1 then 'yes' else 'no' end as ManageBySerNo ,"
                            + " I.Quantity as AvailQty,I.Status,I.locid,I.storeid,INS.SerialNum, "
                            + " INS.MfrSerialNum,Convert(varchar,INS.MfrDate,103) as MfrDate,Convert(varchar,INS.ExpireDate,103) as ExpireDate,Convert(varchar,INS.MfrWarantyStartDt,103) as MfrWarantyStartDt,"
                            + " Convert(varchar,INS.MfrWarantyEndDt,103) as MfrWarantyEndDt,INS.Manufacturer,INS.MakeType,Convert(varchar,INS.PurchaseDate,103) as PurchaseDate,INS.InvoiceNo,Convert(varchar,INS.Invoicedate,103) as Invoicedate,INS.Remarks,INS.ModelNo,INS.ConfigDetail "
                            + " FROM [Inventory] I INNER JOIN InventorySerial INS on I.InventoryNo=INS.inventoryno WHERE I.Status=1";
        if (lcid > 0)
        {
            queryString += " and I.LocID=@lcid";
        }
        if (storeid > 0)
        {
            queryString += " and I.StoreID=@storeid";
        }
        queryString += " and I.Quantity>0 AND (INS.SerialCheck =0 OR INS.SerialCheck is null) ORDER BY I.ItemName";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam; 

        if (lcid != 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lcid";
            dbParam.Value = lcid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }
        if (storeid != 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@storeid";
            dbParam.Value = storeid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }


        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    public static System.Data.DataSet GetSoftwareDetails()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT ProdID,ProdName,ProdDesc,Version,SwType,No_License,No_Installation FROM [SwAssetMaster] WHERE Status=1 ORDER BY ProdName";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetEditSystemDetail(string SysID,int lc,int st)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;
        if (SysID != string.Empty)
        {
            queryString = "SELECT SC.SystemID, SC.SystemName, SC.SystemType, SC.LocID,SC.StoreID"
                        + " FROM dbo.SysCreateHeader SC  WHERE SC.SystemID=@SysID ";//and SC.LocID=@lc and SC.StoreID=@st)";
        }
        if (lc > 0)
        {
            queryString += " and SC.LocID=@lc";
        }
        if (st > 0)
        {
            queryString += " and SC.StoreID=@st";
        }

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDataParameter dbParam;

        if (SysID != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@SysID";
            dbParam.Value = SysID;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }
        if (lc > 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lc";
            dbParam.Value = lc;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }
        if (st > 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@st";
            dbParam.Value = st;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;

    }

    public static System.Data.DataSet GetItemwiseDetails(string itcode,int lcid,int stid,string srno)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;

        if (itcode != string.Empty)
        {
            queryString = "SELECT I.ItemCode,I.ItemName,I.ItemGroup,case I.ManageBySerNo when 1 then 'yes' else 'no' end as ManageBySerNo, I.locid,I.storeid,INS.SerialNum,"
                    + " INS.MfrSerialNum,Convert(varchar,INS.MfrDate,103) as MfrDate,Convert(varchar,INS.ExpireDate,103) as ExpireDate,Convert(varchar,INS.MfrWarantyStartDt,103) as MfrWarantyStartDt,"
                    + " Convert(varchar,INS.MfrWarantyEndDt,103) as MfrWarantyEndDt,INS.Manufacturer,INS.MakeType,Convert(varchar,INS.PurchaseDate,103) as PurchaseDate,INS.InvoiceNo,Convert(varchar,INS.Invoicedate,103) as Invoicedate,INS.Remarks"
                    + " FROM [Inventory] I INNER JOIN InventorySerial INS on I.InventoryNo=INS.inventoryno WHERE I.Status=1 and I.ItemCode=@itcode";

            if (lcid >0)
            {
                queryString += " and I.LocID=@lcid";
            }
            if (stid>0)
            {
                queryString += " and I.StoreID=@stid";
            }
            if (srno != string.Empty)
            {
                queryString += " and INS.SerialNum=@srno";
            }
            
        }
        

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;
        System.Data.IDataParameter dbParam;
                
        if (itcode != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@itcode";
            dbParam.Value = itcode;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }
        if (srno != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@srno";
            dbParam.Value = srno;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);
        }
        if (lcid>0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lcid";
            dbParam.Value = lcid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }
        if (stid > 0)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@stid";
            dbParam.Value = stid;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);
        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
       
    }

    public static System.Data.DataSet GetSystemDetail(string SysID, int lc, int st)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;

        if (SysID != string.Empty)
        {
            queryString = "SELECT SC.SystemID, SC.SystemName,SC.SystemConfig,SC.RAM,SC.Processor,SC.HardDisk,SC.SystemType, SC.LocID,SC.StoreID"
                        + " FROM dbo.SysCreateHeader SC  WHERE (SC.SystemID=@SysID and SC.LocID=@lc and SC.StoreID=@st);";
            queryString += " SELECT H.SysHwID,H.SystemID,H.ItemCode,H.ItemName,H.Quantity as UsedQuantity,I.Quantity as AvailQty,H.ItemGroup,H.StoreID,H.StoreTo,case H.ManageSerialStatus when 1 then 'yes' else 'no' end as ManageBySerNo,H.SerialNum,H.MfrSerialNum,Convert(varchar,H.MfrDate,103) AS MfrDate,Convert(varchar,H.ExpireDate,103) AS ExpireDate,Convert(varchar,H.MfrWarantyStartDt,103) AS MfrWarantyStartDt,Convert(varchar,H.MfrWarantyEndDt,103) AS MfrWarantyEndDt,H.Manufacturer,H.MakeType,Convert(varchar,H.PrurchaseDate,103) AS PurchaseDate,H.InvNo as InvoiceNo,Convert(varchar,H.invdate,103) AS Invoicedate,H.remarks as Remarks,H.ModelNo,H.ConfigDetail  FROM SysCreateLine1 H INNER JOIN StoreMaster S ON H.StoreID=S.StoreID INNER JOIN Inventory I ON H.ItemCode=I.ItemCode WHERE (H.SystemID=@SysID and I.StoreID=@st and I.LocID=@lc and H.ItemStatus='LIVE');";
            queryString += " SELECT SysSwID,SystemID,ProdID,ProdName,Version,SwType FROM [SysCreateLine2] WHERE SystemID=@SysID ORDER BY ProdName";
            queryString += " SELECT UserID,AllocDate,ReleaseDate FROM [SystemAllocation] where Status = 0 and SystemID=@SystemID";
        }
        //else
        //    queryString = "SELECT SC.SystemID, SC.SystemName, SC.SystemType, SC.LocID,LC.LocName, ST.TypeDesc"
        //                    + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.LocationMaster LC ON SC.LocID = LC INNER JOIN"
        //                    + " dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (SysID != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@SysID";
            dbParam.Value = SysID;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);


            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lc";
            dbParam.Value = lc;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);

            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@st";
            dbParam.Value = st;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);


        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetSystemDetailFor_HwRemoval(string SysID, int lc, int st,string ty)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;

        if (SysID != string.Empty)
        {
            queryString = "SELECT DISTINCT SC.SystemID, SC.SystemName, SC.SystemType,ST.TypeDesc,SC.SystemStatus,"
                            + " SC.LocID,LC.LocName as Location,SC.StoreID,SR.Storename as Store"
                            + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID"
                            + " INNER JOIN LocationMaster LC ON SC.LocID=LC.LocID"
                            + " INNER JOIN StoreMaster SR ON SC.StoreID=SR.StoreID  WHERE SC.LocID=@lc and SC.StoreID=@st and SC.SystemID=@SysID and SC.SystemStatus=1;";
            if (ty != "B")
            {
                queryString += " SELECT H.SysHwID,H.SystemID,H.ItemCode,H.ItemName,H.Quantity as UsedQuantity,H.ItemGroup,H.StoreID,case H.ManageSerialStatus when 1 then 'yes' else 'no' end as ManageBySerNo,H.SerialNum,H.ModelNo,H.ConfigDetail "
                                + " FROM SysCreateLine1 H WHERE (H.SystemID=@SysID and H.StoreID=@st and H.ItemStatus='LIVE') ";
            }
            else
            {
                queryString += " SELECT H.SysHwID,H.SystemID,H.ItemCode,H.ItemName,H.Quantity as UsedQuantity,H.ItemGroup,H.StoreID,case H.ManageSerialStatus when 1 then 'yes' else 'no' end as ManageBySerNo,H.SerialNum,H.ModelNo,H.ConfigDetail "
                                + " FROM SysCreateLine1 H WHERE (H.SystemID=@SysID and H.StoreID=@st and H.ItemStatus='SCRAP') ";
            }
        }

        //SELECT H.SysHwID,H.SystemID,H.ItemCode,H.ItemName,H.Quantity as UsedQuantity,H.ItemGroup,H.StoreID,case H.ManageSerialStatus when 1 then 'yes' else 'no' end as ManageBySerNo,H.SerialNum  FROM SysCreateLine1 H INNER JOIN StoreMaster S ON H.StoreID=S.StoreID INNER JOIN Inventory I ON H.ItemCode=I.ItemCode WHERE (H.SystemID=@SysID and I.StoreID=@st and I.LocID=@lc and H.ItemStatus=LIVE)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (SysID != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@SysID";
            dbParam.Value = SysID;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);


            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lc";
            dbParam.Value = lc;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);

            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@st";
            dbParam.Value = st;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);


        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetSystemDetailFor_View(string SysID, int lc, int st)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = string.Empty;
        if (SysID != string.Empty)
        {
            //queryString = "SELECT DISTINCT SC.SystemID, SC.SystemName, SC.SystemType,ST.TypeDesc,SC.SystemStatus,"
            //                + " SC.LocID,LC.LocName as Location,SC.StoreID,SR.Storename as Store"
            //                + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID"
            //                + " INNER JOIN LocationMaster LC ON SC.LocID=LC.LocID"
            //                + " INNER JOIN StoreMaster SR ON SC.StoreID=SR.StoreID  WHERE SC.LocID=@lc and SC.StoreID=@st and SC.SystemID=@SysID and SC.SystemStatus=1;";
            queryString = "SELECT DISTINCT SC.SystemID, SC.SystemName, SC.SystemType,SC.SystemConfig,ST.TypeDesc,SC.SystemStatus,"
                         + " SC.LocID,LC.LocName as Location,SC.StoreID,SR.Storename as Store,"
                         + " case SC.IsUsed when 1 then 'Assigned' else 'Not Assigned' end as IsUsed,SA.UserID,UA.EmpCode + '('+ UA.EmpName +' )' as EmpCode"
                         + " FROM dbo.SysCreateHeader SC INNER JOIN dbo.SystemTypeMaster ST ON SC.SystemType = ST.TypeID"
                         + " INNER JOIN LocationMaster LC ON SC.LocID=LC.LocID"
                         + " INNER JOIN StoreMaster SR ON SC.StoreID=SR.StoreID"
                         + " LEFT OUTER JOIN SystemAllocation SA ON SC.SystemID=SA.SystemID"
                         + " LEFT OUTER JOIN UserMaster UA ON SA.UserID=UA.UserID"
                         + " WHERE SC.LocID=@lc and SC.StoreID=@st and SC.SystemID=@SysID and SC.SystemStatus=1 and SA.Status = 1;";
            queryString += " SELECT H.SysHwID,H.SystemID,H.ItemCode,H.ItemName,(H.SystemID + '-' + H.MfrSerialNum) as ItID,H.Quantity as UsedQuantity,H.ItemGroup,H.StoreID,case H.ManageSerialStatus when 1 then 'yes' else 'no' end as ManageBySerNo,H.MakeType,H.SerialNum,H.ModelNo,H.ConfigDetail "
                            + " FROM SysCreateLine1 H WHERE (H.SystemID=@SysID and H.StoreID=@st and H.ItemStatus='LIVE') ;";
            queryString += " SELECT ProdID,ProdName,Version,SwType FROM [SysCreateLine2] WHERE SystemID=@SysID ORDER BY ProdName";
            queryString += " SELECT RAM,Processor,HardDisk from [SysCreateHeader] WHERE SystemID=@SysID";
            queryString += " SELECT UserMaster.UserID,EmpName,DepartmentMaster.DeptID,DeptName,AllocDate,ReleaseDate FROM [SystemAllocation]"
                        +  " INNER JOIN UserMaster ON SystemAllocation.UserID = UserMaster.UserID"
                        +  " INNER JOIN DepartmentMaster ON SystemAllocation.DeptID = DepartmentMaster.DeptID"
                        +  " where SystemAllocation.Status = 0 and SystemID=@SysID";

        }

        //SELECT H.SysHwID,H.SystemID,H.ItemCode,H.ItemName,H.Quantity as UsedQuantity,H.ItemGroup,H.StoreID,case H.ManageSerialStatus when 1 then 'yes' else 'no' end as ManageBySerNo,H.SerialNum  FROM SysCreateLine1 H INNER JOIN StoreMaster S ON H.StoreID=S.StoreID INNER JOIN Inventory I ON H.ItemCode=I.ItemCode WHERE (H.SystemID=@SysID and I.StoreID=@st and I.LocID=@lc and H.ItemStatus=LIVE)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        if (SysID != string.Empty)
        {
            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@SysID";
            dbParam.Value = SysID;
            dbParam.DbType = System.Data.DbType.String;
            dbCommand.Parameters.Add(dbParam);


            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@lc";
            dbParam.Value = lc;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);

            dbParam = new System.Data.SqlClient.SqlParameter();
            dbParam.ParameterName = "@st";
            dbParam.Value = st;
            dbParam.DbType = System.Data.DbType.Int32;
            dbCommand.Parameters.Add(dbParam);


        }

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static int ScrapHardware(string idlist,int transby)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "UPDATE SysCreateLine1 SET ItemStatus='SCRAP',UpdatedOn=getdate(),UpdatedBy=@transby" 
			+" WHERE SysHwID in (@idlist)";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@transby";
        dbParam.Value = transby;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@idlist";
        dbParam.Value = idlist;
        dbParam.DbType = System.Data.DbType.String;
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

    public static int RemoveHardware(SysHardare[] objLine1)
    {
        string strSuccess = string.Empty;
        bool itemSuccess = true;
        int result = 0;
        SqlConnection con = new SqlConnection(Constants.conString);

        try
        {

        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        SqlCommand com;
        SqlParameter prm;

        for (int i = 0; i < objLine1.Length; i++)
        {
            com = new SqlCommand("REMOVE_HARDWARE", con, InvTransaction);
            com.CommandType = CommandType.StoredProcedure;

            //------------- ----
            prm = com.Parameters.Add("@SysHwID", SqlDbType.Int);
            prm.Value = objLine1[i].SysHwID;

            //-----------------
            prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
            prm.Value = objLine1[i].SystemID;

            //-----------------
            prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
            prm.Value = objLine1[i].ItemCode;

            //-----------------
            prm = com.Parameters.Add("@ManageSerialStatus", SqlDbType.Bit);
            prm.Value = objLine1[i].ManageSerialStatus;

            //-----------------
            prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
            prm.Value = objLine1[i].StoreID;

            //-----------------
            prm = com.Parameters.Add("@Quantity", SqlDbType.Int);
            prm.Value = objLine1[i].Quantity;

            //-----------------
            prm = com.Parameters.Add("@LocID", SqlDbType.Int);
            prm.Value = objLine1[i].LocID;

            //-----------------
            prm = com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
            prm.Value = objLine1[i].SerialNum;

            //------------------
            prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
            prm.Value = objLine1[i].TransBy;

            //------------------
            prm = com.Parameters.Add("@Success", SqlDbType.Int);
            prm.Direction = ParameterDirection.Output;

            //try
            //{

                com.ExecuteNonQuery();
                strSuccess = com.Parameters["@Success"].Value.ToString();

                if (strSuccess == "1")
                {
                    itemSuccess = true;
                }
                else if (strSuccess == "0")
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
        }
        finally
        {
            con.Close();
        }
        return result;
        
        //}
        //finally
        //{
        //    con.Close();
        //}
        //return result;
    }

    public static int RetreiveHardware(SysHardare[] objLine1)
    {
        string strSuccess = string.Empty;
        bool itemSuccess = true;
        int result = 0;
        SqlConnection con = new SqlConnection(Constants.conString);

        try
        {

            con.Open();
            SqlTransaction InvTransaction = con.BeginTransaction();
            SqlCommand com;
            SqlParameter prm;

            for (int i = 0; i < objLine1.Length; i++)
            {
                com = new SqlCommand("RETREIVE_HARDWARE", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@SysHwID", SqlDbType.Int);
                prm.Value = objLine1[i].SysHwID;

                //-----------------
                prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
                prm.Value = objLine1[i].SystemID;

                //-----------------
                prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                prm.Value = objLine1[i].ItemCode;

                //-----------------
                prm = com.Parameters.Add("@ManageSerialStatus", SqlDbType.Bit);
                prm.Value = objLine1[i].ManageSerialStatus;

                //-----------------
                prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
                prm.Value = objLine1[i].StoreID;

                //-----------------
                prm = com.Parameters.Add("@Quantity", SqlDbType.Int);
                prm.Value = objLine1[i].Quantity;

                //-----------------
                prm = com.Parameters.Add("@LocID", SqlDbType.Int);
                prm.Value = objLine1[i].LocID;

                //-----------------
                prm = com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
                prm.Value = objLine1[i].SerialNum;

                //------------------
                prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                prm.Value = objLine1[i].TransBy;

                //------------------
                prm = com.Parameters.Add("@Success", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;

                //try
                //{

                com.ExecuteNonQuery();
                strSuccess = com.Parameters["@Success"].Value.ToString();

                if (strSuccess == "1")
                {
                    itemSuccess = true;
                }
                else if (strSuccess == "0")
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
        }
        finally
        {
            con.Close();
        }
        return result;

        //}
        //finally
        //{
        //    con.Close();
        //}
        //return result;
    }

    public static int RemoveSoftware(SysSoftware[] objLine2)
    {
        string strSuccess = string.Empty;
        bool itemSuccess = true;
        int result = 0;
        SqlConnection con = new SqlConnection(Constants.conString);

        try
        {
            con.Open();
            SqlTransaction InvTransaction = con.BeginTransaction();
            SqlCommand com;
            SqlParameter prm;
            int count = 0;

            for (int i = 0; i < objLine2.Length; i++)
            {
                com = new SqlCommand("ADD_UPDATE_ONLYSOFTWARE_DETAILS", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;

                //-----------------
                prm = com.Parameters.Add("@SysSwID", SqlDbType.Int);
                prm.Value = objLine2[i].SysSwID;

                //-----------------
                prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
                prm.Value = objLine2[i].SystemID;

                //-----------------
                prm = com.Parameters.Add("@ProdID", SqlDbType.Int);
                prm.Value = objLine2[i].ProdID;

                //-----------------
                prm = com.Parameters.Add("@ProdName", SqlDbType.NVarChar, 50);
                prm.Value = objLine2[i].ProdName;

                //-----------------
                prm = com.Parameters.Add("@Version", SqlDbType.NVarChar, 10);
                prm.Value = objLine2[i].Version;

                //-----------------
                prm = com.Parameters.Add("@SwType", SqlDbType.NVarChar, 10);
                prm.Value = objLine2[i].SwType;

                //------------------
                prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                prm.Value = objLine2[i].TransBy;

                //------------------
                prm = com.Parameters.Add("@Cnt", SqlDbType.Int);
                //prm.Direction = ParameterDirection.Input;
                prm.Value = count;

                //------------------
                prm = com.Parameters.Add("@Success", SqlDbType.Int);
                prm.Direction = ParameterDirection.Output;

                //try
                //{

                com.ExecuteNonQuery();
                strSuccess = com.Parameters["@Success"].Value.ToString();
                count++;
                if (strSuccess == "1")
                {
                    itemSuccess = true;
                }
                else if (strSuccess == "0")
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
        }
        finally
        {
            con.Close();
        }
        return result;

    }


    public static int Update_SystemID(NewSystem objsystem)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("UPDATE_SYSTEMID", con);
        com.CommandType = CommandType.StoredProcedure;
        //-----------------
        SqlParameter prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
        prm.Value = objsystem.SystemID;

        //-----------------
        prm = com.Parameters.Add("@OldSysID", SqlDbType.VarChar, 30);
        prm.Value = objsystem.OldSysID;

     
        //------------------
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = objsystem.TransBy;
        //------------------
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

    public static int Update_BasicDetail(NewSystem objsystem)
    {
        SqlConnection con = new SqlConnection(Constants.conString);
        SqlCommand com = new SqlCommand("UPDATE_SYSTEMINFO", con);
        com.CommandType = CommandType.StoredProcedure;
        //-----------------
        SqlParameter prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
        prm.Value = objsystem.SystemID;

        //-----------------
        prm = com.Parameters.Add("@SystemName", SqlDbType.VarChar, 50);
        prm.Value = objsystem.SystemName;

        //-----------------
        prm = com.Parameters.Add("@SystemType", SqlDbType.Int);
        prm.Value = objsystem.SystemType;

        //-----------------
        prm = com.Parameters.Add("@SystemConfig", SqlDbType.VarChar, 250);
        if (objsystem.SystemConfig != string.Empty)
        {
            prm.Value = objsystem.SystemConfig;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }

        //-----------------
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = objsystem.LocID;

        //-----------------
        prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
        prm.Value = objsystem.StoreID;

        //------------------
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = objsystem.TransBy;
        //------------------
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

    public static int AddUpdateCreateSystem(NewSystem objsystem, SysHardare[] objLine1, SysSoftware[] objLine2)
    {
        bool itemSuccess = false;
        string strSuccess = string.Empty;
        string strSuccess1 = string.Empty;
        string tempcode = string.Empty;
        string tempserialnum = string.Empty;
        int result = 0;
        SqlConnection con = new SqlConnection(Constants.conString);
        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        SqlCommand com = new SqlCommand("ADD_UPDATE_SYSTEM", con, InvTransaction);
        com.CommandType = CommandType.StoredProcedure;
        //-----------------
        SqlParameter prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
        prm.Value = objsystem.SystemID;

        //-----------------
        prm = com.Parameters.Add("@SystemName", SqlDbType.VarChar, 50);
        prm.Value = objsystem.SystemName;

        //-----------------
        prm = com.Parameters.Add("@SystemType", SqlDbType.Int);
        prm.Value = objsystem.SystemType;

        //-----------------
        prm = com.Parameters.Add("@SystemConfig", SqlDbType.VarChar, 250);        
        if (objsystem.SystemConfig != string.Empty)
        {
            prm.Value = objsystem.SystemConfig;
        }
        else
        {
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        }
        //-----------------
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value = objsystem.LocID;

        //-----------------
        prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
        prm.Value = objsystem.StoreID;

        

        //-----------------
        prm = com.Parameters.Add("@TransMode", SqlDbType.Char,1);
        prm.Value = objsystem.TransMode;

        prm = com.Parameters.Add("@RAM", SqlDbType.NVarChar,20);
        prm.Value = objsystem.RAM;

         prm = com.Parameters.Add("@Processor", SqlDbType.NVarChar,70);
        prm.Value = objsystem.Processor;

        prm = com.Parameters.Add("@HardDisk", SqlDbType.NVarChar,20);
        prm.Value = objsystem.HardDisk;
        //------------------
       //prm = com.Parameters.Add("@AllocDate", SqlDbType.DateTime);
       //prm.Value = objsystem.AllocDate;
        //------------------
        prm = com.Parameters.Add("@UserID", SqlDbType.Int);
        prm.Value = objsystem.UserID;
        //------------------
        prm = com.Parameters.Add("@DeptID", SqlDbType.Int);
        prm.Value = objsystem.DeptID;
        //------------------
       //prm = com.Parameters.Add("@ReleaseDate", SqlDbType.DateTime);
       // prm.Value = objsystem.ReleaseDate;
        //------------------
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = objsystem.TransBy;
        //------------------
        prm = com.Parameters.Add("@Success", SqlDbType. Int);
        prm.Direction = ParameterDirection.Output;
        try
        {

            com.ExecuteNonQuery();
            objsystem.Success = com.Parameters["@Success"].Value.ToString();

            if (objsystem.Success == "2")
            {
                objsystem.StrMsg = "SystemID already exists";
                result = 0;
            }
            else if (objsystem.Success == "3")
            {
                objsystem.StrMsg = "System Name already exists for the given Location";
                result = 0;
            }
            else if (objsystem.Success == "1")
            {
                //------------ Hardware Details----------
                for (int i = 0; i < objLine1.Length; i++)
                {
                    //string strSuccess;
                    com = new SqlCommand("ADD_UPDATE_HARDWARECONFIG", con, InvTransaction);
                    com.CommandType = CommandType.StoredProcedure;

                    //-----------------
                    prm = com.Parameters.Add("@SysHwID", SqlDbType.Int);
                    prm.Value = objLine1[i].SysHwID;

                    //-----------------
                    prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
                    prm.Value = objLine1[i].SystemID;

                    //-----------------
                    prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                    prm.Value = objLine1[i].ItemCode;
                    tempcode = objLine1[i].ItemCode;

                    //-----------------
                    prm = com.Parameters.Add("@ItemName", SqlDbType.VarChar, 100);
                    prm.Value = objLine1[i].ItemName;

                    //-----------------
                    prm = com.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 20);
                    prm.Value = objLine1[i].ItemGroup;

                    //-----------------
                    prm = com.Parameters.Add("@ManageSerialStatus", SqlDbType.Bit);
                    prm.Value = objLine1[i].ManageSerialStatus;

                    //-----------------
                    prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
                    prm.Value = objsystem.StoreID;

                    //-----------------
                    //prm = com.Parameters.Add("@StoreTo", SqlDbType.Int);
                    //prm.Value = objLine1[i].StoreTo;

                    //-----------------
                    prm = com.Parameters.Add("@LocID", SqlDbType.Int);
                    prm.Value = objsystem.LocID;

                    //-----------------
                    prm = com.Parameters.Add("@Quantity", SqlDbType.Int);
                    prm.Value = objLine1[i].Quantity;

                    //-----------------
                    prm = com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
                    if (objLine1[i].SerialNum != string.Empty)
                    {
                        prm.Value = objLine1[i].SerialNum;
                        tempserialnum = objLine1[i].SerialNum;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@MfrSerialNum", SqlDbType.VarChar, 50);
                    if (objLine1[i].MfrSerialNum != string.Empty)
                    {
                        prm.Value = objLine1[i].MfrSerialNum;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@MfrDate", SqlDbType.DateTime);
                    if (objLine1[i].MfrDate != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].MfrDate);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@ExpireDate", SqlDbType.DateTime);
                    if (objLine1[i].ExpireDate != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].ExpireDate);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@MfrWarantyStartDt", SqlDbType.DateTime);
                    if (objLine1[i].MfrWarantyStartDt != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].MfrWarantyStartDt);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@MfrWarantyEndDt", SqlDbType.DateTime);
                    if (objLine1[i].MfrWarantyEndDt != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].MfrWarantyEndDt);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@Manufacturer", SqlDbType.VarChar, 50);
                    if (objLine1[i].Manufacturer != string.Empty)
                    {
                        prm.Value = objLine1[i].Manufacturer;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@MakeType", SqlDbType.VarChar, 50);
                    if (objLine1[i].MakeType != string.Empty)
                    {
                        prm.Value = objLine1[i].MakeType;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@PrurchaseDate", SqlDbType.DateTime);
                    if (objLine1[i].PurchaseDate != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].PurchaseDate);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@InvNo", SqlDbType.VarChar, 10);
                    if (objLine1[i].InvNo != string.Empty)
                    {
                        prm.Value = objLine1[i].InvNo;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@invdate", SqlDbType.DateTime);
                    if (objLine1[i].invdate != string.Empty)
                    {
                        prm.Value = Cls_ValidateDate.Validate_DateConCat(objLine1[i].invdate);
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlDateTime.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@remarks", SqlDbType.VarChar, 200);
                    if (objLine1[i].remarks != string.Empty)
                    {
                        prm.Value = objLine1[i].remarks;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }


                    //-----------------
                    prm = com.Parameters.Add("@ModelNo", SqlDbType.VarChar, 50);
                    if (objLine1[i].ModelNo != string.Empty)
                    {
                        prm.Value = objLine1[i].ModelNo;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    //-----------------
                    prm = com.Parameters.Add("@ConfigDetail", SqlDbType.VarChar, 100);
                    if (objLine1[i].ConfigDetail != string.Empty)
                    {
                        prm.Value = objLine1[i].ConfigDetail;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                    prm.Value = objLine1[i].TransBy;

                    //------------------
                    prm = com.Parameters.Add("@Success", SqlDbType.Int);
                    prm.Direction = ParameterDirection.Output;

                    com.ExecuteNonQuery();
                    strSuccess = com.Parameters["@Success"].Value.ToString();

                    if (strSuccess == "1")
                    {
                        itemSuccess = true;
                    }
                    else if (strSuccess == "2")
                    {
                        itemSuccess = false;
                        break;
                    }
                    else if (strSuccess == "3")
                    {
                        itemSuccess = false;
                        break;
                    }
                    else if (strSuccess == "0")
                    {
                        itemSuccess = false;
                        break;
                    }
                }
                if (itemSuccess)
                {
                    //-------- Software Details--------------
                    for (int i = 0; i < objLine2.Length; i++)
                    {
                        com = new SqlCommand("ADD_UPDATE_SOFTWARE_DETAILS", con, InvTransaction);
                        com.CommandType = CommandType.StoredProcedure;

                        //-----------------
                        prm = com.Parameters.Add("@SysSwID", SqlDbType.Int);
                        prm.Value = objLine2[i].SysSwID;

                        //-----------------
                        prm = com.Parameters.Add("@SystemID", SqlDbType.VarChar, 30);
                        prm.Value = objLine2[i].SystemID;

                        //-----------------
                        prm = com.Parameters.Add("@ProdID", SqlDbType.Int);
                        prm.Value = objLine2[i].ProdID;

                        //-----------------
                        prm = com.Parameters.Add("@ProdName", SqlDbType.NVarChar, 50);
                        prm.Value = objLine2[i].ProdName;

                        //-----------------
                        prm = com.Parameters.Add("@Version", SqlDbType.NVarChar, 10);
                        prm.Value = objLine2[i].Version;

                        //-----------------
                        prm = com.Parameters.Add("@SwType", SqlDbType.NVarChar, 10);
                        prm.Value = objLine2[i].SwType;

                        //------------------
                        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                        prm.Value = objLine2[i].TransBy;

                        //------------------
                        prm = com.Parameters.Add("@Success", SqlDbType.Int);
                        prm.Direction = ParameterDirection.Output;

                        com.ExecuteNonQuery();
                        strSuccess1 = com.Parameters["@Success"].Value.ToString();

                        if (strSuccess1 == "1")
                        {
                            itemSuccess = true;
                        }
                        else if (strSuccess1 == "2")
                        {
                            itemSuccess = false;
                            break;
                        }
                        else if (strSuccess1 == "0")
                        {
                            itemSuccess = false;
                            break;
                        }
                    }
                    if (itemSuccess)
                    {
                        objsystem.StrMsg = "System added/updated Successfully";
                        result = 1;
                        InvTransaction.Commit();
                    }
                    else
                    {
                        if (strSuccess1 == "2")
                        {
                            objsystem.StrMsg = "ProdID Already Exist for the given system!";
                            result = 0;
                        }
                        else if (strSuccess1 == "0")
                        {
                            objsystem.StrMsg = "System not added/updated, Problems in Software Details!";
                            result = 0;
                        }
                        InvTransaction.Rollback();
                    }

                }
                else
                {
                    if (strSuccess == "2")
                    {
                        objsystem.StrMsg = "Serial Number" + tempserialnum + " in Hardware Already Exist for the ItemCode!" + tempcode;
                        result = 0;
                    }
                    else if (strSuccess == "3")
                    {
                        objsystem.StrMsg = "Available Quantity for ItemCode" + tempcode + " is not exists for the given store";
                        //objsystem.StrMsg = "System not added/updated, There is no Quantity Available for the ItemCode!" + tempcode;
                        result = 0;
                    }
                    else if (strSuccess == "4")
                    {
                        objsystem.StrMsg = "System not added/updated, There is no Quantity Available for the ItemCode!" + tempcode;
                        //objsystem.StrMsg = "System not added/updated, Transfered Quantity More than Available Quantity for the ItemCode!" + tempcode;
                        result = 0;
                    }
                    else if (strSuccess == "5")
                    {
                        objsystem.StrMsg = "System not added/updated, Used Quantity can not be more than Available Quantity";
                        //objsystem.StrMsg = "System not added/updated, Transfered Quantity More than Available Quantity for the ItemCode!" + tempcode;
                        result = 0;
                    }
                    else if (strSuccess == "0")
                    {
                        objsystem.StrMsg = "System not added/updated, Problems in Hardware Details!";
                        result = 0;
                    }
                    InvTransaction.Rollback();

                }
            }
            else
            {
                objsystem.StrMsg = "System not added/updated";
                result = 0;
                InvTransaction.Rollback();
            }
        }
        finally
        {
            con.Close();
        }
        return result;
    }
}
