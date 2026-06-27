using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_User_EditUser : System.Web.UI.Page
{
    User busnguoidung = new User();
    UserGroup busnhomnguoidung = new UserGroup();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            LoadUserGroup();
            PopulateControls();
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
            if (!busquyen.KiemTraNhieuQuyen(id, "EditUser"))
                Response.Redirect(Link.NoPermission());

        }
        return result;
    }

    private void LoadUserGroup()
    {
        if (Request.QueryString["ID"] != null)
        {
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            User data = busnguoidung.LayTheoID(id);
            //if (data.IsAdministrator == true)
            //{
            //    ddlUserGroup.Items.Clear();
            //    ddlUserGroup.Items.Add(new ListItem("-- Chọn nhóm --", "-1"));
            //}
        }
        List<UserGroup> dsPhong = busnhomnguoidung.LayTatCa().OrderBy(b => b.Order).ToList();
        foreach(var phong in dsPhong)
        {
            ddlUserGroup.Items.Add(new ListItem(phong.Name, phong.ID.ToString()));
            List<UserGroup> dsBan = busnhomnguoidung.LayTheoParent(phong.ID).OrderBy(b => b.Order).ToList();
            foreach (var ban in dsBan)
                ddlUserGroup.Items.Add(new ListItem( "-- " + ban.Name, ban.ID.ToString()));
        }    
        //ddlUserGroup.DataTextField = "Name";
        //ddlUserGroup.DataValueField = "ID";
        //ddlUserGroup.DataSource = busnhomnguoidung.LayTatCa().OrderBy(b => b.Order);
        //ddlUserGroup.DataBind();
    }

    private void PopulateControls()
    {
        
        if (Request.QueryString["ID"] != null)
        {
            ltrTitle.Text = "Chỉnh sửa tài khoản";
            btnCancel.Text = "Hủy";
            btnSubmit.Text = "Lưu";
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            User data = busnguoidung.LayTheoID(id);

            SetData(data);
            lbMessage.Text = "Lưu ý: Tên đăng nhập không thể chỉnh sửa được. Vui lòng đặt tên đăng nhập không dấu, không khoảng trắng.";
            lbMessage.CssClass = "text-danger icon";
            txtUsername.Enabled = false;
            txtPassword.Enabled = false;
            //txtRepeatPassword.Enabled = false;
            RequiredFieldValidator1.Visible = false;
            RequiredFieldValidator2.Visible = false;
            //RequiredFieldValidator3.Visible = false;
            //if (data.IsAdministrator == true)
            //    ckbBlockUser.Enabled = false;
        }
        else
        {
            ltrTitle.Text = "Thêm tài khoản mới";
            txtPassword.Text = new SystemSetting().GetUpdatePassword().Value;
            btnCancel.Text = "Xóa";
            btnSubmit.Text = "Thêm";
            rdbGender.SelectedValue = "0";
            txtCreateDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void SetData(User data)
    {
        txtUsername.Text = data.Username;
        txtFullname.Text = data.Fullname;
        ddlUserGroup.SelectedValue = data.GroupID.ToString();
        LoadUserType();
        ddlUserType.SelectedValue = data.TypeID;
        
        rdbGender.SelectedValue = data.Gender.ToString();
        if (data.Status == 0)
            ckbBlockUser.Checked = true;
        else ckbBlockUser.Checked = false;
        txtCreateDate.Text = Convert.ToDateTime(data.CreateDate).ToString("dd/MM/yyyy");
    }

    private void GetFullData(ref User user)
    {
        user.Username = txtUsername.Text;
        user.Password = txtPassword.Text;
        user.Fullname = txtFullname.Text;
        user.GroupID = null;
        if (Convert.ToInt32(ddlUserGroup.SelectedValue) > 0)
            user.GroupID = Convert.ToInt32(ddlUserGroup.SelectedValue);
        user.TypeID = ddlUserType.SelectedValue;
        user.Gender  = Convert.ToInt32(rdbGender.SelectedValue);
        user.Avatar = "/Assets/images/noavatar.jpg";
        if (ckbBlockUser.Checked)
            user.Status = 0;
        else user.Status = 1;

    }

    private void GetEditData(ref User user)
    {        
        user.Fullname = txtFullname.Text;
        user.GroupID = null;
        if (Convert.ToInt32(ddlUserGroup.SelectedValue) > 0)
            user.GroupID = Convert.ToInt32(ddlUserGroup.SelectedValue);
        user.TypeID = ddlUserType.SelectedValue;
        user.Gender  = Convert.ToInt32(rdbGender.SelectedValue);
        if (ckbBlockUser.Checked)
            user.Status = 0;
        else user.Status = 1;
        
        if (txtCreateDate.Text != "" && txtCreateDate.Text.Split('/').Count() == 3)
            user.CreateDate = Convert.ToDateTime(txtCreateDate.Text.Split('/')[1] + "/" + txtCreateDate.Text.Split('/')[0] + "/" + txtCreateDate.Text.Split('/')[2]);
    }

    private void RefreshForm()
    {
        txtUsername.Text = "";
        txtPassword.Text = new SystemSetting().GetUpdatePassword().Value;
        //txtRepeatPassword.Text = "";
        ckbBlockUser.Checked = false;
        txtFullname.Text = "";
        txtCreateDate.Text = "";
        ddlUserType.SelectedValue = "";
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (txtUsername.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Tên đăng nhập phải < 300 ký tự !";
            result = false;
        }
        else
        {
            bool kt = true;
            if (Request.QueryString["ID"] != null)
            {
                User temp = busnguoidung.LayTheoID(Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"])));
                if (temp.Username == txtUsername.Text)
                    kt = false;
            }
            if (kt && busnguoidung.KiemTraTenDangNhap(txtUsername.Text))
            {
                if (message != String.Empty)
                    message += "<br />";
                message += "Tên đăng nhập đã tồn tại !";
                result = false;
            }
        }
        if (txtFullname.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Họ tên phải < 300 ký tự !";
            result = false;
        }
        
        //if (txtRepeatPassword.Text != txtPassword.Text)
        //{
        //    if (message != String.Empty)
        //        message += "<br />";
        //    message += "Mật khẩu xác nhận không trùng khớp !";
        //    result = false;
        //}
        if (txtCreateDate.Text == "" || txtCreateDate.Text.Split('/').Count() != 3)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Ngày làm việc không hợp lệ !";
            result = false;
        }
        if (!result)
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
        }
        return result;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (KiemTraDieuKien())
        {
            if (Request.QueryString["ID"] != null)
            {
                User nguoidung = busnguoidung.LayTheoID(Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"])));
                GetEditData(ref nguoidung);
                nguoidung.ModifyDate = DateTime.Now;
                nguoidung.ModifyBy = Session["Username"].ToString();
                bool result = busnguoidung.CapNhatThongTin(nguoidung);
                if (result)
                {
                    lbMessage.Text = "Cập nhật tài khoản thành công !";
                    lbMessage.CssClass = "text-success";
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật tài khoản: " + nguoidung.Username);
                    Response.Redirect(Link.Users() + "?result=1");
                }
                else
                {
                    lbMessage.Text = "Không cập nhật được !";
                    lbMessage.CssClass = "text-danger icon";
                }
            }
            else
            {
                User user = new User();
                GetFullData(ref user);				
                //user.IsAdministrator = false; // Nguoi dung tao khong phai la admin                
                user.CreateBy = Session["Username"].ToString();
                user.Updated = false;
                if (busnguoidung.LayThanhVien().Count() <= (new HostKey()).GetLimitUser(HttpContext.Current.Request.Url.Host))
                {
                    int result = busnguoidung.Them(user);
                    if (result > 0)
                    {
                        lbMessage.Text = "Thêm tài khoản thành công !";
                        lbMessage.CssClass = "text-success";
                        (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm tài khoản: " + user.Username);
                        RefreshForm();
                        Response.Redirect(Link.Users() + "?result=1");
                    }
                    else
                    {
                        lbMessage.Text = "Không thêm được !";
                        lbMessage.CssClass = "text-danger icon";
                    }
                }
                else
                {
                    lbMessage.Text = "Số lượng tài khoản đã đạt đến mức giới hạn. Để tạo tài khoản mới, bạn cần khóa một số tài khoản trong hệ thống !";
                    lbMessage.CssClass = "text-danger icon";
                }
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["ID"] != null)
            Response.Redirect(Link.Users());
        else RefreshForm();
    }

    private void LoadUserType()
    {
        ddlUserType.Items.Clear();
        ddlUserType.Items.Add(new ListItem() { Text = "-- Chọn chức vụ --", Value = "" });
        UserGroup group = new UserGroup().LayTheoID(Convert.ToInt32(ddlUserGroup.SelectedValue));
        if (group.Name.ToLower().Contains("lãnh đạo"))
        {
            ddlUserType.Items.Add(new ListItem() { Text = "Chủ tịch", Value = "GD" });
            ddlUserType.Items.Add(new ListItem() { Text = "Phó chủ tịch", Value = "PGD" });
        }
        else if (group.Name.ToLower().Contains("giám đốc"))
        {
            ddlUserType.Items.Add(new ListItem() { Text = "Hội đồng quản trị", Value = "GD" });
            ddlUserType.Items.Add(new ListItem() { Text = "Tổng giám đốc", Value = "PGD" });
        }
        else if (group.ParentID == null)
        {
            ddlUserType.Items.Add(new ListItem() { Text = "Trưởng phòng", Value = "TP" });
            ddlUserType.Items.Add(new ListItem() { Text = "Phó phòng", Value = "PP" });
            ddlUserType.Items.Add(new ListItem() { Text = "Thành viên", Value = "CB" });
        }
        else
        {
            ddlUserType.Items.Add(new ListItem() { Text = "Trưởng ban", Value = "TB" });
            ddlUserType.Items.Add(new ListItem() { Text = "Phó ban", Value = "PB" });
            ddlUserType.Items.Add(new ListItem() { Text = "Thành viên", Value = "CB" });
        }
    }

    protected void ddlUserGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        UserType currentT = new UserType().LayTheoID(Session["TypeID"].ToString());
        LoadUserType();


    }
}