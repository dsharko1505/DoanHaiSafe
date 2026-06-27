using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_User_SystemLogs : System.Web.UI.Page
{
    User busnguoidung = new User();
    SystemLog buslogs = new SystemLog();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            LoadUsers();
            PopulateControls();
        }
    }

    private void LoadUsers()
    {
        List<User> nguoidung = busnguoidung.LayTatCa().OrderBy(b => b.Username).ToList();
        ddlUsers.DataTextField = "Username";
        ddlUsers.DataValueField = "ID";
        ddlUsers.DataSource = nguoidung;
        ddlUsers.DataBind();
    }

    private void PopulateControls()
    {
        string id = Request.QueryString["ID"] ?? "";
        string firstPage;
        string pageFormat;
        int PageSize = 50;
        string pageCurrent = Request.QueryString["Page"] ?? "1";
        List<SystemLog> logs;
        if (id != "")
        {
            id = Encode.Decrypt(id);
            User user = busnguoidung.LayTheoID(Convert.ToInt32(id));
            lbTitleSmall.Text = "Lọc nhật ký theo tài khoản: " + busnguoidung.LayTheoID(Convert.ToInt32(id)).Username;
            logs = buslogs.LayTheoNguoiDung(user.Username);
            firstPage = Link.SystemLogs_OfUser(Convert.ToInt32(id));
            pageFormat = Link.SystemLogs_OfUser(Convert.ToInt32(id), "{0}");

        }
        else
        {
            logs = buslogs.LayTatCa();
            firstPage = Link.SystemLogs();
            pageFormat = Link.SystemLogs("{0}");
        }

        repLogs.DataSource = logs.Skip((Convert.ToInt32(pageCurrent) - 1) * PageSize).Take(PageSize);
        repLogs.DataBind();

        Pager.ShowPages(pageCurrent, logs.Count, firstPage, pageFormat);
    }

    private bool CheckAccess()
    {
        bool result = true;
        if (Session["UserID"] == null)
            Response.Redirect(Link.Login());
        else
        {
            int id = Convert.ToInt32(Session["UserID"].ToString());
            User_Permission busquyen = new User_Permission();
            if (!busquyen.KiemTraQuyenHan(id, "System"))
                Response.Redirect(Link.NoPermission());
        }
        return result;
    }

    protected void ddlUsers_SelectedIndexChanged(object sender, EventArgs e)
    {
        int id = Convert.ToInt32(ddlUsers.SelectedValue);
        Response.Redirect(Link.SystemLogs_OfUser(id));
    }
}