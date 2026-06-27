using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_NoPermission : System.Web.UI.Page
{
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
        if (Request.UrlReferrer != null)
            hplBack.NavigateUrl = Request.UrlReferrer.ToString();
        hplBack.NavigateUrl = Link.Home();
    }
}