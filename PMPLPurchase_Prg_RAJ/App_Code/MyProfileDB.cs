using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Summary description for MyProfileDB
/// </summary>
public class MyProfileDB
{
	public MyProfileDB()
	{
		//
	}

    /// <summary>
    /// To authenticate user
    /// </summary>
    /// <param name="loginId"></param>
    /// <param name="loginPwd"></param>
    /// <returns></returns>
    public static MyProfile AuthenticateUser(Hashtable ht)
    {
        MyProfile myProfile = new MyProfile();
        using (SqlConnection con = new SqlConnection(Constants.conString))
        {
            SqlCommand cmd = new SqlCommand("Authenticate_User", con);
            cmd.CommandType = CommandType.StoredProcedure;
            // Login ID
            cmd.Parameters.Add("@LoginName", SqlDbType.VarChar, 30);
            cmd.Parameters["@LoginName"].Value = ht["uid"].ToString();
            // Password
            cmd.Parameters.Add("@Password", SqlDbType.VarChar, 100);
            //cmd.Parameters["@Password"].Value = SimpleHash.encryptPassword(ht["pswd"].ToString());
            cmd.Parameters["@Password"].Value = ht["pswd"].ToString();
            // Output
            cmd.Parameters.Add("@Success", SqlDbType.TinyInt);
            cmd.Parameters["@Success"].Direction = ParameterDirection.Output;
            //
            SqlDataAdapter daUser = new SqlDataAdapter(cmd);
            DataTable dtUser = new DataTable();
            // Fill the dataset
            daUser.Fill(dtUser);
            int success = Convert.ToInt32(cmd.Parameters["@Success"].Value);
            //string ss = SimpleHash.decryptPassword(dtUser.Rows[0]["Password"].ToString().Trim());
            if (success == 1)
            {
                if (dtUser.Rows.Count == 1)
                {
                    myProfile.UserID = Convert.ToInt32(dtUser.Rows[0]["UserID"].ToString().Trim());
                    myProfile.LoginName = dtUser.Rows[0]["LoginName"].ToString().Trim();
                    myProfile.RoleID = dtUser.Rows[0]["RoleID"].ToString();
                  //  myProfile.RoleName = dtUser.Rows[0]["RoleName"].ToString();
                    myProfile.EmpCode = dtUser.Rows[0]["EmpCode"].ToString().Trim();
                    myProfile.EmpName = dtUser.Rows[0]["EmpName"].ToString();
                    myProfile.EmailId = dtUser.Rows[0]["EmailID"].ToString();
                    myProfile.DeptId = dtUser.Rows[0]["DeptID"].ToString();
                    myProfile.ViewRequest = dtUser.Rows[0]["ViewRequest"].ToString();
                    myProfile.FullName = dtUser.Rows[0]["FullName"].ToString().Trim();
                }
                myProfile.Status = success;
            }
            else
            {
                //
                myProfile.Status = success;
            }
        }
        return myProfile;
    }
}
