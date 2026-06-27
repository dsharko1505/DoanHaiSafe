using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_User_UserGroups : System.Web.UI.Page
{
    UserGroup busnhomnguoidung = new UserGroup();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            PopulateControls();
            if (Request.QueryString["result"] == "1")            
                lbResult.Text = "Thêm mới phòng ban thành công !";
            if (Request.QueryString["result"] == "2")
                lbResult.Text = "Cập nhật phòng ban thành công !";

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
            Permission busquyen = new Permission();
            if (!busquyen.KiemTraQuyenHan(id, "EditUserGroup"))
                Response.Redirect(Link.NoPermission());
        }
        return result;
    }
    private void PopulateControls()
    {
        string key = Request.QueryString["Key"] ?? "";
        int PageSize = Convert.ToInt32(Application["PageSize"]);
        string pageCurrent = Request.QueryString["Page"] ?? "1";
        List<UserGroup> nhom;
        string firstPage;
        string pageFormat;
        if (key != String.Empty)
        {
            key = Helper.RestoreWhite(key);
            lbTitleSmall.Text = "Kết quả tìm kiếm với từ khóa: " + key;
            nhom = busnhomnguoidung.LayTatCa()
                .Where(b => Helper.RejectMarks(b.Name).Contains(Helper.RejectMarks(key))
                || Helper.RejectMarks(b.Description).Contains(Helper.RejectMarks(key))).ToList();
        }
        else
        {
            nhom = busnhomnguoidung.LayTatCa();
            firstPage = Link.UserGroups();
            pageFormat = Link.UserGroups("{0}");
        }
        repUserGroup.DataSource = nhom.Skip((Convert.ToInt32(pageCurrent) - 1) * PageSize).Take(PageSize);
        repUserGroup.DataBind();
        foreach(RepeaterItem row in repUserGroup.Items)
        {
            Repeater repGroup = row.FindControl("repGroup") as Repeater;
            HiddenField hdfID = row.FindControl("hdfID") as HiddenField;
            repGroup.DataSource = new UserGroup().LayTheoParent(Convert.ToInt32(hdfID.Value));
            repGroup.DataBind();
        }
        firstPage = Link.UserGroups_Search(key);
        pageFormat = Link.UserGroups_Search(key, "{0}");
        Pager.ShowPages(pageCurrent, nhom.Count, firstPage, pageFormat);
        if (nhom.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy kết quả nào !";
            lbMessage.CssClass = "text-warning icon";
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
                        UserGroup group = busnhomnguoidung.LayTheoID(Convert.ToInt32(listID[i]));
                        bool result = busnhomnguoidung.Xoa(group.ID);
                        if (!result)
                            idnodelete.Add(group.Name);
                        else iddelete.Add(group.Name);
                    }
                }
            else
            {
                UserGroup group = busnhomnguoidung.LayTheoID(Convert.ToInt32(idcheck));
                bool result = busnhomnguoidung.Xoa(group.ID);
                if (!result)
                    idnodelete.Add(group.Name);
                else iddelete.Add(group.Name);
            }
            if (idnodelete.Count > 0)
            {
                string message = "Không xóa được phòng ban: ";
                for (int i = 0; i < idnodelete.Count; i++)
                {
                    if (i > 0 && i < idnodelete.Count)
                        message += ", ";
                    message += idnodelete[i];
                }
                message += " vì đã chứa tài khoản.";
                lbMessage.Text = message;
                lbMessage.CssClass = "text-danger icon";
            }
            else
            {
                lbMessage.Text = "Đã xóa tất cả phòng ban được chọn !";
                lbMessage.CssClass = "text-success";
            }

            if (iddelete.Count > 0)
            {
                string message = "Xóa phòng ban: ";
                for (int i = 0; i < iddelete.Count; i++)
                {
                    if (i > 0 && i < iddelete.Count)
                        message += ", ";
                    message += iddelete[i];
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
            Response.Redirect(Link.UserGroups_Search(txtSearch.Text));
    }

    protected void repGroup_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if(e.CommandName == "delete")
        {
            new UserGroup().Xoa(Convert.ToInt32(e.CommandArgument));
            PopulateControls();
        }    
    }
}