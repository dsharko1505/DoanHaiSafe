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

class Pagination
{
    public int Number { get; set; }
    public int Index { get; set; }
    public String Text { get; set; }
    public String Class { get; set; }
}

public partial class View_Internal_TabDocument : System.Web.UI.UserControl
{

    MultiMedia busmedia = new MultiMedia();
    Category bustheloai = new Category();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void ShowTab(List<Category> listcat)
    {
        repMedia.DataSource = listcat;
        repMedia.DataBind();

        foreach (RepeaterItem rowmedia in repMedia.Items)
        {
            HiddenField hdfID = rowmedia.FindControl("hdfID") as HiddenField;
            Repeater repMedias = rowmedia.FindControl("repMedias") as Repeater;
            Repeater repPagination = rowmedia.FindControl("repPagination") as Repeater;
            Label lbMessageTab = rowmedia.FindControl("lbMessageTab") as Label;
            TextBox txtSearch = rowmedia.FindControl("txtSearch") as TextBox;
            ShowListContent(rowmedia.ItemIndex, 1, Convert.ToInt32(hdfID.Value), repMedias, repPagination, lbMessageTab, txtSearch.Text);
        }
    }

    private void ShowListContent(int index, int pageCurrent, int catID, Repeater repmedia, Repeater reppager, Label lbmessage, string keyword)
    {
        List<MultiMedia> listmedia = busmedia.LayTheoThuMuc(catID, "Document");
        List<Pagination> listpage = new List<Pagination>();
        if (keyword != "")
            listmedia = listmedia.Where(b =>
                    Helper.RejectMarks(b.Name).Contains(Helper.RejectMarks(keyword))).ToList();

        int pageSize = Convert.ToInt32(Application["PageSize"]);
        int howManyPage = (int)Math.Ceiling(listmedia.Count / (double)pageSize);
        int page = Convert.ToInt32(pageCurrent);

        repmedia.DataSource = listmedia.Select((b, i) => new
        {
            Index = index,
            Order = i + 1,
            b.Name,
            b.Note,
            b.ID,
            b.Attachments,
            b.CreateBy,
            b.CreateDate,
            Page = pageCurrent
        }).Skip((pageCurrent - 1) * pageSize).Take(pageSize);
        repmedia.DataBind();

        foreach (RepeaterItem row in repmedia.Items)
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

        if (listmedia.Count == 0)
        {
            Category cat = bustheloai.LayTheoID(catID);
            lbmessage.Text = "Không tìm thấy thông tin nội bộ nào !";
            lbmessage.CssClass = "text-warning";
        }

        if (howManyPage > 1)
        {
            int start = page - 4;
            int end = page + 4;
            if (end > howManyPage)
            {
                end = howManyPage;
                start = howManyPage - 9;
            }
            if (start < 1)
            {
                start = 1;
                end = 9;
            }

            if (start > 1)
            {
                Pagination pagination = new Pagination();
                pagination.Number = 1;
                pagination.Text = "<i class=\"fa fa-angle-double-left\" aria-hidden=\"true\"></i>";
                pagination.Class = "";
                pagination.Index = index;
                listpage.Add(pagination);
            }

            for (int i = start; i <= end; i++)
            {
                if (i < 1)
                    i++;
                else if (i > howManyPage)
                    break;
                else
                {
                    Pagination item = new Pagination();
                    item.Number = i;
                    item.Index = index;
                    item.Text = i.ToString();
                    if (i == page)
                        item.Class = "active";
                    else
                        item.Class = "";
                    listpage.Add(item);
                }
            }
            if (end < howManyPage)
            {
                Pagination pagination = new Pagination();
                pagination.Number = howManyPage;
                pagination.Text = "<i class=\"fa fa-angle-double-right\" aria-hidden=\"true\"></i>";
                pagination.Class = "";
                pagination.Index = index;
                listpage.Add(pagination);
            }
        }
        reppager.DataSource = listpage;
        reppager.DataBind();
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

    protected void repPagination_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "pagination")
        {
            string[] lvalue = e.CommandArgument.ToString().Split('_');
            int current = Convert.ToInt32(lvalue[0]);
            int index = Convert.ToInt32(lvalue[1]);
            RepeaterItem rowmedia = repMedia.Items[index];
            TextBox txtSearch = rowmedia.FindControl("txtSearch") as TextBox;
            HiddenField hdfID = rowmedia.FindControl("hdfID") as HiddenField;
            Repeater repMedias = rowmedia.FindControl("repMedias") as Repeater;
            Repeater repPagination = rowmedia.FindControl("repPagination") as Repeater;
            Label lbMessageTab = rowmedia.FindControl("lbMessageTab") as Label;
            ShowListContent(index, current, Convert.ToInt32(hdfID.Value), repMedias, repPagination, lbMessageTab, txtSearch.Text);
        }

    }

    protected void repMedia_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        RepeaterItem rowmedia = repMedia.Items[e.Item.ItemIndex];
        TextBox txtSearch = rowmedia.FindControl("txtSearch") as TextBox;
        Repeater repMedias = rowmedia.FindControl("repMedias") as Repeater;
        Repeater repPagination = rowmedia.FindControl("repPagination") as Repeater;
        Label lbMessageTab = rowmedia.FindControl("lbMessageTab") as Label;

        if (e.CommandName == "Search")
        {
            if (txtSearch.Text.Trim() == "")
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn cần nhập 1 từ khóa !)", true);
            else
                ShowListContent(rowmedia.ItemIndex, 1, Convert.ToInt32(e.CommandArgument), repMedias, repPagination, lbMessageTab, txtSearch.Text);
        }

    }

    protected void repMedias_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string[] lname = e.CommandName.ToString().Split('_');
        string[] lvalue = e.CommandArgument.ToString().Split('_');
        int index = Convert.ToInt32(lvalue[0]);
        int page = Convert.ToInt32(lvalue[1]);
        string action = lname[0];
        int id = Convert.ToInt32(lname[1]);
        RepeaterItem rowmedia = repMedia.Items[index];
        TextBox txtSearch = rowmedia.FindControl("txtSearch") as TextBox;
        Repeater repMedias = rowmedia.FindControl("repMedias") as Repeater;
        Repeater repPagination = rowmedia.FindControl("repPagination") as Repeater;
        Label lbMessageTab = rowmedia.FindControl("lbMessageTab") as Label;

        if (action == "Delete")
        {
            MultiMedia multi = busmedia.LayTheoID(id);
            if (busmedia.Xoa(id))
            {
                (new SendMessage()).SendMessageMultiMedia(multi, Convert.ToInt32(Session["UserID"]), "Document", "Del");
                ShowListContent(index, page, Convert.ToInt32(multi.CategoryID), repMedias, repPagination, lbMessageTab, txtSearch.Text);
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được thông tin nội bộ này !')", true);

        }
    }


}