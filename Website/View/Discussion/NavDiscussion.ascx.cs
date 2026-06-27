using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_Discussion_NavDiscussion : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hplAddDiscussion.NavigateUrl = Link.AddDiscussion();
            hplDiscussions.NavigateUrl = Link.Discussions();
            hplWorkExecute.NavigateUrl = Link.WorksExecute();
            hplWorkView.NavigateUrl = Link.WorksView();
        }
    }
}