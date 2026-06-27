using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Download : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["File"] != null && Request.QueryString["File"] != "")
        {
            string fullUrl = HttpContext.Current.Server.MapPath("~" + HttpUtility.UrlDecode(Request.QueryString["File"].Replace("___","%26")));
            if (File.Exists(fullUrl))
            {
                Response.Clear();
                Response.ContentType = "application/" + Path.GetExtension(fullUrl).Replace(".", "");
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(fullUrl));
                Response.TransmitFile(fullUrl);
                Response.End();
            }
            else
            {
                Response.Write("<script type=text/javascript> alert('File không tồn tại !');window.history.back(-1);</script>");
            }
        }

    }
}