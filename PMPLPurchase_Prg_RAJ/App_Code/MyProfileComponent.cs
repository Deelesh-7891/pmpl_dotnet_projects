using System;
using System.Collections;

/// <summary>
/// Summary description for MyProfileComponent
/// </summary>
public class MyProfileComponent
{
	public MyProfileComponent()
	{
		//
	}

    public static MyProfile AuthenticateUser(Hashtable ht)
    {
        MyProfile myProfile = MyProfileDB.AuthenticateUser(ht);
        return myProfile;
    }
}
