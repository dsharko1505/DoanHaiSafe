using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_User_Users : System.Web.UI.Page
{
    User busnguoidung = new User();
    UserGroup busnhomnguoidung = new UserGroup();
    Permission busquyenhan = new Permission();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            LoadUserGroups();
            PopulateControls();
            if (Request.QueryString["result"] == "1")
                lbResult.Text = "Thêm mới tài khoản thành công !";
            if (Request.QueryString["result"] == "2")
                lbResult.Text = "Cập nhật tài khoản thành công !";
        }
    }

    private void LoadUserGroups()
    {
        List<UserGroup> dsPhong = busnhomnguoidung.LayTatCa().OrderBy(b => b.Order).ToList();
        foreach (var phong in dsPhong)
        {
            ddlUserGroups.Items.Add(new ListItem(phong.Name, phong.ID.ToString()));
            List<UserGroup> dsBan = busnhomnguoidung.LayTheoParent(phong.ID).OrderBy(b => b.Order).ToList();
            foreach (var ban in dsBan)
                ddlUserGroups.Items.Add(new ListItem("-- " + ban.Name, ban.ID.ToString()));
        }
    }

    private bool CheckAccess()
    {
        bool result = true;
        if (Session["UserID"] == null)
            Response.Redirect(Link.Login());
        else
        {
            int id = Convert.ToInt32(Session["UserID"].ToString());
            
            if (!busquyenhan.KiemTraNhieuQuyen(id, "EditUser,EditUserPermission"))
                Response.Redirect(Link.NoPermission());
        }
        return result;
    }

    protected string ShowData(object user, string text)
    {
        User data = user as User;
        string result = "<span class=\"text-dark\">";
        if (data.Status == 0)
            result = "<span class=\"text-danger\">";
        else if (busquyenhan.DemTheoNguoiDung(data.ID) > 0)
            result = "<span class=\"text-primary\">";
        result += text + "</span>";

        return result;
    }

    private void PopulateControls()
    {
        lbtRefresh.NavigateUrl = Link.Users();
        hplAdd.NavigateUrl = Link.AddUser();
        string key = Request.QueryString["Key"] ?? "";
        string id = Request.QueryString["IDGroup"] ?? "";
        string firstPage;
        string pageFormat;
        int PageSize = Convert.ToInt32(Application["PageSize"]);
        string pageCurrent = Request.QueryString["Page"] ?? "1";
        List<User> users;
        if (key != String.Empty)
        {
            key = Helper.RestoreWhite(key);
            lbTitleSmall.Text = "Kết quả tìm kiếm với từ khóa: " + key;
            users = busnguoidung.LayTatCa()
                        .Where(b => Helper.RejectMarks(b.Fullname).Contains(Helper.RejectMarks(key))).ToList();

            firstPage = Link.Users_Search(key);
            pageFormat = Link.Users_Search(key, "{0}");

        }
        else if (id != "")
        {
            int idgroup = Convert.ToInt32(Encode.Decrypt(id));
            ddlUserGroups.SelectedValue = idgroup.ToString();
            
            lbTitleSmall.Text = "Lọc tài khoản theo phòng ban: " + busnhomnguoidung.LayTheoID(idgroup).Name;
            users = busnguoidung.LayTheoNhom(idgroup).Where(b => b.Status == 1).ToList();
            firstPage = Link.Users_InGroup(idgroup);
            pageFormat = Link.Users_InGroup(idgroup, "{0}");
        } else
            {
                users = busnguoidung.LayTatCa().Where(b => b.Status == 1).ToList();
                firstPage = Link.Users();
                pageFormat = Link.Users("{0}");
            }
        users = users.Where(b => b.Username != null && b.Username != "").ToList();
        repUsers.DataSource = users.Skip((Convert.ToInt32(pageCurrent) - 1) * PageSize).Take(PageSize);
        repUsers.DataBind();
        foreach (RepeaterItem row in repUsers.Items)
        {
            LinkButton lnkStatus = row.FindControl("lnkStatus") as LinkButton;
            HyperLink hplPermission = row.FindControl("hplPermission") as HyperLink;
            Literal ltrPermission = row.FindControl("ltrPermission") as Literal;
            Literal ltrCreateBy = row.FindControl("ltrCreateBy") as Literal;
            User user = busnguoidung.LayTheoID(Convert.ToInt32(lnkStatus.CommandArgument));
            
            hplPermission.Visible = true;
            if (user.TypeID == "Admin")            
                lnkStatus.Visible = false;
            //if((user.TypeID == "Admin" || busquyenhan.KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditUserPermission")) &&
            //    user.TypeID != "GD" && user.TypeID != "PGD")
            //    hplPermission.Visible = true;
            if (user.CreateDate != null)
            {
                //ltrCreateBy.Text = "Ngày nhận việc:"
                //    + Convert.ToDateTime(user.CreateDate).ToString("dd/MM/yyyy");
            }
            string textpermission = "";
            List<Permission> listquyen = busquyenhan.LayTheoNguoiDung(user.ID);
            if (listquyen.Count == busquyenhan.LayTatCa().Count)
                textpermission = "Được toàn quyền sử dụng hệ thống.";
            else
                for (int i = 0; i < listquyen.Count; i++)
                {
                    if (i > 0)
                        textpermission += ", ";
                    if (i > 5)
                    {
                        textpermission += "...";
                        break;
                    }
                    textpermission += busquyenhan.LayTenQuyen(listquyen[i].ID);
                }
            ltrPermission.Text = textpermission;
        }
        if (users.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy kết quả nào !";
            lbMessage.CssClass = "text-warning icon";
        }
        Pager.ShowPages(pageCurrent, users.Count, firstPage, pageFormat);
    }

    protected void repUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "UpdateStatus")
        {
            User data = busnguoidung.LayTheoID(Convert.ToInt32(e.CommandArgument.ToString()));

            if (data.Status == 1)
            {
                busnguoidung.SuaTrangThai(data.ID, 0);
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Bỏ khóa tài khoản: " + data.Username);
            }
            else
            {
                busnguoidung.SuaTrangThai(data.ID, 1);
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Khóa tài khoản: " + data.Username);
            }

            PopulateControls();
        }
        if (e.CommandName == "ResetPassword")
        {
            User data = busnguoidung.LayTheoID(Convert.ToInt32(e.CommandArgument.ToString()));
            if (data.Status == 1)
                busnguoidung.SuaMatKhau(data.ID, Application["UpdatePassword"].ToString());
            else busnguoidung.SuaTrangThai(data.ID, 1);
            PopulateControls();
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string idcheck = Request.Form["table_records"] ?? "";
        if (idcheck != String.Empty)
        {
            string[] listID = idcheck.Split(',');
            List<string> idnodelete = new List<string>();
            List<string> iddelete = new List<string>();
            if (listID.Count() > 0)
                for (int i = 0; i < listID.Count(); i++)
                {
                    if (listID[i] != String.Empty)
                    {
                        User user = busnguoidung.LayTheoID(Convert.ToInt32(listID[i]));
                        bool result = busnguoidung.Xoa(user.ID);
                        if (!result)
                            idnodelete.Add(user.Username);
                        else iddelete.Add(user.Username);
                    }
                }
            else
            {
                User user = busnguoidung.LayTheoID(Convert.ToInt32(idcheck));
                bool result = busnguoidung.Xoa(user.ID);
                if (!result)
                    idnodelete.Add(user.Username);
                else iddelete.Add(user.Username);
            }
            if (idnodelete.Count > 0)
            {
                string message = "Không xóa được tài khoản: ";
                for (int i = 0; i < idnodelete.Count; i++)
                {
                    if (i > 0 && i < idnodelete.Count)
                        message += ", ";
                    message += idnodelete[i];
                }
                message += " vì đã phân quyền, hoặc đã chịu trách nhiệm chính cho công việc, văn bản.";
                lbMessage.Text = message;
                lbMessage.CssClass = "text-warning icon";
            }
            else
            {
                lbMessage.Text = "Đã xóa tất cả tài khoản được chọn !";
                lbMessage.CssClass = "text-success";
            }
            if (iddelete.Count > 0)
            {
                string message = "Xóa tài khoản: ";
                for (int i = 0; i < iddelete.Count; i++)
                {
                    if (i > 0 && i < iddelete.Count)
                        message += ", ";
                    message += iddelete[i]; ;
                }
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), message);
            }
            PopulateControls();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            Response.Redirect(Link.Users_Search(txtSearch.Text));
    }

    protected void ddlUserGroups_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddlUserGroups.SelectedValue != "0")
            Response.Redirect(Link.Users_InGroup(Convert.ToInt32(ddlUserGroups.SelectedValue)));
        else
            Response.Redirect(Link.Users());
    }
    
}