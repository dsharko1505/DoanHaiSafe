using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Text_TextInternals : System.Web.UI.Page
{
    Category bustheloai = new Category();
    User busnd = new User();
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
        hplAddFolder.Visible = false;
        hplAddTextInternal.Visible = false;
        if ((new User_Permission()).KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditText"))
        {
            hplAddTextInternal.NavigateUrl = Link.AddTextInternal();
            hplAddTextInternal.Visible = true;
        }
        //if ((new User_Permission()).KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditCatText"))
        //{
        //    hplAddFolder.NavigateUrl = Link.Folders("Cat_TextInternal");
        //    hplAddFolder.Visible = true;
        //}

        List<Category> listcat = bustheloai.LayTatCa("Cat_Text").OrderBy(b => b.ID).OrderBy(b => b.Order).ToList();
        TextsControl.Bind(listcat, 3);
        TextsControl.ShowAll(3);
    }

        
}