using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_Personal_NavPersonal : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hplDocuments.NavigateUrl = Link.PDocuments();
            hplSDocuments.NavigateUrl = Link.SDocuments();
            hplCalendars.NavigateUrl = Link.Calendars();
            hplBusiness.NavigateUrl = Link.BusinessCards();
        }
    }
}