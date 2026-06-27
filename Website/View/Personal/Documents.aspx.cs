using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_Documents : System.Web.UI.Page
{
    Category bustheloai = new Category();
    MultiMedia busmedia = new MultiMedia();
    User busnd = new User();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            PopulateControls();
            hplAddDocument.NavigateUrl = Link.AddPDocument();
            hplAddCat.NavigateUrl = Link.PFolders("Fol_PDocument");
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
        List<Category> listcat = bustheloai.LayTatCa("Fol_PDocument", Session["Username"].ToString()).OrderBy(b => b.ID).OrderBy(b => b.Order).ToList();
        // Lay tat ca
        List<MultiMedia> listmedia = busmedia.LayTatCa("PDocument", Session["Username"].ToString());
        string keyword = Request.QueryString["Key"] ?? "";
        string firstPage = "";
        string pageFormat = "";
        if (keyword != "")
        {
            keyword = Helper.RestoreWhite(keyword);
            lbTitleSmall.Text = "Kết quả tìm kiếm với từ khóa: " + keyword;
            listmedia = listmedia.Where(b =>
                    Helper.RejectMarks(b.Name).Contains(Helper.RejectMarks(keyword))).ToList();
            firstPage = Link.PDocuments_Search(keyword);
            pageFormat = Link.PDocuments_Search(keyword, "{0}");
        }
        else
        {
            firstPage = Link.PDocuments();
            pageFormat = Link.PDocuments("{0}");
        }
        if (listmedia.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy Tài liệu nào !";
            lbMessage.Visible = true;
        }
        else { lbMessage.Visible = false; }
        string page = Request.QueryString["Page"] ?? "1";
        int pageCurrent = Convert.ToInt32(page);
        int pageSize = Convert.ToInt32(Application["PageSize"]);
        int howManyPage = (int)Math.Ceiling(listmedia.Count / (double)pageSize);
        List<MultiMedia> list = listmedia.Skip((pageCurrent - 1) * pageSize).Take(pageSize).ToList();
        repMedia.DataSource = list.Select((b, i) => new
        {
            Order = i + 1,
            b.Name,
            b.Note,
            b.ID,
            b.Attachments,
            b.CreateBy,
            b.CreateDate,
            Page = pageCurrent
        });
        repMedia.DataBind();
        Pager.ShowPages(pageCurrent.ToString(), listmedia.Count, firstPage, pageFormat);
        for (int dem = 0; dem < repMedia.Items.Count; dem++)
        {
            RepeaterItem row = repMedia.Items[dem];
            Repeater repViewSeleted = row.FindControl("repViewSeleted") as Repeater;
            MultiMedia data = list[dem];
            List<UserInObject> dsnguoidung = (new UserInObject()).LayTheoDoiTuong("PDocument", data.ID);
            List<User> dsXem = new List<User>();

            for (int i = 0; i < dsnguoidung.Count; i++)
            {
                User nguoidung = busnd.LayTheoID(dsnguoidung[i].UserID);
                dsXem.Add(nguoidung);
            }
            /*repViewSeleted.DataSource = dsXem.Select(b => new
           {
               ID = b.ID,
               Fullname = b.Fullname,
               HinhAnh = b.Avatar,
               AddClass = "avatar " + dsnguoidung.Find(x => x.UserID == b.ID).Views == null ? "bd-warning" :
                       dsnguoidung.Find(x => x.UserID == b.ID).Views > 0 ? "" : "bd-warning",
               Status = dsnguoidung.Find(x => x.UserID == b.ID).Views == null ? "Chưa xem" :
                       dsnguoidung.Find(x => x.UserID == b.ID).Views > 0 ? "Đã xem" : "Chưa xem"

           });
           repViewSeleted.DataBind(); */
            View_UserControl_UserInObject UserInObject = row.FindControl("UserInObject") as View_UserControl_UserInObject;
            UserInObject.ShowData(dsXem, dsnguoidung);
        }
        // Phan theo thu muc
        repCats.DataSource = listcat;
        repCats.DataBind();
        TabDocument.ShowTab(listcat);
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
                (new SendMessage()).SendMessageHoSoCaNhan(multi, Convert.ToInt32(Session["UserID"]), "Del");
                (new UserInObject()).XoaTheoDoiTuong("PDocument", id);
                PopulateControls();
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được Tài liệu này !')", true);
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            Response.Redirect(Link.PDocuments_Search(txtSearch.Text));
    }
}