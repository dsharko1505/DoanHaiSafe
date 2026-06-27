using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using SystemControl.ClassDB;
using SystemControl.Connect;

/// <summary>
/// Summary description for Login
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.ComponentModel.ToolboxItem(false)]
[System.Web.Script.Services.ScriptService]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class Login : System.Web.Services.WebService
{

    [WebMethod]
    public bool KiemTraTenDangNhap(string tendangnhap)
    {
        if ((new User()).KiemTraTenDangNhap(tendangnhap))
            return true;
        return false;
    }
    [WebMethod]
    public string DocSoTien(string sotien)
    {
        int so = 0;
        if (Int32.TryParse(sotien, out so))
        {
            return Helper.ReadMoney(so).Trim();
            
            
        }
        return "";
    }
    [WebMethod(EnableSession = true)]
    public bool KeepSession()
    {        
        return true;
    }
}
