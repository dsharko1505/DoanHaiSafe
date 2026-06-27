using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_UserControl_NavProfile : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hplProfile.NavigateUrl = Link.Profile();
            hplAvatar.NavigateUrl = Link.EditAvatar();
            hplChangePassword.NavigateUrl = Link.ChangePassword();
        }
    }
}