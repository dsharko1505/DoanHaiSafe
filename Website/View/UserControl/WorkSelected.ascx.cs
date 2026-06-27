using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_UserControl_WorkSelected : System.Web.UI.UserControl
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
        ddlMainMember.Items.Add(new ListItem("-- Tất cả thành viên --", "0"));
    }

    private void LoadUserGroup()
    {        
        List<UserGroup> nhom = (new UserGroup()).LayDsPhanViec(Convert.ToInt32(Session["UserID"])).OrderBy(b => b.Order).ToList();        
        foreach (var phong in nhom)
        {
            ddlGroupFillter.Items.Add(new ListItem(phong.Name, phong.ID.ToString()));
            List<UserGroup> dsBan = new UserGroup().LayTheoParent(phong.ID).OrderBy(b => b.Order).ToList();
            foreach (var ban in dsBan)
                ddlGroupFillter.Items.Add(new ListItem("-- " + ban.Name, ban.ID.ToString()));
        }
        if (ddlGroupFillter.Items.Count == 2)
        {
            ddlGroupFillter.SelectedIndex = 1;
            ddlGroupFillter.Enabled = false;
        }
    }

    public void LoadDanhSachUser()
    {
        dsnd = busnd.LayDsPhanViec(Convert.ToInt32(Session["UserID"]));    
        /*
        string parent = Request.QueryString["Parent"] ?? "";
        int idparent = 0;
        if(parent != "")
            idparent = Convert.ToInt32(Encode.Decrypt(Request.QueryString["Parent"]));
        else if (Request.QueryString["ID"] != null)
        {
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            Work congviec = new Work().LayTheoID(id);
            if (congviec.ParentID != null)
                idparent = Convert.ToInt32(congviec.ParentID);
        }
        if (idparent != 0)            
        {            
            Work parentcv = new Work().LayTheoID(idparent);
            List<User> dsPhanViec = new User().LayDsPhanViec(Convert.ToInt32(Session["UserID"]));
            List<UserInObject> dsGiaoViec = new UserInObject().LayTheoDoiTuongVaVaiTro("Work", parentcv.ID, 1);
            dsnd = new List<User>();
            // Chỉ thêm những user được quản lý và có trog công việc lớn
            foreach (var user in dsPhanViec)
                foreach (var objectin in dsGiaoViec)
                    if (user.ID == objectin.UserID)
                    {
                        dsnd.Add(user);
                        break;
                    }
            ddlGroupFillter.Enabled = false;
        }
        */
        lbUserList.DataTextField = "Fullname";
        lbUserList.DataValueField = "ID";
        lbUserList.DataSource = dsnd.OrderBy(b => b.Fullname);
        lbUserList.DataBind();
        // chắc chắn là thêm ở đây
    }
    public void LoadDanhSachUser(List<User> dsUser)
    {
        lbUserList.Items.Clear();
        dsnd = dsUser;
        lbUserList.DataTextField = "Fullname";
        lbUserList.DataValueField = "ID";
        lbUserList.DataSource = dsUser.OrderBy(b => b.Fullname);
        lbUserList.DataBind();
        ddlGroupFillter.Enabled = false;
    }

    private void LoadMainMember()
    {
        string valueCurrent = ddlMainMember.SelectedValue;
        ddlMainMember.Items.Clear();
        //ddlMainMember.Items.Add(new ListItem("-- Chọn thành viên --", "0"));
        List<ListItem> users = new List<ListItem>();
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
            users.Add(lbWorkSelected.Items[i]);
        ddlMainMember.DataTextField = "Text";
        ddlMainMember.DataValueField = "Value";
        ddlMainMember.DataSource = users.OrderBy(b => b.Text);
        ddlMainMember.DataBind();
        if (valueCurrent != "0")
            ddlMainMember.SelectedValue = valueCurrent;
    }

    public List<int> GetData(out int idMain)
    {
        idMain = Convert.ToInt32(ddlMainMember.SelectedValue);
        List<int> result = new List<int>();
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
            result.Add(Convert.ToInt32(lbWorkSelected.Items[i].Value));

        return result;
    }

    public void SetData(Work congviec)
    {
        List<UserInObject> nguoidungl = busndinwork.LayTheoDoiTuong("Work", congviec.ID);
        List<User> users = new List<User>();
        for (int i = 0; i < nguoidungl.Count; i++)
            if (nguoidungl[i].Role == 1)
                users.Add(busnd.LayTheoID(nguoidungl[i].UserID));
        lbWorkSelected.DataTextField = "Fullname";
        lbWorkSelected.DataValueField = "ID";
        lbWorkSelected.DataSource = users.OrderBy(b => b.Fullname);
        lbWorkSelected.DataBind();
        LoadMainMember();
        if (congviec.MainResponsibleID != null)
            ddlMainMember.SelectedValue = congviec.MainResponsibleID.ToString();
        if (congviec.CreateBy != Session["Username"].ToString())
            ddlMainMember.Enabled = false;
    }
    //public void SetData(ReceiptPayment congviec)
    //{
    //    List<UserInObject> nguoidungl = busndinwork.LayTheoDoiTuong("Receipt", congviec.ID);
    //    List<User> users = new List<User>();
    //    for (int i = 0; i < nguoidungl.Count; i++)
    //        if (nguoidungl[i].Role == 1)
    //            users.Add(busnd.LayTheoID(nguoidungl[i].UserID));
    //    lbWorkSelected.DataTextField = "Fullname";
    //    lbWorkSelected.DataValueField = "ID";
    //    lbWorkSelected.DataSource = users.OrderBy(b => b.Fullname);
    //    lbWorkSelected.DataBind();
    //    LoadMainMember();
    //    if (congviec.ExecuteID != null)
    //        ddlMainMember.SelectedValue = congviec.ExecuteID.ToString();
    //}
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

    public void ThemNguoiXuLy(int idWork)
    {
        // Them Danh sach nguoi xu ly cong viec
        List<UserInObject> xuly = new List<UserInObject>();
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
        {
            int iduser = Convert.ToInt32(lbWorkSelected.Items[i].Value);
            
            UserInObject temp = new UserInObject();
            temp.ModuleID = "Work";
            temp.ObjectID = idWork;
            temp.UserID = Convert.ToInt32(iduser);
            temp.Views = 0;
            temp.Role = 1; // Xu ly cong viec la 1
            temp.CreateDate = DateTime.Now;
            temp.CreateBy = Session["Username"].ToString();
            xuly.Add(temp);
            
        }
        busndinwork.ThemNhieu(xuly);
    }

    public void ThemNguoiXuLy(int idWork, string module)
    {
        // Them Danh sach nguoi xu ly cong viec
        List<UserInObject> xuly = new List<UserInObject>();
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
        {
            int iduser = Convert.ToInt32(lbWorkSelected.Items[i].Value);
           
            UserInObject temp = new UserInObject();
            temp.ModuleID = module;
            temp.ObjectID = idWork;
            temp.UserID = Convert.ToInt32(iduser);
            temp.Views = 0;
            temp.Role = 1; // Xu ly cong viec la 1
            temp.CreateDate = DateTime.Now;
            temp.CreateBy = Session["Username"].ToString();
            xuly.Add(temp);            
        }
        busndinwork.ThemNhieu(xuly);
    }
    protected void ddlGroupFillter_SelectedIndexChanged(object sender, EventArgs e)
    {
        //dsnd = busnd.LayThanhVien();
        int id = Convert.ToInt32(ddlGroupFillter.SelectedValue);
        if (id != 0)
        {
            lbUserList.Items.Clear();
            lbUserList.DataTextField = "Fullname";
            lbUserList.DataValueField = "ID";
            lbUserList.DataSource = new User().LayTheoNhom(id);
            lbUserList.DataBind();
        }
        else LoadDanhSachUser();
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
            lbAdd.CssClass = "text-warning";
        }
        else
        {
            lbAdd.Text = "";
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

            lbAdd.Text = "";
            lbAdd.CssClass = "text-success";

            LoadMainMember();
        }
        else
        {
            lbAdd.Text = "Không có tài khoản nào.";
            lbAdd.CssClass = "text-warning";
        }
    }

    protected void lbtRemove_Click(object sender, EventArgs e)
    {
        int flag = 1;
        for (int i = 0; i < lbWorkSelected.Items.Count; i++)
        {
            ListItem item = lbWorkSelected.Items[i];
            if (item.Selected)
            {
                flag = 0; // Thực hiện thành công
                int id = 0;
                if (Int32.TryParse(Encode.Decrypt(Request.QueryString["ID"]), out id))
                {
                    List<User> dsTk = new User().LayDsPhanViec(Convert.ToInt32(Session["UserID"]));                    
                    //foreach (User tk in dsTk)
                    //    if (tk.ID.ToString() != item.Value || 
                    //        (item.Value== ddlMainMember.SelectedValue ))
                    //    {
                    //        flag = -1;
                    //        break;
                    //    }
                    if (flag == 0)
                        lbWorkSelected.Items.Remove(item);                    
                }
                else
                {
                    lbWorkSelected.Items.Remove(item);
                }
            }
        }
        if (flag==1)
        {
            lbRemove.Text = "Bạn chưa chọn tài khoản.";
            lbRemove.CssClass = "text-warning";
        }
        if (flag == -1)
        {
            lbRemove.Text = "Bạn không thể xóa tài khoản này.";
            lbRemove.CssClass = "text-warning";
        }
        else
        {
            lbRemove.Text = "";
            lbRemove.CssClass = "text-success";
            LoadMainMember();
        }
    }

    protected void lbtRemoveAll_Click(object sender, EventArgs e)
    {
        if (lbUserList.Items.Count > 0)
        {
            lbWorkSelected.Items.Clear();
            lbRemove.Text = "";
            lbRemove.CssClass = "text-success";
            LoadMainMember();
        }
        else
        {
            lbRemove.Text = "Không có tài khoản nào.";
            lbRemove.CssClass = "text-warning";
        }
    }
}