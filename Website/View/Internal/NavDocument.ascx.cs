using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_Internal_NavDocument : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            hplDocuments.NavigateUrl = Link.AddDocument();
            hplPhotos.NavigateUrl = Link.Photos();
            hplVideos.NavigateUrl = Link.Videos();
        }
    }
}