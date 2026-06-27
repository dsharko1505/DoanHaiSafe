using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_EditDocument : System.Web.UI.Page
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

        return result;
    }

    private void LoadCategory()
    {
        ddlCategory.DataValueField = "ID";
        ddlCategory.DataTextField = "Name";
        ddlCategory.DataSource = (new Category()).LayTatCa("Fol_PDocument", Session["Username"].ToString()).OrderBy(b => b.ID).OrderBy(b => b.Order);
        ddlCategory.DataBind();
    }

    private void PopulateControls()
    {
        ViewSelected.LoadDanhSachUser();
        if (Request.QueryString["ID"] != null)
        {
            ltrTitle.Text = "Chỉnh sửa Tài liệu cá nhân";
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            MultiMedia giaymoi = busnotice.LayTheoID(id);
            if (giaymoi.CreateBy != Session["Username"].ToString())
                Response.Redirect(Link.NoPermission());
            SetData(giaymoi);
            btnSubmit.CssClass += " btn-required";
        }
        else
        {
            ltrTitle.Text = "Thêm Tài liệu cá nhân";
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
            message += "Tên Tài liệu phải < 300 ký tự !";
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
        if(media.Attachments != null)
            AddFiles.SetData(media.Attachments);
        txtContent.Text = media.Note;
        if (media.CategoryID != null)
            ddlCategory.SelectedValue = media.CategoryID.ToString();
        txtName.Text = media.Name;
        ViewSelected.SetData((new UserInObject()).LayTheoDoiTuong("PDocument", media.ID));
    }

    private void GetData(ref MultiMedia media)
    {
        media.Attachments = AddFiles.GetData();
        media.Note = txtContent.Text;
        media.ModuleID = "PDocument";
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
                    (new UserInObject()).XoaTheoDoiTuong("PDocument", id);
                    ViewSelected.ThemUserVaoDoiTuong("PDocument", id, 0);
                    (new SendMessage()).SendMessageHoSoCaNhan(media, Convert.ToInt32(Session["UserID"]), "Edit");
                    //(new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật Tài liệu: " + media.Name);
                    //lbMessage.Text = "Cập nhật Tài liệu thành công !";
                    //lbMessage.CssClass = "text-success";
                    //Response.Redirect(Link.PDocumentDetail(id));
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Cập nhật Tài liệu thành công !');window.location.href = '" + Link.PDocumentDetail(id) + "';", true);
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
                    ViewSelected.ThemUserVaoDoiTuong("PDocument", id, 0);
                    (new SendMessage()).SendMessageHoSoCaNhan(media, Convert.ToInt32(Session["UserID"]), "Add");
                    //(new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm Tài liệu cá nhân: " + media.Name);
                    //lbMessage.Text = "Thêm Tài liệu thành công !";
                    //lbMessage.CssClass = "text-success";
                    //RefreshForm();
                    //Response.Redirect(Link.PDocumentDetail(id));
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Thêm Tài liệu thành công !');window.location.href = '" + Link.PDocumentDetail(id) + "';", true);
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