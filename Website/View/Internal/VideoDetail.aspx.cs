using System;
using System.Text.RegularExpressions;
using System.Web.UI;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Internal_VideoDetail : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int id = 0;
            if (!Int32.TryParse(Encode.Decrypt(Request.QueryString["ID"]), out id))
                Response.Redirect(Link.Notfound());

            (new Message()).SuaTrangThai(Convert.ToInt32(Session["UserID"]), "Video", id, true);
            (new UserInObject()).CongLuotXem(Convert.ToInt32(Session["UserID"]), "Video", id);

            MultiMedia video = (new MultiMedia()).LayTheoID(id);
            if (video == null)
                Response.Redirect(Link.Notfound());
            ltrAlbumName.Text = video.Name;
            ltrDetail.Text = video.Note;
            if(video.Attachments != "")
            {
                ltrVideo.Text = string.Format("{0}", ConvertYouTubeToIframe(video.Attachments));
            }    
        }
    }
    public string ConvertYouTubeToIframe(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        string videoId = null;

        // 1) Dạng youtu.be/ID
        var shortUrl = Regex.Match(input, @"youtu\.be\/([a-zA-Z0-9_-]+)");
        if (shortUrl.Success)
            videoId = shortUrl.Groups[1].Value;

        // 2) Dạng youtube.com/watch?v=ID
        if (videoId == null)
        {
            var longUrl = Regex.Match(input, @"[?&]v=([a-zA-Z0-9_-]+)");
            if (longUrl.Success)
                videoId = longUrl.Groups[1].Value;
        }

        // 3) Dạng youtube.com/shorts/ID hoặc youtube.com/embed/ID
        if (videoId == null)
        {
            var pathUrl = Regex.Match(input, @"(?:shorts|embed)\/([a-zA-Z0-9_-]+)");
            if (pathUrl.Success)
                videoId = pathUrl.Groups[1].Value;
        }

        if (string.IsNullOrEmpty(videoId))
            return string.Empty;

        return string.Format(
            "<p style='text-align:center'><iframe width='560' height='315' style='max-width:100%'" +
            " src='https://www.youtube.com/embed/{0}'" +
            " title='YouTube video player' frameborder='0'" +
            " allow='accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture'" +
            " allowfullscreen></iframe></p>", videoId);
    }

}
