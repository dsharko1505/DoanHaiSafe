using System;
using System.Text.RegularExpressions;
using System.Web.UI;
using SystemControl.Connect;
using SystemControl.ClassDB;
using SystemControl.Class;

public partial class View_Internal_EditVideo : System.Web.UI.Page
{
    MultiMedia busnotice = new MultiMedia();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            PopulateControls();
        }
    }

    private void CheckAccess()
    {
        if (Session["UserID"] == null)
            Response.Redirect(Link.Login());
        else if (!(new Permission()).KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditInternal"))
            Response.Redirect(Link.NoPermission());
    }

    private void PopulateControls()
    {
        if (Request.QueryString["ID"] != null)
        {
            ltrTitle.Text = "Cập nhật hướng dẫn";
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            SetData(busnotice.LayTheoID(id));
        }
        else
        {
            ltrTitle.Text = "Thêm hướng dẫn mới";
        }
    }

    private void SetData(MultiMedia media)
    {
        txtName.Text = media.Name;
        txtYoutubeUrl.Text = media.Attachments;
        txtContent.Text = media.Note;
    }

    private void RefreshForm()
    {
        txtName.Text = "";
        txtYoutubeUrl.Text = "";
    }

    private string ExtractYoutubeId(string url)
    {
        var match = Regex.Match(url ?? "", @"(?:youtube\.com/watch\?v=|youtu\.be/)([A-Za-z0-9_\-]{11})");
        return match.Success ? match.Groups[1].Value : "";
    }

    private bool KiemTraDieuKien()
    {
        string message = "";
        if (txtName.Text.Length > 300)
            message += "Tên video phải < 300 ký tự !";
        if (ExtractYoutubeId(txtYoutubeUrl.Text.Trim()) == "")
        {
            if (message != "") message += "<br />";
            message += "Link YouTube không hợp lệ ! Ví dụ: https://www.youtube.com/watch?v=xxxxx";
        }
        if (message != "")
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
            return false;
        }
        return true;
    }

    private void GetData(ref MultiMedia media)
    {
        media.ModuleID = "Video";
        media.Name = txtName.Text.Trim();
        media.Note = txtContent.Text;
        media.Attachments = txtYoutubeUrl.Text.Trim();
        
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!KiemTraDieuKien()) return;

        if (Request.QueryString["ID"] != null)
        {
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            MultiMedia media = busnotice.LayTheoID(id);
            GetData(ref media);
            media.ModifyDate = DateTime.Now;
            media.ModifyBy = Session["Username"].ToString();
            if (busnotice.Sua(media))
            {
                (new SendMessage()).SendMessageMultiMedia(media, Convert.ToInt32(Session["UserID"]), "Video", "Edit");
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật: " + media.Name);
                ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                    "alert('Cập nhật thành công !');window.location.href = '" + Link.Videos() + "';", true);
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
                (new SendMessage()).SendMessageMultiMedia(media, Convert.ToInt32(Session["UserID"]), "Video", "Add");
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm: " + media.Name);
                ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                    "alert('Thêm thành công !');window.location.href = '" + Link.Videos() + "';", true);
            }
            else
            {
                lbMessage.Text = "Không thêm được !";
                lbMessage.CssClass = "text-danger icon";
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        RefreshForm();
    }
}
