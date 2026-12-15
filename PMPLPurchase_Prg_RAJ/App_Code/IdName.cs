using System;
using System.Data.SqlClient;

/// <summary>
/// Summary description for IdName
/// </summary>
public class IdName : ICreatable
{
    public string Id { get; set; }
    public string Name { get; set; }

    public void Create(SqlDataReader sdr)
    {
        this.Id = Convert.ToString(sdr["Id"]);
        this.Name = Convert.ToString(sdr["Name"]);
    }
    public IdName()
    {
        this.Id = "0";
        this.Name = string.Empty;
    }
    public IdName(string id, string name)
    {
        this.Id = id;
        this.Name = name;
    }
}
