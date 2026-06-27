using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;

public partial class View_UserControl_ViewSelected : System.Web.UI.UserControl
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
        lbViewSelected.Items.Clear();
        LoadDanhSachUser(dsnd);
    }

    private void LoadUserGroup()
    {        
        List<UserGroup> nhom = (new UserGroup()).LayTatCa().OrderBy(b => b.Order).ToList();
        ddlGroupFillter.DataTextField = "Name";
        ddlGroupFillter.DataValueField = "ID";
        ddlGroupFillter.DataSource = nhom;
        ddlGroupFillter.DataBind();
    }
    public void LoadDanhSachUser()
    {
        lbUserList.Items.Clear();
        dsnd = busnd.LayThanhVien().Where(b => b.ID != Convert.ToInt32(Session["UserID"])).ToList();
        lbUserList.DataTextField = "Fullname";
        lbUserList.DataValueField = "ID";
        lbUserList.DataSource = dsnd.OrderBy(b => b.Fullname);
        lbUserList.DataBind();        
    }
    public void LoadDanhSachUser(List<User> dsUser)
    {
        lbUserList.Items.Clear();
        dsnd = dsUser.Where(b => b.ID != Convert.ToInt32(Session["UserID"])).ToList();
        lbUserList.DataTextField = "Fullname";
        lbUserList.DataValueField = "ID";
        lbUserList.DataSource = dsnd.OrderBy(b => b.Fullname);
        lbUserList.DataBind();
    }
    public List<int> GetData()
    {
        List<int> result = new List<int>();
        for (int i = 0; i < lbViewSelected.Items.Count; i++)                     
            result.Add(Convert.ToInt32(lbViewSelected.Items[i].Value));
            
        return result;
    }

    public bool KiemTraDieuKien()
    {            
        if (lbViewSelected.Items.Count == 0)            
            return false;
                        
        return true;
    }

    #region Xy ly phan doi tuong
    public void ThemUserVaoDoiTuong(string module, int idDoiTuong, int mucdo)
    {            
        List<UserInObject> duocxem = new List<UserInObject>();
        for (int i = 0; i < lbViewSelected.Items.Count; i++)
        {
            int iduser = Convert.ToInt32(lbViewSelected.Items[i].Value);
            int dem = busndinwork.DemTheoID(iduser, module, idDoiTuong);                
            if (dem == 0)
            {                    
                UserInObject temp = new UserInObject();
                temp.ObjectID = idDoiTuong;
                temp.ModuleID = module;
                temp.UserID = Convert.ToInt32(iduser);
                temp.Views = 0;
                temp.Role = mucdo; // Xem cong viec la 0
                temp.CreateDate = DateTime.Now;
                temp.CreateBy = Session["Username"].ToString();
                duocxem.Add(temp);
            }
        }
        busndinwork.ThemNhieu(duocxem);
    }

    public void SetData(List<UserInObject> nguoidungl)
    {            
        List<User> users = new List<User>();
        for (int i = 0; i < nguoidungl.Count; i++)                
            users.Add(busnd.LayTheoID(nguoidungl[i].UserID));
        lbViewSelected.DataTextField = "Fullname";
        lbViewSelected.DataValueField = "ID";
        lbViewSelected.DataSource = users.OrderBy(b => b.Fullname);
        lbViewSelected.DataBind();
    }        
        
    #endregion

    #region Xu ly phan cong viec
    public void SetData(Work congviec)
    {
        List<UserInObject> nguoidungl = busndinwork.LayTheoDoiTuong("Work",congviec.ID);
        List<User> users = new List<User>();
        for (int i = 0; i < nguoidungl.Count; i++)
            if (nguoidungl[i].Role == 0)
                users.Add(busnd.LayTheoID(nguoidungl[i].UserID));
        lbViewSelected.DataTextField = "Fullname";
        lbViewSelected.DataValueField = "ID";
        lbViewSelected.DataSource = users.OrderBy(b => b.Fullname);
        lbViewSelected.DataBind();            
    }
    //public void SetData(ReceiptPayment congviec)
    //{
    //    List<UserInObject> nguoidungl = busndinwork.LayTheoDoiTuong("Receipt", congviec.ID);
    //    List<User> users = new List<User>();
    //    for (int i = 0; i < nguoidungl.Count; i++)
    //        if (nguoidungl[i].Role == 0)
    //            users.Add(busnd.LayTheoID(nguoidungl[i].UserID));
    //    lbViewSelected.DataTextField = "Fullname";
    //    lbViewSelected.DataValueField = "ID";
    //    lbViewSelected.DataSource = users.OrderBy(b => b.Fullname);
    //    lbViewSelected.DataBind();
    //}
    public void SetData_GiaoViec(Work congviec)
    {
        List<UserInObject> nguoidungl = busndinwork.LayTheoDoiTuong("Work", congviec.ID);
        List<User> users = new List<User>();
        for (int i = 0; i < nguoidungl.Count; i++)
            if (nguoidungl[i].Role == 2)
                users.Add(busnd.LayTheoID(nguoidungl[i].UserID));
        lbViewSelected.DataTextField = "Fullname";
        lbViewSelected.DataValueField = "ID";
        lbViewSelected.DataSource = users.OrderBy(b => b.Fullname);
        lbViewSelected.DataBind();
    }
    public void SetData_TaiSan(Estate congviec)
    {
        List<UserInObject> nguoidungl = busndinwork.LayTheoDoiTuong("Estate", congviec.ID);
        List<User> users = new List<User>();
        for (int i = 0; i < nguoidungl.Count; i++)
            if (nguoidungl[i].Role == 2)
                users.Add(busnd.LayTheoID(nguoidungl[i].UserID));
        lbViewSelected.DataTextField = "Fullname";
        lbViewSelected.DataValueField = "ID";
        lbViewSelected.DataSource = users.OrderBy(b => b.Fullname);
        lbViewSelected.DataBind();
    }
    public void ThemNguoiXem(int idWork)
    {
        // Them Danh sach nguoi xem cong viec
        List<UserInObject> duocxem = new List<UserInObject>();
        for (int i = 0; i < lbViewSelected.Items.Count; i++)
        {
            int iduser = Convert.ToInt32(lbViewSelected.Items[i].Value);
            int dem = busndinwork.DemTheoID(iduser,"Work", idWork);
            //Chi them nhung nguoi dung chua them
            if (dem == 0)
            {
                //busndinwork.Xoa(iduser, "Work", idWork);
                UserInObject temp = new UserInObject();
                temp.ObjectID = idWork;
                temp.ModuleID = "Work";
                temp.UserID = Convert.ToInt32(iduser);
                temp.Views = 0;
                temp.Role = 0; // Xem cong viec la 0
                temp.CreateDate = DateTime.Now;
                temp.CreateBy = Session["Username"].ToString();
                duocxem.Add(temp);
            }
        }
        busndinwork.ThemNhieu(duocxem);            
    }
    public void ThemNguoiXem(int idWork, string module)
    {
        // Them Danh sach nguoi xem cong viec
        List<UserInObject> duocxem = new List<UserInObject>();
        for (int i = 0; i < lbViewSelected.Items.Count; i++)
        {
            int iduser = Convert.ToInt32(lbViewSelected.Items[i].Value);
            int dem = busndinwork.DemTheoID(iduser, module, idWork);
            //Chi them nhung nguoi dung chua them
            if (dem == 0)
            {
                //busndinwork.Xoa(iduser, "Work", idWork);
                UserInObject temp = new UserInObject();
                temp.ObjectID = idWork;
                temp.ModuleID = module;
                temp.UserID = Convert.ToInt32(iduser);
                temp.Views = 0;
                temp.Role = 0; // Xem cong viec la 0
                temp.CreateDate = DateTime.Now;
                temp.CreateBy = Session["Username"].ToString();
                duocxem.Add(temp);
            }
        }
        busndinwork.ThemNhieu(duocxem);
    }
    public void ThemNguoiGiaoViec(int idWork)
    {
        // Them Danh sach nguoi xem cong viec
        List<UserInObject> duocxem = new List<UserInObject>();
        for (int i = 0; i < lbViewSelected.Items.Count; i++)
        {
            int iduser = Convert.ToInt32(lbViewSelected.Items[i].Value);
            int dem = busndinwork.DemTheoID(iduser, "Work", idWork);
            //Chi them nhung nguoi dung chua them
            if (dem == 0)
            {
                //busndinwork.Xoa(iduser, "Work", idWork);
                UserInObject temp = new UserInObject();
                temp.ObjectID = idWork;
                temp.ModuleID = "Work";
                temp.UserID = Convert.ToInt32(iduser);
                temp.Views = 0;
                temp.Role = 2; // Được quyền giao việc là 2
                temp.CreateDate = DateTime.Now;
                temp.CreateBy = Session["Username"].ToString();
                duocxem.Add(temp);
            }
        }
        busndinwork.ThemNhieu(duocxem);
    }
    #endregion
    #region Xu ly ben trong
    protected void ddlGroupFillter_SelectedIndexChanged(object sender, EventArgs e)
    {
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
                for (int j = 0; j < lbViewSelected.Items.Count; j++)
                {
                    ListItem temp = lbViewSelected.Items[j];
                    if (temp.Value == item.Value)
                        kt = false;
                }
                if (kt)
                {
                    lbViewSelected.Items.Add(item);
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
                for (int j = 0; j < lbViewSelected.Items.Count; j++)
                {
                    ListItem temp = lbViewSelected.Items[j];
                    if (temp.Value == item.Value)
                        kt = false;
                }
                if (kt)
                {
                    lbViewSelected.Items.Add(item);
                }

            }

            lbAdd.Text = "";
            lbAdd.CssClass = "text-success";
        }
        else
        {
            lbAdd.Text = "Không có tài khoản nào.";
            lbAdd.CssClass = "text-warning";
        }
    }

    protected void lbtRemove_Click(object sender, EventArgs e)
    {
        bool flag = true;
        for (int i = 0; i < lbViewSelected.Items.Count; i++)
        {
            ListItem item = lbViewSelected.Items[i];
            if (item.Selected)
            {
                flag = false;
                lbViewSelected.Items.Remove(item);
            }
        }
        if (flag)
        {
            lbRemove.Text = "Bạn chưa chọn tài khoản.";
            lbRemove.CssClass = "text-warning";
        }
        else
        {
            lbRemove.Text = "";
            lbRemove.CssClass = "text-success";
        }
    }

    protected void lbtRemoveAll_Click(object sender, EventArgs e)
    {
        if (lbUserList.Items.Count > 0)
        {
            lbViewSelected.Items.Clear();
            lbRemove.Text = "";
            lbRemove.CssClass = "text-success";
        }
        else
        {
            lbRemove.Text = "Không có tài khoản nào.";
            lbRemove.CssClass = "text-warning";
        }
    }
    #endregion
    
}