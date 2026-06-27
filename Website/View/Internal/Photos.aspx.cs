using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;
using SystemControl.Class;

public partial class View_Internal_Photos : System.Web.UI.Page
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
        hplAddPhotos.Visible = false;
        if ((new Permission()).KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditInternal"))
        {
            hplAddPhotos.NavigateUrl = Link.AddPhoto();
            hplAddPhotos.Visible = true;
        }
        ShowListContent();
    }

    private void ShowListContent()
    {
        string page = Request.QueryString["Page"] ?? "1";
        int pageCurrent = Convert.ToInt32(page);
        List<MultiMedia> listmedia = busmedia.LayTatCa("Photo");
        string keyword = Request.QueryString["Key"] ?? "";
        string firstPage = "";
        string pageFormat = "";
        if (keyword != "")
        {
            keyword = Helper.RestoreWhite(keyword);
            lbTitleSmall.Text = "Kết quả tìm kiếm với từ khóa: " + keyword;
            listmedia = listmedia.Where(b =>
                    Helper.RejectMarks(b.Name).Contains(Helper.RejectMarks(keyword))).ToList();
            firstPage = Link.Photos_Search(keyword);
            pageFormat = Link.Photos_Search(keyword, "{0}");
        }
        else
        {
            firstPage = Link.Photos();
            pageFormat = Link.Photos("{0}");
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
            Thumbnail = b.Attachments.Split('\'')[0],
            b.CreateBy,
            b.CreateDate,
            Page = pageCurrent
        }).Skip((pageCurrent - 1) * pageSize).Take(pageSize);
        repMedias.DataBind();
        if (listmedia.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy album hình ảnh nào !";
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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            Response.Redirect(Link.Photos_Search(txtSearch.Text));
    }

    protected void repMedias_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "delete")
        {
            int id = Convert.ToInt32(e.CommandArgument);
            MultiMedia multi = busmedia.LayTheoID(id);
            if (busmedia.Xoa(id))
            {
                (new SendMessage()).SendMessageMultiMedia(multi, Convert.ToInt32(Session["UserID"]), "Photo", "Del");
                ShowListContent();
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được album hình ảnh này !')", true);
        }
    }
}