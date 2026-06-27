using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;

public partial class View_ChatOnline_LoadMessage : System.Web.UI.Page
{
    UserChat bus = new UserChat();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            int id = Convert.ToInt32(Request.QueryString["UserID"]);
            List<ChatContent> listResult = new List<ChatContent>();
            if (Session["UserID"] != null)
            {
                
            }
            
        }
    }
}