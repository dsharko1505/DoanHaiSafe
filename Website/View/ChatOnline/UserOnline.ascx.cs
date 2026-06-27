using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;

public partial class View_ChatOnline_UserOnline : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            PopulateControls();
    }

    private void PopulateControls()
    {
        List<User> listuser = (new User()).LayThanhVien().Where(b => b.ID != Convert.ToInt32(Session["UserID"])).OrderBy(b => b.Fullname).ToList();
        repUserOnline.DataSource = listuser;
        repUserOnline.DataBind();
    }
}