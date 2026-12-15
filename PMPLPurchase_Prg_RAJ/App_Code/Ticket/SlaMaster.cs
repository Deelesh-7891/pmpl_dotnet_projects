using System;

/// <summary>
/// Summary description for SlaMaster
/// </summary>
public class SlaMaster
{
    public int SLAId { get; set; }
    public string SLAName { get; set; }
    public string SLADesc { get; set; }
    public int RespTimeD { get; set; }
    public int RespTimeH { get; set; }
    public int RespTimeM { get; set; }
    public int ResoTimeD { get; set; }
    public int ResoTimeH { get; set; }
    public int ResoTimeM { get; set; }
    public bool Irresp_OpHrs { get; set; }
    public bool RespL1Escal { get; set; }
    public int RespL1EscalTo { get; set; }
    public bool RespL1EscalBA { get; set; }
    public int RespL1EscalDays { get; set; }
    public int RespL1EscalHrs { get; set; }
    public int RespL1EscalMins { get; set; }
    public bool ResoL1Escal { get; set; }
    public int ResoL1EscalTo { get; set; }
    public bool ResoL1EscalBA { get; set; }
    public int ResoL1EscalDays { get; set; }
    public int ResoL1EscalHrs { get; set; }
    public int ResoL1EscalMins { get; set; }
    public bool ResoL2Escal { get; set; }
    public int ResoL2EscalTo { get; set; }
    public bool ResoL2EscalBA { get; set; }
    public int ResoL2EscalDays { get; set; }
    public int ResoL2EscalHrs { get; set; }
    public int ResoL2EscalMins { get; set; }
    public bool ResoL3Escal { get; set; }
    public int ResoL3EscalTo { get; set; }
    public bool ResoL3EscalBA { get; set; }
    public int ResoL3EscalDays { get; set; }
    public int ResoL3EscalHrs { get; set; }
    public int ResoL3EscalMins { get; set; }
    public bool ResoL4Escal { get; set; }
    public int ResoL4EscalTo { get; set; }
    public bool ResoL4EscalBA { get; set; }
    public int ResoL4EscalDays { get; set; }
    public int ResoL4EscalHrs { get; set; }
    public int ResoL4EscalMins { get; set; }
    public int RunOrder { get; set; }
    public int CatID { get; set; }
    public int DeptID { get; set; }
    public int LevelID { get; set; }
    public int Priority { get; set; }
    public int UserID { get; set; }
    public string Operator { get; set; }
    public int TransBy { get; set; }

    public SlaMaster()
    {
        this.SLAId = 0;
        this.SLAName = string.Empty;
        this.SLADesc = string.Empty;
        this.RespTimeD = 0;
        this.RespTimeH = 0;
        this.RespTimeM = 0;
        this.ResoTimeD = 0;
        this.ResoTimeH = 0;
        this.ResoTimeM = 0;
        this.Irresp_OpHrs = false;
        this.RespL1Escal = false;
        this.RespL1EscalTo = 0;
        this.RespL1EscalBA = false;
        this.RespL1EscalDays = 0;
        this.RespL1EscalHrs = 0;
        this.RespL1EscalMins = 0;
        this.ResoL1Escal = false;
        this.ResoL1EscalTo = 0;
        this.ResoL1EscalBA = false;
        this.ResoL1EscalDays = 0;
        this.ResoL1EscalHrs = 0;
        this.ResoL1EscalMins = 0;
        this.ResoL2Escal = false;
        this.ResoL2EscalTo = 0;
        this.ResoL2EscalBA = false;
        this.ResoL2EscalDays = 0;
        this.ResoL2EscalHrs = 0;
        this.ResoL2EscalMins = 0;
        this.ResoL3Escal = false;
        this.ResoL3EscalTo = 0;
        this.ResoL3EscalBA = false;
        this.ResoL3EscalDays = 0;
        this.ResoL3EscalHrs = 0;
        this.ResoL3EscalMins = 0;
        this.ResoL4Escal = false;
        this.ResoL4EscalTo = 0;
        this.ResoL4EscalBA = false;
        this.ResoL4EscalDays = 0;
        this.ResoL4EscalHrs = 0;
        this.ResoL4EscalMins = 0;
        this.RunOrder = 0;
        this.CatID = 0;
        this.DeptID = 0;
        this.LevelID = 0;
        this.Priority = 0;
        this.UserID = 0;
        this.Operator = string.Empty;
        TransBy = 0;
    }
}
public class SlaRules
{
    public int RuleID { get; set; }
    public string SLAName { get; set; }
    public string Crit_Name { get; set; }
    public string Crit_Value { get; set; }
    public string Crit_Op { get; set; }

    public SlaRules()
    {
        RuleID = 0;
        SLAName = string.Empty;
        Crit_Name = string.Empty;
        Crit_Value = string.Empty;
        Crit_Op = string.Empty;
    }
}
