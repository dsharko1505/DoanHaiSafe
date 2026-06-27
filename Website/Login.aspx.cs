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

public partial class Login : System.Web.UI.Page
{    
    User busUser = new User();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            
            PopulateControls();            
        }
    }

    private void PopulateControls()
    {
        if (!(new HostKey()).CheckKey(HttpContext.Current.Request.Url.Host))
            Response.Redirect("/BlankPage.aspx");

        // Tắt tự động đăng nhập bằng cookie để luôn phải đăng nhập lại
        // if (Session["UserID"] == null)
        //     CheckCookie();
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

                    if (Request.UrlReferrer != null)
                        Response.Redirect(Request.UrlReferrer.ToString());
                    else Response.Redirect(Link.Home());
                }
            }
        }

    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text;
        string password = txtPassword.Text;
        lbMessage.CssClass = "text-danger icon";
        
        if ((new User()).KiemTraDangNhap(username, password))
        {
            User nguoidung = busUser.LayThongTin(username);
            if (nguoidung.Status != 1)
                lbMessage.Text = "Tài khoản này đã bị khóa !";
            else
            {
                SetSession(nguoidung);
                if (ckbRemember.Checked)
                {
                    HttpCookie UserLogin = new HttpCookie("UserLogin");
                    UserLogin.Values.Add("Username", username);
                    UserLogin.Values.Add("Password", password);
                    UserLogin.Expires = DateTime.Now.AddDays(7d);
                    Response.Cookies.Add(UserLogin);
                }
                if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday && // sẽ tối ưu tiếp tục
                    Convert.ToInt32(DateTime.Now.ToString("HH")) >= 18 && Convert.ToInt32(DateTime.Now.ToString("HH")) <= 5
                     && Session["TypeID"].ToString() != "GD")
                    lbMessage.Text = "Ngoài giờ đăng nhập hệ thống !";
                else                
                Response.Redirect(Link.Home());
                                   
            }
        }
        else
            lbMessage.Text = "Kiểm tra lại thông tin đăng nhập !";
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
                // Check proxied IP address
                if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
                    return host += HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] + " via " +
                        HttpContext.Current.Request.UserHostAddress;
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

        long result = (new SystemLog()).ThemVaXoaNeuQuaLon(nhatky, Convert.ToInt32(Application["LimitSystemLog"].ToString()));

        return result;
    }
    
}