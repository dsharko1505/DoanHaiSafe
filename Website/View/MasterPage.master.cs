using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Class;
using SystemControl.Connect;
using System.Text.RegularExpressions;

public partial class View_MasterPage : System.Web.UI.MasterPage
{
    User busUser = new User();

    protected void Page_Load(object sender, EventArgs e)
    {
        // KIỂM TRA BẢO MẬT: Bắt buộc phải đăng nhập mới được vào trang
        if (Session["UserID"] == null)
        {
            // 1. Kiểm tra xem trước đó người dùng có lưu Cookie "Nhớ mật khẩu" không
            CheckCookie();

            // 2. Nếu check Cookie xong mà vẫn không có Session -> Đích thị là chưa đăng nhập!
            if (Session["UserID"] == null)
            {
                // Lập tức đá văng ra trang Login
                Response.Redirect("~/Login.aspx");
            }
        }
    }

    private void CheckCookie()
    {
        HttpCookie UserLogin = Request.Cookies["UserLogin"];
        if (UserLogin != null)
        {
            string username = UserLogin.Values["Username"].ToString();
            string password = UserLogin.Values["Password"].ToString();

            if ((new User()).KiemTraDangNhap(username, password))
            {
                User nguoidung = busUser.LayThongTin(username);
                if (nguoidung.Status == 1)
                {
                    SetSession(nguoidung);

                    UserLogin.Expires = DateTime.Now.AddDays(7d);
                    Response.Cookies.Add(UserLogin);
                }
            }
        }
    }

    private void SetSession(User nguoidung)
    {
        Session["UserID"] = nguoidung.ID;
        Session["Username"] = nguoidung.Username;
        Session["Fullname"] = nguoidung.Fullname;
        Session["Avatar"] = nguoidung.Avatar;
        Session["IPAddress"] = GetIPAddress();
        Session["TypeID"] = nguoidung.TypeID ?? "";
        Session["IsAdmin"] = nguoidung.TypeID == "Admin" ? true : false;
        Session["IDSystemLog"] = ThemHanhDong("Đăng nhập hệ thống.").ToString();
    }

    protected string GetIPAddress()
    {
        try
        {
            string host = "";
            if (System.ServiceModel.OperationContext.Current != null)
            {
                var endpoint = OperationContext.Current.IncomingMessageProperties[RemoteEndpointMessageProperty.Name] as RemoteEndpointMessageProperty;
                return endpoint.Address;
            }
            if (System.Web.HttpContext.Current != null)
            {
                if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
                    return host += HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] + " via " + HttpContext.Current.Request.UserHostAddress;
                else
                    return host += HttpContext.Current.Request.UserHostAddress;
            }
        }
        catch { }
        return "Unknown";
    }

    private long ThemHanhDong(string hanhdong)
    {
        SystemLog nhatky = new SystemLog();
        nhatky.Username = Session["Username"].ToString();
        nhatky.IDAddress = Session["IPAddress"].ToString();
        nhatky.Action = hanhdong;
        nhatky.Time = DateTime.Now;

        return (new SystemLog()).ThemVaXoaNeuQuaLon(nhatky, Convert.ToInt32(Application["LimitSystemLog"].ToString()));
    }
}