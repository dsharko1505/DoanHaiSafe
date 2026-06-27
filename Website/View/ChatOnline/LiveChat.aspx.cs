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
using SystemControl.Connect;

public partial class View_ChatOnline_LiveChat : System.Web.UI.Page
{
    User busUser = new User();
    UserChat busChat = new UserChat();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
        {
            CheckCookie();
        }

        if (Request.QueryString["UserID"] != null && Session["UserID"] != null)
        {
            if (!IsPostBack)
            {
                int userID = Convert.ToInt32(Encode.Decrypt(Request.QueryString["UserID"]));
                this.Title = busUser.LayTheoID(userID).Fullname;                
                tLoadMessage_Tick();
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["UserID"] != null)
        {
            if (txtContent.Text.Trim() != "")
            {
                int userID = Convert.ToInt32(Encode.Decrypt(Request.QueryString["UserID"]));
                UserChat chat = new UserChat();
                chat.FromUserID = Convert.ToInt32(Session["UserID"]);
                if (Request.QueryString["UserID"] != null) 
                    chat.ToUserID = userID;
                
                chat.Content = txtContent.Text;                
                chat.SendTime = DateTime.Now;
                busChat.Them(chat);
                txtContent.Text = "";                           
            }           
        }
        tLoadMessage_Tick();
    }

    protected void tLoadMessage_Tick()
    {
        if (Session["UserID"] != null)
        {
            int userID = Convert.ToInt32(Encode.Decrypt(Request.QueryString["UserID"]));            
            List<UserChat> listChat = busChat.LayTheoIDChatVaTop(Convert.ToInt32(Session["UserID"]), userID,100);
            List<UserChat> listChatUnRead = listChat.Where(b => b.FromUserID == Convert.ToInt32(Session["UserID"]) && b.TimeView == null).ToList();
            List<UserChat> listChatReaded = listChat.Where(b => b.TimeView != null || b.FromUserID != Convert.ToInt32(Session["UserID"])).ToList();
            if (hdfID.Value != null && hdfID.Value != "")
            {
                DateTime Getcurrent = Convert.ToDateTime(hdfID.Value);
                listChatReaded = listChatReaded.Where(b => b.SendTime > Getcurrent).Skip(1).ToList();
            }
            if (listChatReaded.Count > 0)
            {
                ltrMessageList.Text += ChatContent.PrintMessage(listChatReaded, Convert.ToInt32(Session["UserID"]));
                hdfID.Value = listChatReaded[listChatReaded.Count - 1].SendTime.ToString();
            }
            ltrMessageUnread.Text = ChatContent.PrintMessage(listChatUnRead, Convert.ToInt32(Session["UserID"]));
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
                    Session["UserID"] = nguoidung.ID;
                    Session["Username"] = nguoidung.Username;
                    Session["Fullname"] = nguoidung.Fullname;
                    Session["Avatar"] = nguoidung.Avatar;
                    Session["IPAddress"] = GetIPAddress();
                    Session["IsAdmin"] = nguoidung.TypeID == "Admin" ? true : false;
                    Session["IDSystemLog"] = ThemHanhDong("Đăng nhập hệ thống.").ToString();

                    UserLogin.Expires = DateTime.Now.AddDays(7d);
                    Response.Cookies.Add(UserLogin);
                }
            }
        }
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