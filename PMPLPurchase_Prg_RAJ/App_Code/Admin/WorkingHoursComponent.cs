using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Summary description for WorkingHoursComponent
/// </summary>
public class WorkingHoursComponent
{
	public WorkingHoursComponent()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    /// <summary>
    /// To retrieve all Workinghours data
    /// </summary>
    /// <returns></returns>
    public List<WorkingHours> GetWorkHourData()
    {
        List<WorkingHours> workhourlist = new List<WorkingHours>();
        DataSet ds =WorkingHoursDB.GetWorkingHoursData();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
            //int whid = Convert.ToInt32(row["WHID"]);
            int locid = Convert.ToInt32( row["LocID"].ToString());
            bool wt24hrs =Convert.ToBoolean( row["Wt24hrs"].ToString());
           int wtstarttimthh =Convert.ToInt32( row["WtStartTimeHH"].ToString());
           int wtstarttimemm =Convert.ToInt32( row["WtStartTimeMM"].ToString());
           int wtendtimehh =Convert.ToInt32( row["WtEndTimeHH"].ToString());
           int wtendtimemm =Convert.ToInt32( row["WtEndTimeMM"].ToString());

            bool wdmon =Convert.ToBoolean(row["WdMon"].ToString());
            bool wdtue =Convert.ToBoolean(  row["WdTue"].ToString());
            bool wdwed =Convert.ToBoolean(  row["WdWed"].ToString());
            bool wdthu =Convert.ToBoolean(  row["WdThu"].ToString());
            bool wdfri =Convert.ToBoolean(  row["WdFri"].ToString());
            bool wdsat =Convert.ToBoolean(  row["WdSat"].ToString());
            bool wdsun =Convert.ToBoolean(  row["WdSun"].ToString());
                      
            workhourlist.Add(new WorkingHours(locid, wt24hrs, wtstarttimthh, wtstarttimemm, wtendtimehh, wtendtimemm, wdmon, wdtue, wdwed, wdthu, wdfri, wdsat,wdsun));
        }
        return workhourlist;
    }
    /// <summary>
    /// To add/update Workinghours data
    /// </summary>
    /// <param name="a"></param>
    /// <returns></returns>
    public int AddUpdateworkHour(WorkingHours a)
    {
        return WorkingHoursDB.AddUpdateWorkingHours(a);
    }
    /// <summary>
    /// To retireve workhour data by locid
    /// </summary>
    /// <param name="locid"></param>
    /// <returns></returns>
    public List<WorkingHours> GetWorkHoursData(int Lid)
    {
        List<WorkingHours> WorkHourslist = new List<WorkingHours>();
        DataSet ds =WorkingHoursDB.GetWorkingHoursData();
        foreach (DataRow row in ds.Tables[0].Rows)
        {
           // int whid = Convert.ToInt32(row["WHID"]);
            int locid = Convert.ToInt32(row["LocID"].ToString());
            bool wt24hrs = Convert.ToBoolean(row["Wt24hrs"].ToString());
            int wtstarttimthh =Convert.ToInt32( row["WtStartTimeHH"].ToString());
            int wtstarttimemm =Convert.ToInt32( row["WtStartTimeMM"].ToString());
            int wtendtimehh =Convert.ToInt32( row["WtEndTimeHH"].ToString());
            int wtendtimemm =Convert.ToInt32( row["WtEndTimeMM"].ToString());

            bool wdmon =Convert.ToBoolean( row["WdMon"].ToString());
            bool wdtue =Convert.ToBoolean( row["WdTue"].ToString());
            bool wdwed =Convert.ToBoolean( row["WdWed"].ToString());
            bool wdthu = Convert.ToBoolean(row["WdThu"].ToString());
            bool wdfri =Convert.ToBoolean( row["WdFri"].ToString());
            bool wdsat =Convert.ToBoolean( row["WdSat"].ToString());
            bool wdsun =Convert.ToBoolean( row["WdSun"].ToString());

            WorkHourslist.Add(new WorkingHours(locid, wt24hrs, wtstarttimthh, wtstarttimemm, wtendtimehh, wtendtimemm, wdmon, wdtue, wdwed, wdthu, wdfri, wdsat,wdsun));
        }
        return WorkHourslist;
    }  
}


