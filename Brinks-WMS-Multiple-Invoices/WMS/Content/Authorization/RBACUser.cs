using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

public static class RBACUser
{
    

    public static bool HasPermission(this ControllerBase controller, string requiredPermission)
    {
        string[] Permission = new string[8];
        List<string> list = new List<string>();

        bool bFound = false;
        string[] splittedPermission = SessionParam.Permission.Split(',');
        foreach (string permission in splittedPermission)
        {
            if (permission.ToUpper() == requiredPermission.ToUpper()) {
                bFound = true;
            }
        }
        return bFound;
    }   

}
