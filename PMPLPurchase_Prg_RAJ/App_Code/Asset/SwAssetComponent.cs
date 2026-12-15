using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for SwAssetComponent
/// </summary>
public class SwAssetComponent
{
	public SwAssetComponent()
	{
		//
	} 
    /// <summary>
    /// To retireve SwAsset data by ProdID
    /// </summary>
    /// <param name="ProdID"></param>
    /// <returns></returns>
    //public List<SwAsset> GetProdIDData(int prodid)
    //{
    //    List<SwAsset> swassetlist = new List<SwAsset>();
    //    DataSet ds =SwAssetDB.GetSwAssetData(prodid);
    //    foreach (DataRow row in ds.Tables[0].Rows)
    //    {
    //        int prodId = Convert.ToInt32(row["ProdID"]);
    //        string vendname = Convert.ToString(row["VendName"]);
    //        string prodname = row["ProdName"].ToString();
    //        string proddesc = row["ProdDesc"].ToString();
    //        string version = row["Version"].ToString();
    //        string swtype = row["SwType"].ToString();
    //        int nolicense =Convert.ToInt32(row["No_License"]);
    //        int noinstallation = Convert.ToInt32(row["No_Installation"]);       

            
    //        int status = Convert.ToInt32(row["Status"]);
    //       swassetlist.Add(new SwAsset(prodId,vendname, prodname, proddesc, version, swtype, nolicense, noinstallation, status));
    //    }
    //    return swassetlist;
    //}
    /// <summary>
    /// To get software license details
    /// </summary>
    /// <param name="prodId"></param>
    /// <returns></returns>
    public List<SwLicense> GetSwLicenseData(int prodId)
    {
        List<SwLicense> SwLicenselist = new List<SwLicense>();
        DataSet ds = SwAssetDB.GetSwLisenceData(prodId);
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int swLicId = Convert.ToInt32(row["SwLicID"].ToString());
            int vendId = Convert.ToInt32(row["VendID"].ToString());
            string vendName = row["VendName"].ToString();
            int nolicense = Convert.ToInt32(row["No_License"]);
            string purchaseDate = row["PurchDate"].ToString();
            string expDate = row["ExpDate"].ToString();
            string renewDate = row["RenewDate"].ToString();
            int isExpired = Convert.ToInt32(row["Status"].ToString());
            SwLicenselist.Add(new SwLicense(swLicId, vendId, vendName, nolicense, purchaseDate, expDate, renewDate, isExpired));
        }
        return SwLicenselist;
    }
    public DataSet GetSwLicenseDetails(int prodId, string sortExpression)
    {
        DataSet ds = SwAssetDB.GetSwLisenceDetails(prodId, sortExpression);
        return ds;
    }
    /// <summary>
    /// To add/update SwAsset
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddSwAsset(SwAsset a, SwLicense b)
    {
        return SwAssetDB.AddSwAsset(a,b); 
    }
    public int UpdateSwAsset(SwAsset a)
    {
        return SwAssetDB.UpdateSwAsset(a);
    }
    public int RenewAsset(SwLicense b)
    {
        return SwAssetDB.RenewSwAsset(b);
    }
    /// <summary>
    /// To Update SwAsset Status
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int Status_SWAsset(SwAsset a)
    {
        return SwAssetDB.Status_SWAsset(a);
    }
}
