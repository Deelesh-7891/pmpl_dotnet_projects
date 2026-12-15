using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Summary description for GenericMethods
/// </summary>
public class GenericMethods
{
	public GenericMethods()
	{
		//
	}
    public static List<T> GetListFromDB<T>(string sqlQry) where T : ICreatable, new()
    {
        List<T> results = new List<T>();
        using (SqlConnection con = new SqlConnection(Constants.conString))
        {
            SqlCommand cmd = new SqlCommand(sqlQry, con);
            cmd.CommandType = CommandType.Text;
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            while (sdr.Read())
            {
                T newObj = new T();
                newObj.Create(sdr);
                results.Add(newObj);
            }
        }
        return results;
    }
}
public interface ICreatable
{
    void Create(SqlDataReader sdr);
}
