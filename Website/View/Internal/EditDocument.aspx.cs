using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;
using SystemControl.Class;

public partial class View_Internal_EditDocument : System.Web.UI.Page
{
    MultiMedia busnotice = new MultiMedia();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            LoadCategory();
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

    private void LoadCategory()
    {
        ddlCategory.DataValueField = "ID";
        ddlCategory.DataTextField = "Name";
        ddlCategory.DataSource = (new Category()).LayTatCa("Fol_Document").OrderBy(b => b.ID).OrderBy(b => b.Order);
        ddlCategory.DataBind();
    }

    private void PopulateControls()
    {
        hplAddCat.NavigateUrl = Link.Folders("Fol_Document");
        if (Request.QueryString["ID"] != null)
        {
            ltrTitle.Text = "Chỉnh sửa thông tin nội bộ";
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            MultiMedia giaymoi = busnotice.LayTheoID(id);
            SetData(giaymoi);
        }
        else
        {
            ltrTitle.Text = "Thêm thông tin nội bộ";
        }
    }

    private void RefreshForm()
    {
        txtContent.Text = "";
        AddFiles.RefreshForm();
        txtName.Text = "";
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (txtName.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Tên thông tin nội bộ phải < 300 ký tự !";
            result = false;
        }
        if (!result)
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
        }
        return result;
    }

    private void SetData(MultiMedia media)
    {
        AddFiles.SetData(media.Attachments);
        txtContent.Text = media.Note;
        if (media.CategoryID != null)
            ddlCategory.SelectedValue = media.CategoryID.ToString();
        txtName.Text = media.Name;
    }

    private void GetData(ref MultiMedia media)
    {
        media.Attachments = AddFiles.GetData();
        media.Note = txtContent.Text;
        media.ModuleID = "Document";
        media.CategoryID = null;
        if (ddlCategory.SelectedValue != "0")
            media.CategoryID = Convert.ToInt32(ddlCategory.SelectedValue);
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
                    (new SendMessage()).SendMessageMultiMedia(media, Convert.ToInt32(Session["UserID"]), "Document", "Edit");
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật thông tin nội bộ: " + media.Name);
                    //lbMessage.Text = "Cập nhật thông tin nội bộ thành công !";
                    //lbMessage.CssClass = "text-success";
                    //Response.Redirect(Link.DocumentDetail(id));
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Cập nhật thông tin nội bộ thành công !');window.location.href = '" + Link.DocumentDetail(id) + "';", true);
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
                    (new SendMessage()).SendMessageMultiMedia(media, Convert.ToInt32(Session["UserID"]), "Document", "Add");
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm thông tin nội bộ: " + media.Name);
                    //lbMessage.Text = "Thêm thông tin nội bộ thành công !";
                    //lbMessage.CssClass = "text-success";
                    //RefreshForm();
                    //Response.Redirect(Link.DocumentDetail(id));
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Thêm thông tin nội bộ thành công !');window.location.href = '" + Link.DocumentDetail(id) + "';", true);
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

}