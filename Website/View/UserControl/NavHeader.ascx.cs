using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_UserControl_NavHeader : System.Web.UI.UserControl
{
    User busUser = new User();
    
    protected void Page_Load(object sender, EventArgs e)
    {                    
        if(!IsPostBack)
        {
            PopulateControls();
            LoadLink();
        }
    }        

    private void PopulateControls()
    {            
        lbFullname.Text = Session["Fullname"].ToString();
        string avatar = "/Uploads/noavatar.jpg";
        if (Session["Avatar"] != null && Session["Avatar"].ToString() != "")
            avatar = Session["Avatar"].ToString();
        imgAvatar.ImageUrl = avatar;
        string ketqua = "";
        List<Message> listnot = (new Message()).LayTheoNguoiDung(Convert.ToInt32(Session["UserID"]), 3);
        foreach (Message item in listnot)
        {
            ketqua += "<li><a><div><strong>" + item.Name + "</strong>";
            if (item.Status == false)
                ketqua += "<span class=\"badge bg-red\">mới</span>";
            ketqua += "</div><span>" + item.Description + "</span></a></li>";            
        }
        ltrCount.Text = (new Message()).DemTheoNguoiDung(Convert.ToInt32(Session["UserID"].ToString()),false).ToString();
        //ltrTest.Text = ketqua;
    }

    private void LoadLink()
    {
        hplProfile.NavigateUrl = Link.Profile();            
        hplPassword.NavigateUrl = Link.ChangePassword();        
        hplChangeAvatar.NavigateUrl = Link.EditAvatar();
    }

    protected void hplLogout_Click(object sender, EventArgs e)
    {
        try
        {
            (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thoát khỏi hệ thống.");
            Session["UserID"] = null;
            Session["Username"] = null;
        }
        catch { }

        HttpCookie UserLogin = Request.Cookies["UserLogin"];
        if (UserLogin != null)
        {
            UserLogin.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(UserLogin);
        }
        Response.Redirect(Link.Login());
    }
}