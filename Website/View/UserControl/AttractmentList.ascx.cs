using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_UserControl_AttractmentList : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected string GetPreviewButton(object url, object fileName)
    {
        string urlStr = url.ToString();
        string ext = System.IO.Path.GetExtension(urlStr.Split('?')[0]);
        if (!ext.Equals(".pdf", StringComparison.OrdinalIgnoreCase)) return "";
        string name = fileName.ToString().Replace("'", "\\'").Replace("\"", "&quot;");
        return string.Format(
            "<a class=\"btn btn-info btn-xs\" title=\"Xem trực tiếp\" href=\"javascript:void(0)\" onclick=\"xemTaiLieu('{0}','{1}')\"><i class=\"fa fa-eye\"></i></a>",
            urlStr, name);
    }

    public void ShowListFile(string ten, string listlink)
    {
        ltrName.Text = ten;
        if (listlink.Trim() != "")
        {
            string[] filelist = listlink.Split('\'');
            List<string> files = new List<string>();
            if (filelist.Count() > 0)
            {
                for (int i = 0; i < filelist.Count(); i++)
                {
                    if (filelist[i].Trim() != "")
                        files.Add(filelist[i]);
                }
            }
            else files.Add(listlink);

            repAttractment.DataSource = files.Select(b => new
            {
                Url = b,
                FileName = Helper.GetFileName(b),
            });
            repAttractment.DataBind();
        }
        else ltrMessage.Text = " Không có file nào !";
    }
}