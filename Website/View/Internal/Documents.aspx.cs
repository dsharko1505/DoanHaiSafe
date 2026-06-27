using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;
using SystemControl.Class;

public partial class View_Internal_Documents : System.Web.UI.Page
{
    Category bustheloai = new Category();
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
        hplAddCat.Visible = false;
        hplAddDocument.Visible = false;
        if ((new Permission()).KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditFolInternal"))
        {
            hplAddCat.NavigateUrl = Link.Folders("Fol_Document");
            hplAddCat.Visible = true;
        }
        if ((new Permission()).KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditInternal"))
        {
            hplAddDocument.NavigateUrl = Link.AddDocument();
            hplAddDocument.Visible = true;
        }

        List<Category> listcat = bustheloai.LayTatCa("Fol_Document").OrderBy(b => b.ID).OrderBy(b => b.Order).ToList();
        // Lay tat ca
        List<MultiMedia> listmedia = busmedia.LayTatCa("Document");
        string keyword = Request.QueryString["Key"] ?? "";
        string firstPage = "";
        string pageFormat = "";
        if (keyword != "")
        {
            keyword = Helper.RestoreWhite(keyword);
            lbTitleSmall.Text = "Kết quả tìm kiếm với từ khóa: " + keyword;
            listmedia = listmedia.Where(b =>
                    Helper.RejectMarks(b.Name).Contains(Helper.RejectMarks(keyword))).ToList();
            firstPage = Link.Documents_Search(keyword);
            pageFormat = Link.Documents_Search(keyword, "{0}");
        }
        else
        {
            firstPage = Link.Documents();
            pageFormat = Link.Documents("{0}");
        }
        if (listmedia.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy thông tin nội bộ nào !";
            lbMessage.Visible = true;
        }
        else { lbMessage.Visible = false; }
        string page = Request.QueryString["Page"] ?? "1";
        int pageCurrent = Convert.ToInt32(page);
        int pageSize = Convert.ToInt32(Application["PageSize"]);
        int howManyPage = (int)Math.Ceiling(listmedia.Count / (double)pageSize);
        repMedia.DataSource = listmedia.Select((b, i) => new
        {
            Order = i + 1,
            b.Name,
            b.Note,
            b.ID,
            b.Attachments,
            b.CreateBy,
            b.CreateDate,
            Page = pageCurrent
        }).Skip((pageCurrent - 1) * pageSize).Take(pageSize);
        repMedia.DataBind();
        Pager.ShowPages(pageCurrent.ToString(), listmedia.Count, firstPage, pageFormat);
        foreach (RepeaterItem row in repMedia.Items)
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
        // Phan theo thu muc
        repCats.DataSource = listcat;
        repCats.DataBind();
        TabDocument.ShowTab(listcat);
    }



    protected string GetNewsImage(object attachments)
    {
        string defaultImage = "/Assets/css/img/logo.png";
        if (attachments == null)
            return defaultImage;

        string value = attachments.ToString();
        if (String.IsNullOrWhiteSpace(value))
            return defaultImage;

        string[] files = value.Split('\'');
        string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };

        foreach (string file in files)
        {
            string path = file.Trim();
            if (path == String.Empty)
                continue;

            string cleanPath = path.Split('?')[0];
            string ext = System.IO.Path.GetExtension(cleanPath).ToLower();
            if (imageExtensions.Contains(ext))
                return path;
        }

        return defaultImage;
    }

    protected void repMedia_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string[] lname = e.CommandName.ToString().Split('_');
        int id = Convert.ToInt32(lname[1]);
        string action = lname[0];
        if (action == "Delete")
        {
            MultiMedia multi = busmedia.LayTheoID(id);
            if (busmedia.Xoa(id))
            {
                (new SendMessage()).SendMessageMultiMedia(multi, Convert.ToInt32(Session["UserID"]), "Document", "Del");
                PopulateControls();
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được thông tin nội bộ này !')", true);

        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            Response.Redirect(Link.Documents_Search(txtSearch.Text));
    }
}