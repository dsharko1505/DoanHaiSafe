using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using SystemControl.Connect;
using SystemControl.ClassDB;
using SystemControl.Class;

public partial class View_Internal_Videos : System.Web.UI.Page
{
    MultiMedia busmedia = new MultiMedia();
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
        hplAddVideos.Visible = false;
        if ((new Permission()).KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditInternal"))
        {
            hplAddVideos.NavigateUrl = Link.AddVideo();
            hplAddVideos.Visible = true;
        }
        ShowListContent();
    }

    private void ShowListContent()
    {
        string page = Request.QueryString["Page"] ?? "1";
        int pageCurrent = Convert.ToInt32(page);
        List<MultiMedia> listmedia = busmedia.LayTatCa("Video");
        string keyword = Request.QueryString["Key"] ?? "";
        string firstPage = "";
        string pageFormat = "";
        if (keyword != "")
        {
            keyword = Helper.RestoreWhite(keyword);
            lbTitleSmall.Text = "Kết quả tìm kiếm với từ khóa: " + keyword;
            listmedia = listmedia.Where(b =>
                    Helper.RejectMarks(b.Name).Contains(Helper.RejectMarks(keyword))).ToList();
            firstPage = Link.Videos_Search(keyword);
            pageFormat = Link.Videos_Search(keyword, "{0}");
        }
        else
        {
            firstPage = Link.Videos();
            pageFormat = Link.Videos("{0}");
        }
        int pageSize = Convert.ToInt32(Application["PageSize"]);
        int howManyPage = (int)Math.Ceiling(listmedia.Count / (double)pageSize);

        repMedias.DataSource = listmedia.Select((b, i) => new
        {
            Order = i + 1,
            b.Name,
            b.Note,
            b.ID,
            b.Attachments,
            Thumbnail = GetYoutubeThumbnail(b.Attachments),
            EmbedUrl = GetYoutubeEmbedUrl(b.Attachments),
            b.CreateBy,
            b.CreateDate,
            Page = pageCurrent
        }).Skip((pageCurrent - 1) * pageSize).Take(pageSize);
        repMedias.DataBind();
        if (listmedia.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy video nào !";
            lbMessage.CssClass = "text-warning";
        }
        Pager.ShowPages(pageCurrent.ToString(), listmedia.Count, firstPage, pageFormat);

        foreach (RepeaterItem row in repMedias.Items)
        {
            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
            HyperLink hplEdit = row.FindControl("hplEdit") as HyperLink;
            lnkDelete.Visible = false;
            hplEdit.Visible = false;
            if ((new Permission()).KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditInternal"))
            {
                lnkDelete.Visible = true;
                hplEdit.Visible = true;
            }
        }

    }

    private string ExtractYoutubeId(string url)
    {
        if (String.IsNullOrWhiteSpace(url))
            return String.Empty;

        url = HttpUtility.HtmlDecode(url.Trim());

        Match match = Regex.Match(url, @"youtu\.be/([A-Za-z0-9_\-]{11})");
        if (match.Success)
            return match.Groups[1].Value;

        match = Regex.Match(url, @"[?&]v=([A-Za-z0-9_\-]{11})");
        if (match.Success)
            return match.Groups[1].Value;

        match = Regex.Match(url, @"(?:embed|shorts)/([A-Za-z0-9_\-]{11})");
        if (match.Success)
            return match.Groups[1].Value;

        return String.Empty;
    }

    private string GetYoutubeThumbnail(string url)
    {
        string videoId = ExtractYoutubeId(url);
        if (videoId == String.Empty)
            return "/Assets/css/img/logo.png";

        return "https://img.youtube.com/vi/" + videoId + "/hqdefault.jpg";
    }

    private string GetYoutubeEmbedUrl(string url)
    {
        string videoId = ExtractYoutubeId(url);
        if (videoId == String.Empty)
            return String.Empty;

        return "https://www.youtube.com/embed/" + videoId + "?autoplay=1&rel=0";
    }

    [WebMethod(EnableSession = true)]
    public static void LogVideoView(int id)
    {
        int userId = Convert.ToInt32(HttpContext.Current.Session["UserID"]);
        (new Message()).SuaTrangThai(userId, "Video", id, true);
        (new UserInObject()).CongLuotXem(userId, "Video", id);
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            Response.Redirect(Link.Videos_Search(txtSearch.Text));
    }

    protected void repMedias_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "delete")
        {
            int id = Convert.ToInt32(e.CommandArgument);
            MultiMedia multi = busmedia.LayTheoID(id);
            if (busmedia.Xoa(id))
            {
                (new SendMessage()).SendMessageMultiMedia(multi, Convert.ToInt32(Session["UserID"]), "Video", "Del");
                ShowListContent();
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được !')", true);
        }
    }

}