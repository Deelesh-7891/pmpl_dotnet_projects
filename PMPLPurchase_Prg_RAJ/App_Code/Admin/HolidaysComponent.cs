using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for HolidaysComponent
/// </summary>
public class HolidaysComponent
{
	public HolidaysComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Holidays data
    /// </summary>
    /// <returns></returns>
    public List<Holidays> GetHolidaysData()
    {
        List<Holidays> holidayslist = new List<Holidays>();
        DataSet ds =HolidaysDB.GetHoliData();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int holiid = Convert.ToInt32(row["HoliID"]);
            int locid = Convert.ToInt32(row["LocID"].ToString());
            string locname = row["LocName"].ToString();
            string hdate = row["HDate"].ToString();
            string hdesc = row["HDesc"].ToString();
            bool isrecurring =Convert.ToBoolean( row["IsRecurring"].ToString());         
            int status = Convert.ToInt32(row["Status"]);
            holidayslist.Add(new Holidays(holiid, locid,locname, hdate, hdesc, isrecurring,status));
        }
        return holidayslist;
    }
    /// <summary>
    /// To retireve holiday data by holiid
    /// </summary>
    /// <param name="Hid"></param>
    /// <returns></returns>
    public List<Holidays> GetHolidaysData(int Hid)
    {
        List<Holidays> Holidaylist = new List<Holidays>();
        DataSet ds =HolidaysDB.GetHoliData(Hid);
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            int holiid = Convert.ToInt32(row["HoliID"]);
            int locid =Convert.ToInt32( row["LocID"].ToString());
            string locname = row["LocName"].ToString();
            string hdate = row["HDate"].ToString();
            string hdesc = row["HDesc"].ToString();
            bool isrecurring =Convert.ToBoolean( row["IsRecurring"].ToString());
            int status = Convert.ToInt32(row["Status"]);
            Holidaylist.Add(new Holidays(holiid, locid,locname, hdate, hdesc, isrecurring, status));
        }
        return Holidaylist;
    }
    /// <summary>
    /// To add/update holiday
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateHoli(Holidays a)
    {
        return HolidaysDB.AddUpdateHoliday(a);
    }
    /// <summary>
    /// To update holiday status
    /// </summary>
    /// <param name="htholi"></param>
    /// <returns></returns>
    public static int SetHoliStatus(Hashtable htholi)
    {
        return HolidaysDB.SetHolidaysStatus(htholi);
    }
    public int Delete_Holidays(int holiID)
    {
        return HolidaysDB.DeleteHoliday(holiID);
    }
}


