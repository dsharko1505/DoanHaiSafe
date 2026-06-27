using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Text_ViewTextSelected : System.Web.UI.UserControl
{
    static List<User> dsnd;
    User busnd = new User();
    UserInObject busndinwork = new UserInObject();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadUserGroup();
            LoadDanhSachUser();
        }
    }

    public void RefreshForm()
    {
        lbWorkSelected.Items.Clear();
        LoadDanhSachUser();
        ddlMainMember.Items.Clear();
        ddlMainMember.Items.Add(new ListItem("-- Chọn thành viên --", "0"));
    }

    private void LoadUserGroup()
    {
        lbUserList.Items.Clear();
        List<UserGroup> nhom = (new UserGroup()).LayTatCa().OrderBy(b => b.Order).ToList();
        ddlGroupFillter.DataTextField = "Name";
        ddlGroupFillter.DataValueField = "ID";
        ddlGroupFillter.DataSource = nhom;
        ddlGroupFillter.DataBind();
    }

    private void LoadDanhSachUser()
    {
        dsnd = busnd.LayThanhVien();
        lbUserList.DataTextField = "Fullname";
        lbUserList.DataValueField = "ID";
        lbUserList.DataSource = dsnd.OrderBy(b => b.Fullname);
        lbUserList.DataBind();
    }

    private void LoadMainMember()
    {
        ddlMainMember.Items.Clear();
        ddlMainMember.Items.Add(new ListItem("-- Chọn thành viên --", "0"));
        List<ListItem> users = new List<ListItem>();
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
            users.Add(lbWorkSelected.Items[i]);
        ddlMainMember.DataTextField = "Text";
        ddlMainMember.DataValueField = "Value";
        ddlMainMember.DataSource = users.OrderBy(b => b.Text);
        ddlMainMember.DataBind();
    }

    public List<int> GetData(out int idMain)
    {
        idMain = Convert.ToInt32(ddlMainMember.SelectedValue);
        List<int> result = new List<int>();
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
            result.Add(Convert.ToInt32(lbWorkSelected.Items[i].Value));

        return result;
    }

    public void SetData(Text vanban)
    {
        List<UserInObject> nguoidungl = busndinwork.LayTheoDoiTuong("Text", vanban.ID);
        List<User> users = new List<User>();
        for (int i = 0; i < nguoidungl.Count; i++)
            users.Add(busnd.LayTheoID(nguoidungl[i].UserID));
        lbWorkSelected.DataTextField = "Fullname";
        lbWorkSelected.DataValueField = "ID";
        lbWorkSelected.DataSource = users.OrderBy(b => b.Fullname);
        lbWorkSelected.DataBind();
        LoadMainMember();
        if (vanban.IDUserCreateWork != null)
            ddlMainMember.SelectedValue = vanban.IDUserCreateWork.ToString();
    }

    public bool KiemTraDieuKien(ref string message)
    {
        bool result = true;

        if (lbWorkSelected.Items.Count == 0)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Bạn chưa chọn người xử lý công việc !";
            result = false;
        }
        if (ddlMainMember.SelectedValue == "0")
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Bạn chưa chọn người chịu trách nhiệm chính !";
            result = false;
        }
        return result;
    }

    public int GetIDMainMember()
    {
        return Convert.ToInt32(ddlMainMember.SelectedValue);
    }

    public List<int> GetData()
    {
        List<int> result = new List<int>();
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
            result.Add(Convert.ToInt32(lbWorkSelected.Items[i].Value));

        return result;
    }

    public void ThemNguoiXem(int idWork)
    {
        // Them Danh sach nguoi xu ly cong viec
        List<UserInObject> xuly = new List<UserInObject>();
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
        {
            int iduser = Convert.ToInt32(lbWorkSelected.Items[i].Value);
            //int dem = busndinwork.DemTheoID(iduser, "Work",idWork);
            // Neu nguoi dung da ton tai thi sua vai tro
            //if (dem > 0)
            //busndinwork.SuaVaiTro(iduser, "Work", idWork, 1);
            //else
            //{
            UserInObject temp = new UserInObject();
            temp.ModuleID = "Text";
            temp.ObjectID = idWork;
            temp.UserID = Convert.ToInt32(iduser);
            temp.Views = 0;
            temp.Role = 0; // Xu ly cong viec la 1
            temp.CreateDate = DateTime.Now;
            temp.CreateBy = Session["Username"].ToString();
            xuly.Add(temp);
            //}
        }
        busndinwork.ThemNhieu(xuly);
    }

    protected void ddlGroupFillter_SelectedIndexChanged(object sender, EventArgs e)
    {
        int id = Convert.ToInt32(ddlGroupFillter.SelectedValue);
        if (id != 0)
        {
            lbUserList.Items.Clear();
            lbUserList.DataTextField = "Fullname";
            lbUserList.DataValueField = "ID";
            lbUserList.DataSource = dsnd.Where(b => b.GroupID == id).OrderBy(b => b.Fullname);
            lbUserList.DataBind();
        }
    }

    protected void lbtAdd_Click(object sender, EventArgs e)
    {
        bool flag = true;
        for (int i = 0; i < lbUserList.Items.Count; i++)
        {
            ListItem item = lbUserList.Items[i];
            if (item.Selected)
            {
                flag = false;
                bool kt = true;
                for (int j = 0; j < lbWorkSelected.Items.Count; j++)
                {
                    ListItem temp = lbWorkSelected.Items[j];
                    if (temp.Value == item.Value)
                        kt = false;
                }
                if (kt)
                {
                    lbWorkSelected.Items.Add(item);
                }
            }
        }
        if (flag)
        {
            lbAdd.Text = "Bạn chưa chọn tài khoản.";
            lbAdd.CssClass = "text-warning icon";
        }
        else
        {
            lbAdd.Text = "Đã thêm.";
            lbAdd.CssClass = "text-success";
            LoadMainMember();
        }
    }

    protected void lbtAddAll_Click(object sender, EventArgs e)
    {
        if (lbUserList.Items.Count > 0)
        {
            for (int i = 0; i < lbUserList.Items.Count; i++)
            {
                ListItem item = lbUserList.Items[i];
                bool kt = true;
                for (int j = 0; j < lbWorkSelected.Items.Count; j++)
                {
                    ListItem temp = lbWorkSelected.Items[j];
                    if (temp.Value == item.Value)
                        kt = false;
                }
                if (kt)
                {
                    lbWorkSelected.Items.Add(item);
                }

            }

            lbAdd.Text = "Đã thêm.";
            lbAdd.CssClass = "text-success";

            LoadMainMember();
        }
        else
        {
            lbAdd.Text = "Không có tài khoản nào.";
            lbAdd.CssClass = "text-warning icon";
        }
    }

    protected void lbtRemove_Click(object sender, EventArgs e)
    {
        bool flag = true;
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
        {
            ListItem item = lbWorkSelected.Items[i];
            if (item.Selected)
            {
                flag = false;
                lbWorkSelected.Items.Remove(item);
            }
        }
        if (flag)
        {
            lbRemove.Text = "Bạn chưa chọn tài khoản.";
            lbRemove.CssClass = "text-warning icon";
        }
        else
        {
            lbRemove.Text = "Đã xóa.";
            lbRemove.CssClass = "text-success";
            LoadMainMember();
        }
    }

    protected void lbtRemoveAll_Click(object sender, EventArgs e)
    {
        if (lbUserList.Items.Count > 0)
        {
            lbWorkSelected.Items.Clear();
            lbRemove.Text = "Đã xóa.";
            lbRemove.CssClass = "text-success";
            LoadMainMember();
        }
        else
        {
            lbRemove.Text = "Không có tài khoản nào.";
            lbRemove.CssClass = "text-warning icon";
        }
    }
}