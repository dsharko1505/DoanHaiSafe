using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Personal_Calendars : System.Web.UI.Page
{
    CalendarWork busmedia = new CalendarWork();
    User busnd = new User();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            PopulateControls();
            hplAddCalendar.NavigateUrl = Link.AddCalendar();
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
        CalendarsControl1.Bind(1, "");
        CalendarsControl2.Bind(2, "");
    }

    protected void btnSearch1_Click(object sender, EventArgs e)
    {
        if (txtSearch1.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            CalendarsControl1.Bind(1, txtSearch1.Text);
    }

    protected void btnSearch2_Click(object sender, EventArgs e)
    {
        if (txtSearch2.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            CalendarsControl1.Bind(2, txtSearch2.Text);
    }        

}