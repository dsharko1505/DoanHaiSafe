using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_User_NavUser : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hplUsers.NavigateUrl = Link.Users();
            hplAddGroup.NavigateUrl = Link.AddUserGroup();
            hplAddUser.NavigateUrl = Link.AddUser();
            hplUserGroups.NavigateUrl = Link.UserGroups();
            
        }
    }
}