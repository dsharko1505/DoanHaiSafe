using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_Text_NavText : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hplTextIns.NavigateUrl = Link.TextIns();
            hplTextOuts.NavigateUrl = Link.TextOuts();
            hplTextInternal.NavigateUrl = Link.TextInternals();
            hplAddCatText.NavigateUrl = Link.Categorys("Cat_Text");
            hplAddSourceText.NavigateUrl = Link.Sources("Source_Text");
            hplGroupText.NavigateUrl = Link.Categorys("Group_Text");
        }
    }
}