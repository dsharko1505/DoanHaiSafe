using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;

public partial class View_UserControl_AddFiles : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void RefreshForm()
    {
        txtFile.Text = "";
        repFiles.DataSource = new List<string>();
        repFiles.DataBind();
    }
    
    protected void repFiles_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "DeleteThis")
        {
            List<string> listfile = new List<string>();
            if (repFiles.Items.Count > 0)
            {
                for (int i = 0; i < repFiles.Items.Count; i++)
                {
                    RepeaterItem row = repFiles.Items[i];
                    HiddenField hdfPath = row.FindControl("hdfPath") as HiddenField;
                    if (i.ToString() != e.CommandArgument.ToString())
                        listfile.Add(hdfPath.Value);
                }
            }
            repFiles.DataSource = listfile.Select(b => new
            {
                FullPath = b,
                FileName = Helper.SpitCharacter(Helper.GetFileName(b), 30)
            });
            repFiles.DataBind();
        }
    }

    protected void btnAddFile_Click(object sender, EventArgs e)
    {
        List<string> listfile = new List<string>();
        if (repFiles.Items.Count > 0)
        {
            foreach (RepeaterItem row in repFiles.Items)
            {
                HiddenField hdfPath = row.FindControl("hdfPath") as HiddenField;
                listfile.Add(hdfPath.Value);
            }
        }
        listfile.Add(txtFile.Text);
        repFiles.DataSource = listfile.Select(b => new
        {
            FullPath = b,
            FileName = Helper.SpitCharacter(Helper.GetFileName(b), 30)
        });
        repFiles.DataBind();
        txtFile.Text = "";
    }

    public void SetData(string filelist)
    {
        if (filelist != null)
        {

            string[] listf = filelist.Split('\'');
            List<string> listfile = new List<string>();

            if (listf.Count() > 0)
            {
                for (int i = 0; i < listf.Count(); i++)
                {
                    if (listf[i].Trim() != String.Empty)
                        listfile.Add(listf[i].Trim());
                }
            }
            else listfile.Add(filelist);

            repFiles.DataSource = listfile.Select(b => new
            {
                FullPath = b,
                FileName = Helper.SpitCharacter(Helper.GetFileName(b), 30)
            });
            repFiles.DataBind();
        }
       /* foreach(RepeaterItem row in repFiles.Items)
        {
            Button btnDelete = row.FindControl("btnDelete") as Button;
            btnDelete.Visible = false;
        } */
    }

    public string GetData()
    {
        string listfile = "";
        if (repFiles.Items.Count > 0)
        {
            for (int i = 0; i < repFiles.Items.Count; i++)
            {
                RepeaterItem row = repFiles.Items[i];
                HiddenField hdfPath = row.FindControl("hdfPath") as HiddenField;
                if (i > 0)
                    listfile += "'";
                listfile += hdfPath.Value;
            }
        }
        return listfile;
    }
   
}