using System;


/// <summary>
/// Summary description for WorkingHours
/// </summary>
public class WorkingHours
{
    #region WorkingHours properties
   // public int WHID { get; set; }
    public int LocID { get; set; }
    public bool Wt24hrs { get; set; }
    public  int WtStartTimeHH { get; set; }
    public int WtStartTimeMM { get; set; }
    public int WtEndTimeHH { get; set; }
    public int WtEndTimeMM { get; set; }
    public bool WdMon { get; set; }
    public bool WdTue { get; set; }
    public bool WdWed { get; set; }
    public bool WdThu { get; set; }
    public bool WdFri { get; set; }
    public bool WdSat { get; set; }
    public bool WdSun { get; set; }
    #endregion
	public WorkingHours()
	{
        //WHID = 0;
        LocID = 0;
        Wt24hrs =false;
        WtStartTimeHH = 0;
        WtStartTimeMM = 0;
        WtEndTimeHH = 0;
        WtEndTimeMM = 0;
        WdMon = false;
        WdTue = false;
        WdWed = false;
        WdThu = false;
        WdFri = false;
        WdSat = false;
        WdSun = false;
   	}
    public WorkingHours(int locid, bool wt24hrs, int wtstarttimeHH, int wtstarttimeMM, int wtendtimeHH, int wtendtimeMM, bool wdmon, bool wdtue, bool wdwed, bool wdthu, bool wdfri, bool wdsat, bool sun)
    {
        //WHID =whid;
        LocID =locid;
        Wt24hrs =wt24hrs;
        WtStartTimeHH =wtstarttimeHH;
        WtStartTimeMM =wtstarttimeMM;
        WtEndTimeHH =wtendtimeHH;
        WtEndTimeMM =wtendtimeMM;
        WdMon =wdmon ;
        WdTue =wdtue;
        WdWed =wdwed;
        WdThu =wdthu;
        WdFri =wdfri;
        WdSat =wdsat;
        WdSun =WdSun;     
    }
}
