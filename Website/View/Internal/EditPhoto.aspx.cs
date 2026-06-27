using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;
using SystemControl.Class;

public partial class View_Internal_EditPhoto : System.Web.UI.Page
{
    MultiMedia busnotice = new MultiMedia();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            //LoadCategory();                
            PopulateControls();
        }
    }

    private bool CheckAccess()
    {
        bool result = true;
        if (Session["UserID"] == null)
            Response.Redirect(Link.Login());
        else
        {
            int id = Convert.ToInt32(Session["UserID"].ToString());
            Permission busquyen = new Permission();
            if (!busquyen.KiemTraNhieuQuyen(id, "EditInternal"))
                Response.Redirect(Link.NoPermission());
        }
        return result;
    }
    private void PopulateControls()
    {
        if (Request.QueryString["ID"] != null)
        {
            ltrTitle.Text = "Chỉnh sửa album ảnh";
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            MultiMedia giaymoi = busnotice.LayTheoID(id);
            SetData(giaymoi);
        }
        else
        {
            ltrTitle.Text = "Thêm album ảnh";
        }
    }

    private void RefreshForm()
    {
        txtFile.Text = "";
        txtName.Text = "";

        repListImg.DataSource = new List<String>();
        repListImg.DataBind();
    }

    private void SetData(MultiMedia media)
    {
        txtName.Text = media.Name;
        string[] listtxt = media.Attachments.ToString().Split('\'');
        List<String> listimg = new List<String>();
        for (int i = 0; i < listtxt.Count(); i++)
            if (listtxt[i].Trim() != "")
                listimg.Add(listtxt[i]);

        repListImg.DataSource = listimg;
        repListImg.DataBind();
    }

    protected void btnAddFile_Click(object sender, EventArgs e)
    {
        List<String> listimg = new List<String>();
        foreach (RepeaterItem row in repListImg.Items)
        {
            HiddenField hdfUrl = row.FindControl("hdfUrl") as HiddenField;
            string url = hdfUrl.Value;
            listimg.Add(url);
        }

        if (txtFile.Text.Trim() != "")
            listimg.Add(txtFile.Text);

        repListImg.DataSource = listimg;
        repListImg.DataBind();
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (txtName.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Tên album ảnh phải < 300 ký tự !";
            result = false;
        }

        if (repListImg.Items.Count == 0)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Danh sách ảnh phải >= 1 ảnh !";
            result = false;
        }
        if (!result)
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
        }
        return result;
    }

    private void GetData(ref MultiMedia media)
    {
        media.ModuleID = "Photo";
        string listfile = "";
        foreach (RepeaterItem row in repListImg.Items)
        {
            HiddenField hdfUrl = row.FindControl("hdfUrl") as HiddenField;
            string url = hdfUrl.Value;
            listfile += url + "'";
        }

        media.Attachments = listfile;
        media.Name = txtName.Text;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (KiemTraDieuKien())
        {
            if (Request.QueryString["ID"] != null)
            {
                int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
                MultiMedia media = busnotice.LayTheoID(id);
                GetData(ref media);
                media.ModifyDate = DateTime.Now;
                media.ModifyBy = Session["Username"].ToString();
                if (busnotice.Sua(media))
                {
                    (new SendMessage()).SendMessageMultiMedia(media, Convert.ToInt32(Session["UserID"]), "Photo", "Edit");
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật thông tin nội bộ: " + media.Name);
                    //lbMessage.Text = "Cập nhật album ảnh thành công !";
                    //lbMessage.CssClass = "text-success";
                    //Response.Redirect(Link.PhotoDetail(id));
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Cập nhật album ảnh thành công !');window.location.href = '" + Link.PhotoDetail(id) + "';", true);
                }
            }
            else
            {
                MultiMedia media = new MultiMedia();
                GetData(ref media);
                media.Status = 1;
                media.Views = 0;
                media.CreateDate = DateTime.Now;
                media.CreateBy = Session["Username"].ToString();
                int id = busnotice.Them(media);
                if (id > 0)
                {
                    media.ID = id;
                    (new SendMessage()).SendMessageMultiMedia(media, Convert.ToInt32(Session["UserID"]), "Photo", "Add");
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm thông tin nội bộ: " + media.Name);
                    //lbMessage.Text = "Thêm album ảnh thành công !";
                    //lbMessage.CssClass = "text-success";
                    //RefreshForm();
                    //Response.Redirect(Link.PhotoDetail(id));
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Thêm album ảnh thành công !');window.location.href = '" + Link.PhotoDetail(id) + "';", true);
                }
                else
                {
                    lbMessage.Text = "Không thêm được !";
                    lbMessage.CssClass = "text-danger icon";
                }
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        RefreshForm();
    }

    protected void repListImg_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "delete")
        {
            List<String> listimg = new List<String>();
            int i = 0;
            foreach (RepeaterItem row in repListImg.Items)
            {
                HiddenField hdfUrl = row.FindControl("hdfUrl") as HiddenField;
                string url = hdfUrl.Value;
                if (i.ToString() != e.CommandArgument.ToString())
                    listimg.Add(url);
                i++;
            }

            repListImg.DataSource = listimg;
            repListImg.DataBind();
        }
    }

}