using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections;
using System.Text;

/// <summary>
/// Summary description for InventoryDB
/// </summary>
public class InventoryDB
{
	public InventoryDB()
	{
		//
	}
    /// <summary>
    /// To get Inventory data
    /// </summary>
    /// <returns></returns>
    public static System.Data.DataSet GetInventory()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT InventoryNo,ItemCode,ItemName,ItemGroup,ManageBySerNo,Quantity,StoreID,LocID,ItemStatus,Status FROM Inventory";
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
    ///  To get Store List By Location ID
    /// </summary>
    /// <param name="locId"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetStoreList(int locId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT StoreID,StoreName FROM StoreMaster WHERE LocID=@locId;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@locId";
        dbParam.Value = locId;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }

    public static System.Data.DataSet GetLocationList(int RegionId)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT LocID,LocName FROM LocationMaster WHERE RegionId=@RegionId;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@RegionId";
        dbParam.Value = RegionId;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
    // rs
    public static System.Data.DataSet GetItemList(string ItemGroup)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT ItemCode,ItemName FROM ItemMaster WHERE ItemGroup=@ItemGroup;";
        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@ItemGroup";
        dbParam.Value = ItemGroup;
        dbParam.DbType = System.Data.DbType.String;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
 

    public static System.Data.DataSet GetINVID()
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT IDENT_CURRENT ('Inventory')+ 1 AS INVNo;";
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
    /// To get Inventory Report Data
    /// </summary>
    /// <param name="sbCond"></param>
    /// <returns></returns>
    public static DataSet GetInventoryReportData(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT row_number() over (order by IV.ItemCode) as SrNo, IV.ItemCode,IV.ItemName,IV.Quantity, IV.ManageBySerNo,LM.LocID, LM.LocName, SM.StoreName,SM.StoreID, ISNULL(InS.SerialNum,'N.A.') as SerialNum,InS.MakeType as ProductNo,InS.ModelNo FROM Inventory IV INNER JOIN InventorySerial InS ON IV.InventoryNo =InS.InventoryNo INNER JOIN  LocationMaster LM ON IV.LocID = LM.LocID INNER JOIN StoreMaster SM ON IV.StoreID = SM.StoreID AND LM.LocID = SM.LocID WHERE (1=1)";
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

public static DataSet GetInvItemStatusReportData(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        //string queryString = "SELECT DISTINCT SL.ItemCode,SL.ItemName,SL.ItemGroup,SL.SerialNum,SL.Quantity,SL.StoreID,LM.LocID,LM.LocName,UM.EmpName,SC.SystemName, SL.SerialNum,SA.SystemID,SA.UserID,SM.StoreName from SysCreateLine1 SL inner join StoreMaster SM on SL.StoreID=SM.StoreID inner join LocationMaster LM on SM.LocID=LM.LocID inner join SystemAllocation SA on SL.SystemID=SA.SystemID inner join UserMaster UM on SA.UserID=UM.UserID inner join SysCreateHeader SC on SL.SystemID=SC.SystemID WHERE (1=1)";
        string queryString = "select distinct row_number() over (order by SH.systemid) as SrNo, SH.systemid,SC1.ItemCode,SC1.ItemName,SC1.SerialNum,SC1.MakeType as ProductNo, SC1.ModelNo,SC1.ItemStatus,"
                            + " SH.locid,SH.storeid,LM.LocName,SM.StoreName"
                            + " from syscreateheader SH inner join SysCreateLine1 SC1 on SH.systemid=SC1.systemid"
                            + " inner join LocationMaster LM on LM.Locid=SH.locid "
                            + " inner join StoreMaster SM on SM.storeid=SH.storeid "
                            + " left outer join systemallocation SA on SC1.systemid=SA.systemid and LM.locid=SA.locid "
                            + " left outer JOIN UserMaster UM ON LM.LocID = UM.LocID AND SA.UserID = UM.UserID where (1=1)";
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


public static DataSet GetInvItemStatusReportData1(StringBuilder sbCond)
{
    string connString = Constants.conString;
    System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
    //string queryString = "SELECT DISTINCT SL.ItemCode,SL.ItemName,SL.ItemGroup,SL.SerialNum,SL.Quantity,SL.StoreID,LM.LocID,LM.LocName,UM.EmpName,SC.SystemName, SL.SerialNum,SA.SystemID,SA.UserID,SM.StoreName from SysCreateLine1 SL inner join StoreMaster SM on SL.StoreID=SM.StoreID inner join LocationMaster LM on SM.LocID=LM.LocID inner join SystemAllocation SA on SL.SystemID=SA.SystemID inner join UserMaster UM on SA.UserID=UM.UserID inner join SysCreateHeader SC on SL.SystemID=SC.SystemID WHERE (1=1)";
    string queryString = "Select DISTINCT row_number() over (order by IV.ItemCode) as SrNo,Iv.InventoryNo, Iv.ItemGroup,Iv.ItemCode,Iv.ItemName,LM.LocName,SM.StoreName,Iv.Quantity As BalanceQty,Iv.ManageBySerNo From Inventory Iv INNER JOIN LocationMaster LM ON Iv.LocID=LM.LocID INNER JOIN StoreMaster SM ON Iv.StoreID=SM.StoreID ";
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


    public static DataSet SetInvStatus(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT Iv.InventoryNo,Iv.ItemCode,Iv.ItemName,Iv.ItemGroup,"
        + "Iv.ManageBySerNo,Iv.Quantity,Iv.ItemStatus,Iv.CreatedOn,LM.LocName,SM.StoreName  From Inventory Iv "
        + "INNER JOIN LocationMaster LM ON Iv.LocID=LM.LocID"
        + " INNER JOIN StoreMaster SM ON Iv.StoreID=SM.StoreID";
        // +" INNER JOIN  ItemMaster IM  Iv.ItemCode=IM.ItemCode";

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
    /// To get Inverntory data by inventoryNo
    /// </summary>
    /// <param name="inventoryno"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetInventory(int inventNo)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT InventoryNo,ItemCode,ItemName,ItemGroup,ManageBySerNo,Quantity,LocID,StoreID,ItemStatus,Convert(Varchar,CreatedOn,103) AS CreatedOn FROM Inventory WHERE InventoryNo=@inventoryno;";
        queryString += "SELECT InvSerialID,InventoryNo,SerialNum,MfrSerialNum,Convert(Varchar, MfrDate,103)AS MfrDate,Convert(Varchar,MfrWarantyStartDt,103) AS MfrWarantyStartDt,Convert(Varchar,MfrWarantyEndDt,103) AS MfrWarantyEndDt,"
                     + "Manufacturer,MakeType,Convert(Varchar,PurchaseDate,103) AS PurchaseDate,RefGRPONo,InvoiceNo,Convert(Varchar,InvoiceDate,103) AS InvoiceDate,ItemCode,ItemStatus, Convert(Varchar, ExpireDate,103) AS ExpireDate,"
                     + "ScanDoc, Remarks,ModelNo,ConfigDetail,RAM ISNULL(SerialCheck,0) as SerialCheck FROM InventorySerial WHERE InventoryNo=@inventoryno and (SerialCheck =0 OR SerialCheck is null)";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@inventoryno";
        dbParam.Value = inventNo;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }  
    /// <summary>
    ///  to Update Status of inventory
    /// </summary>
    /// <param name="sbCond"></param>
    /// <returns></returns>
    public static DataSet SetInventoryStatus(StringBuilder sbCond)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT DISTINCT PO.PoID, PO.PoNo,Convert(varchar,PO.PostingDate,103) AS PostingDate,Convert(varchar,PO.DeliveryDate,103) AS DeliveryDate,Convert(varchar,PO.DocDate,103) AS DocDate,PO.PoStatus,PO.VendorCode,PO.VendorName,"
            + "PO.ContactPerson,PO.Buyer AS BuyerID,UM.EmpName AS Buyer,LM.LocName FROM Poheader PO INNER JOIN LocationMaster LM ON PO.LocID=LM.LocID INNER JOIN UserMaster UM ON PO.Buyer=UM.UserID";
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
    ///  To Add update Inventory
    /// </summary>
    /// <param name="inventory"></param>
    /// <param name="inventoryserial"></param>
    /// <returns></returns>
    public static Hashtable AddUpdateInventory(Inventory inventory, InventorySerial[] inventoryserial)
    {
        bool itemSuccess = false;
        string strSuccess = string.Empty;    
        int result = 0;
        int m_inventryno = 0;
        Hashtable ht = new Hashtable();

        SqlConnection con = new SqlConnection(Constants.conString);
        con.Open();
        SqlTransaction InvTransaction = con.BeginTransaction();
        SqlCommand com = new SqlCommand("ADD_UPDATE_INVENTORY", con, InvTransaction);
        com.CommandType = CommandType.StoredProcedure;
        // Inventory No
        SqlParameter prm = com.Parameters.Add("@InventoryNo", SqlDbType.Int);
        prm.Value = inventory.InventoryNo;
        prm.Direction = ParameterDirection.InputOutput;
        // Item Code
        prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
        prm.Value = inventory.ItemCode;
        // Item Name
        prm = com.Parameters.Add("@ItemName", SqlDbType.VarChar, 100);
        prm.Value = inventory.ItemName;
        // Item Group
        prm = com.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 20);
        prm.Value = inventory.ItemGroup;
        //ManageBySerNo
        prm = com.Parameters.Add("@ManageBySerNo", SqlDbType.Bit);
        if (inventory.ManageBySerNo == true)
        {
            prm.Value = 1;
        }
        else
        {
            prm.Value = 0;
        }
        // Quantity
        prm = com.Parameters.Add("@Quantity", SqlDbType.Int);
        prm.Value = inventory.Quantity;
        // LocID
        prm = com.Parameters.Add("@LocID", SqlDbType.Int);
        prm.Value =inventory.LocID;
        // StoreID
        prm = com.Parameters.Add("@StoreID", SqlDbType.Int);
        prm.Value =inventory.StoreID;
        // ItemStatus
        prm = com.Parameters.Add("@ItemStatus", SqlDbType.VarChar, 20);
        if (inventory.ItemStatus != string.Empty)
            prm.Value =inventory.ItemStatus;
        else
            prm.Value = System.Data.SqlTypes.SqlString.Null;
        // TransBy
        prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
        prm.Value = inventory.TransBy;
        // Success
        prm = com.Parameters.Add("@Success", SqlDbType.Int);
        prm.Direction = ParameterDirection.Output;

        //
        try
        {

        com.ExecuteNonQuery();
        int success = Convert.ToInt32(com.Parameters["@Success"].Value.ToString());
        
        if (success == 2)
        {
            result = 2;
            InvTransaction.Rollback();
        }
        else if (success == 1)
        {
            m_inventryno = Convert.ToInt32(com.Parameters["@InventoryNo"].Value.ToString());
            for (int i = 0; i < inventoryserial.Length; i++)
            {
                com = new SqlCommand("ADD_UPDATE_INVENTORYSERIAL", con, InvTransaction);
                com.CommandType = CommandType.StoredProcedure;
                //InvSerialID
                prm = com.Parameters.Add("@InvSerialID", SqlDbType.Int);
                prm.Value = inventoryserial[i].InvSerialID;
                //InventoryNo
                prm = com.Parameters.Add("@InventoryNo", SqlDbType.Int);
                prm.Value = m_inventryno;
                //ItemCode
                prm = com.Parameters.Add("@ItemCode", SqlDbType.VarChar, 20);
                prm.Value = inventoryserial[i].ItemCode;
                //Serial Manage
                prm = com.Parameters.Add("@ManageSerialStatus", SqlDbType.Bit);
                if (inventory.ManageBySerNo == true)
                {
                    prm.Value = 1;
                }
                else
                {
                    prm.Value = 0;
                }

                // Serial Number
                prm = com.Parameters.Add("@SerialNum", SqlDbType.VarChar, 50);
                if (inventoryserial[i].SerialNum != string.Empty)
                {
                    prm.Value = inventoryserial[i].SerialNum;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                // Whether item is used or not
                prm = com.Parameters.Add("@SerialCheck", SqlDbType.Bit);
                if (inventory.ManageBySerNo == true)
                {
                    if (inventoryserial[i].SerialCheck == false)
                    {
                        prm.Value = 1;
                    }
                    else
                    {
                        prm.Value = 0;
                    }
                    
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlBoolean.Null;
                }
                // Manufacturing Serial Number
                prm = com.Parameters.Add("@MfrSerialNum", SqlDbType.VarChar, 50);
                if (inventoryserial[i].MfrSerialNum != string.Empty)
                {
                    prm.Value = inventoryserial[i].MfrSerialNum;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                // Manufacturing date
                prm = com.Parameters.Add("@MfrDate", SqlDbType.DateTime);
                if (inventoryserial[i].MfrDate != string.Empty)
                {
                    prm.Value =Cls_ValidateDate.Validate_DateConCat(inventoryserial[i].MfrDate);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                // Expiry date
                prm = com.Parameters.Add("@ExpireDate", SqlDbType.DateTime);
                if (inventoryserial[i].ExpireDate != string.Empty)
                {
                    prm.Value =Cls_ValidateDate.Validate_DateConCat(inventoryserial[i].ExpireDate);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                // Manufacturing Warranty Start Date
                prm = com.Parameters.Add("@MfrWarantyStartDt", SqlDbType.DateTime);
                if (inventoryserial[i].MfrWarantyStartDt != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(inventoryserial[i].MfrWarantyStartDt);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                // Manufacturing Warranty End Date
                prm = com.Parameters.Add("@MfrWarantyEndDt", SqlDbType.DateTime);
                if (inventoryserial[i].MfrWarantyEndDt != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(inventoryserial[i].MfrWarantyEndDt);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                // Manufacturer
                prm = com.Parameters.Add("@Manufacturer", SqlDbType.VarChar, 50);
                if (inventoryserial[i].Manufacturer != string.Empty)
                {
                    prm.Value = inventoryserial[i].Manufacturer;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                // MakeType
                prm = com.Parameters.Add("@MakeType", SqlDbType.VarChar, 50);
                if (inventoryserial[i].MakeType != string.Empty)
                {
                    prm.Value = inventoryserial[i].MakeType;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                // Purchase Date
                prm = com.Parameters.Add("@PurchaseDate", SqlDbType.DateTime);
                if (inventoryserial[i].PurchaseDate != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(inventoryserial[i].PurchaseDate);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                //ScanDoc
                prm = com.Parameters.Add("@ScanDoc", SqlDbType.VarChar);
                if (inventoryserial[i].ScanDoc != string.Empty)
                {
                    prm.Value = inventoryserial[i].ScanDoc;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                //RefGRPONo
                prm = com.Parameters.Add("@RefGRPONo", SqlDbType.Int);
                if (inventoryserial[i].RefGRPONo !=0)
                {
                    prm.Value = inventoryserial[i].RefGRPONo;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlInt32.Null;
                }
                //InvoiceNo
                prm = com.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 30);
                if (inventoryserial[i].InvoiceNo != string.Empty)
                {
                    prm.Value = inventoryserial[i].InvoiceNo;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                //Invoicedate
                prm = com.Parameters.Add("@Invoicedate", SqlDbType.DateTime);
                if (inventoryserial[i].Invoicedate != string.Empty)
                {
                    prm.Value = Cls_ValidateDate.Validate_DateConCat(inventoryserial[i].Invoicedate);
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                //Remarks
                prm = com.Parameters.Add("@Remarks", SqlDbType.VarChar, 250);
                if (inventoryserial[i].Remarks != string.Empty)
                {
                    prm.Value = inventoryserial[i].Remarks;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }
                //ItemStatus
                prm = com.Parameters.Add("@ItemStatus", SqlDbType.VarChar, 20);
                prm.Value = inventoryserial[i].ItemStatus;

                //ModelNO
                prm = com.Parameters.Add("@ModelNo", SqlDbType.VarChar, 50);
                if (inventoryserial[i].ModelNo != string.Empty)
                {
                    prm.Value = inventoryserial[i].ModelNo;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }

                    prm = com.Parameters.Add("@ConfigDetail", SqlDbType.VarChar, 100);
                    if (inventoryserial[i].ConfigDetail != string.Empty)
                    {
                        prm.Value = inventoryserial[i].ConfigDetail;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    prm = com.Parameters.Add("@TransBy", SqlDbType.Int);
                    prm.Value = inventoryserial[i].TransBy;
                    //Success
                    prm = com.Parameters.Add("@Success", SqlDbType.Int);
                    prm.Direction = ParameterDirection.Output;


                    prm = com.Parameters.Add("@RAM", SqlDbType.NVarChar, 20);
                if (inventoryserial[i].RAM != string.Empty)
                {
                    prm.Value = inventoryserial[i].RAM;
                }
                else
                {
                    prm.Value = System.Data.SqlTypes.SqlString.Null;
                }

                    prm = com.Parameters.Add("@HDD", SqlDbType.NVarChar, 20);
                    if (inventoryserial[i].HDD != string.Empty)
                    {
                        prm.Value = inventoryserial[i].HDD;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    prm = com.Parameters.Add("@Processor", SqlDbType.NVarChar, 100);
                    if (inventoryserial[i].Processor != string.Empty)
                    {
                        prm.Value = inventoryserial[i].Processor;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    prm = com.Parameters.Add("@TabIMEINo", SqlDbType.NVarChar, 20);
                    if (inventoryserial[i].TabIMEINo != string.Empty)
                    {
                        prm.Value = inventoryserial[i].TabIMEINo;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }

                    prm = com.Parameters.Add("@TabSIMNo", SqlDbType.NVarChar, 20);
                    if (inventoryserial[i].TabSIMNo != string.Empty)
                    {
                        prm.Value = inventoryserial[i].TabSIMNo;
                    }
                    else
                    {
                        prm.Value = System.Data.SqlTypes.SqlString.Null;
                    }
                    
                    //TransBy
                   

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
                ht.Add("inventoryno", m_inventryno);
            }
            else
            {
                if (strSuccess == "2")
                {
                    result = 3;
                }
                else
                {
                    result = 0;
                }
                InvTransaction.Rollback();
            }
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
        ht.Add("result", result);
        return ht;      
    }
    /// <summary>
    /// To get inventory item details by inventory no from database
    /// </summary>
    /// <param name="inventNo"></param>
    /// <returns></returns>
    public static System.Data.DataSet GetItemDetails(int inventNo)
    {
        string connString = Constants.conString;
        System.Data.IDbConnection dbConnection = new System.Data.SqlClient.SqlConnection(connString);
        string queryString = "SELECT I.InventoryNo,I.ItemCode,I.ItemName,I.ItemGroup,I.ManageBySerNo,I.Quantity,I.LocID,I.StoreID,I.ItemStatus,L.LocName,S.StoreName,Convert(Varchar,I.CreatedOn,103) AS CreatedOn FROM Inventory I INNER JOIN LocationMaster L ON L.LocId=I.LocId INNER JOIN StoreMaster S ON S.StoreID=I.StoreID WHERE InventoryNo=@inventoryno;";
        queryString += "SELECT InvSerialID,InventoryNo,ItemCode,SerialNum,MfrSerialNum,Convert(Varchar, MfrDate,103)AS MfrDate, Convert(Varchar, ExpireDate,103) AS ExpireDate,Convert(Varchar,MfrWarantyStartDt,103) AS MfrWarantyStartDt, Convert(Varchar,MfrWarantyEndDt,103) AS MfrWarantyEndDt,Manufacturer,MakeType,Convert(Varchar,PurchaseDate,103) AS PurchaseDate,"
            + "ScanDoc,RefGRPONo,InvoiceNo,Convert(Varchar,InvoiceDate,103) AS InvoiceDate,Remarks,ItemStatus,ModelNo,ConfigDetail,RAM FROM InventorySerial WHERE InventoryNo=@inventoryno and SerialCheck=0";

        System.Data.IDbCommand dbCommand = new System.Data.SqlClient.SqlCommand();
        dbCommand.CommandText = queryString;
        dbCommand.Connection = dbConnection;

        System.Data.IDataParameter dbParam = new System.Data.SqlClient.SqlParameter();
        dbParam.ParameterName = "@inventoryno";
        dbParam.Value = inventNo;
        dbParam.DbType = System.Data.DbType.Int32;
        dbCommand.Parameters.Add(dbParam);

        System.Data.IDbDataAdapter dataAdapter = new System.Data.SqlClient.SqlDataAdapter();
        dataAdapter.SelectCommand = dbCommand;
        System.Data.DataSet dataSet = new System.Data.DataSet();
        dataAdapter.Fill(dataSet);
        return dataSet;
    }
}
