using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_Text_NavTextUser : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hplTextIns.NavigateUrl = Link.TextIns();
            hplTextOuts.NavigateUrl = Link.TextOuts();
            hplTextInternal.NavigateUrl = Link.TextInternals();
        }
    }
}