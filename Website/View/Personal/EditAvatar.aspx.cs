using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_EditAvatar : System.Web.UI.Page
{
    private User busnguoidung = new User();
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
        string avatar = "/Uploads/noavatar.jpg";
        if (Session["Avata"] != null && Session["Avatar"].ToString() != "")
            avatar = Session["Avatar"].ToString();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        bool result = busnguoidung.CapNhatAvatar(Convert.ToInt32(Session["UserID"]), txtAvatar.Text);
        if (result)
        {
            Session["Avatar"] = txtAvatar.Text;
            //lbMessage.Text = "Cập nhật hình ảnh thành công !";
            //lbMessage.CssClass = "text-success";
            (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật ảnh đại diện.");
            ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Cập nhật ảnh đại diện thành công !');window.location.href = '" + Link.Home() + "';", true);
            
        }
    }
}