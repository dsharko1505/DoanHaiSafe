using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_ChangePassword : System.Web.UI.Page
{
    User busnguoidung = new User();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
        }
    }

    private bool CheckAccess()
    {
        bool result = true;
        if (Session["UserID"] == null)
            Response.Redirect(Link.Login());
        return result;
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (txtNewPassword.Text != txtRepeatPassword.Text)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Mật khẩu xác nhận không trùng khớp !";
            result = false;
        }
        User user = busnguoidung.LayThongTin(Session["Username"].ToString());
        if (txtOldPassword.Text != user.Password)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Mật khẩu hiện tại không đúng !";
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
            bool result = busnguoidung.SuaMatKhau(Session["Username"].ToString(), txtNewPassword.Text);
            if (result)
            {
                lbMessage.Text = "Thay đổi mật khẩu thành công !";
                lbMessage.CssClass = "text-success";
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thay đổi mật khẩu.");
            }
            else
            {
                lbMessage.Text = "Không thay đổi được !";
                lbMessage.CssClass = "text-danger icon";
            }
        }
    }

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        Response.Redirect(Link.Home());
    }
}