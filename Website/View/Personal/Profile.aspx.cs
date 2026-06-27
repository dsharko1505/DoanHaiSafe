using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_Profile : System.Web.UI.Page
{
    User busUser = new User();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            PopulateControls();
        }
    }

    private bool CheckAccess()
    {
        bool result = true;
        if (Session["UserID"] == null)
            Response.Redirect(Link.Login());
        return result;
    }

    private void PopulateControls()
    {
        User user = busUser.LayThongTin(Session["Username"].ToString());
        SetData(user);
        OnLockForm();
        btnSubmit.Visible = false;
        if (Request.QueryString["Edit"] != null)
        {
            UnLockForm();
            btnEdit.Text = "Hủy";
            btnSubmit.Visible = true;
            if (user.Updated != true)
            {
                lbMessage.Text = "Thông tin của bạn chưa được đầy đủ. Vui lòng cập nhật thông tin của bạn nhé !";
                lbMessage.CssClass = "text-warning icon";
            }
        }

    }

    private void OnLockForm()
    {
        txtFullname.Enabled = false;
        txtAddress.Enabled = false;
        txtPhone.Enabled = false;
        txtEmail.Enabled = false;
        txtPosition.Enabled = false;
        txtBirthday.Enabled = false;
        rdbGender.Enabled = false;
        txtDescription.Enabled = false;
    }

    private void UnLockForm()
    {
        txtFullname.Enabled = true;
        txtAddress.Enabled = true;
        txtPhone.Enabled = true;
        txtEmail.Enabled = true;
        txtPosition.Enabled = true;
        txtBirthday.Enabled = true;
        rdbGender.Enabled = true;
        txtDescription.Enabled = true;
    }

    private void SetData(User user)
    {
        txtFullname.Text = user.Fullname;
        txtAddress.Text = user.Address;
        txtPhone.Text = user.Phone;
        txtEmail.Text = user.Email;
        txtPosition.Text = user.Position;
        if (user.Birthday != null)
            txtBirthday.Text = Convert.ToDateTime(user.Birthday).ToString("dd/MM/yyyy");
        rdbGender.SelectedValue = user.Gender.ToString();
        txtDescription.Text = user.Description;
    }

    private void GetData(ref User user)
    {
        if (user == null)
            user = new User();
        user.Fullname = txtFullname.Text;
        user.Address = txtAddress.Text;
        user.Phone = txtPhone.Text;
        user.Email = txtEmail.Text;
        user.Position = txtPosition.Text;
        user.Birthday = Convert.ToDateTime(txtBirthday.Text.Split('/')[1] + "/" + txtBirthday.Text.Split('/')[0] + "/" + txtBirthday.Text.Split('/')[2]);
        user.Gender = Convert.ToInt32(rdbGender.SelectedValue);
        user.Description = txtDescription.Text;
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (!Helper.CheckInt32(txtPhone.Text))
        {
            message += "Điện thoại phải là số !";
            result = false;
        }

        if (!Helper.CheckEmail(txtEmail.Text))
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Địa chỉ mail không hợp lệ !";
            result = false;
        }
        lbMessage.CssClass = "text-danger icon";
        lbMessage.Text = message;
        return result;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (KiemTraDieuKien())
        {
            User user = busUser.LayThongTin(Session["Username"].ToString());
            GetData(ref user);
            user.ModifyDate = DateTime.Now;
            user.ModifyBy = Session["Username"].ToString();
            user.Updated = true;
            bool result = busUser.CapNhatThongTin(user);
            if (result)
            {
                Session["Fullname"] = user.Fullname;
                //lbMessage.Text = "Thông tin đã được cập nhật !";
                //lbMessage.CssClass = "text-success";
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật thông tin cá nhân.");
                Response.Redirect(Link.Profile());
            }
            else
            {
                lbMessage.Text = "Không lưu được !";
                lbMessage.CssClass = "text-danger icon";
            }
        }
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["Edit"] == null)
        {
            btnEdit.Text = "Chỉnh sửa";
            Response.Redirect(Link.Profile(true));
        }
        else
        {
            Response.Redirect(Link.Profile());
        }
    }

}