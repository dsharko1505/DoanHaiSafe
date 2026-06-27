using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

class Pagination
{
    public int Number { get; set; }
    public int Index { get; set; }
    public String Text { get; set; }
    public String Class { get; set; }
}

public partial class View_Text_TextsControl : System.Web.UI.UserControl
{
    Category bustheloai = new Category();
    Text busvb = new Text();

    private int GroupIDFilter
    {
        get { return ViewState["GroupIDFilter"] != null ? Convert.ToInt32(ViewState["GroupIDFilter"]) : 0; }
        set { ViewState["GroupIDFilter"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void ShowAll(int GrouID)
    {
        TextShowAll.ShowAll(GrouID);
    }

    public void Bind(List<Category> listcat, int groupID = 0)
    {
        GroupIDFilter = groupID;
        repCats.DataSource = listcat;
        repCats.DataBind();
        repMedia.DataSource = listcat;
        repMedia.DataBind();

        var groups = bustheloai.LayTatCa("Group_Text").OrderBy(b => b.Order).ToList();

        foreach (RepeaterItem rowmedia in repMedia.Items)
        {
            HiddenField hdfID = rowmedia.FindControl("hdfID") as HiddenField;
            Repeater repMedias = rowmedia.FindControl("repMedias") as Repeater;
            Repeater repPagination = rowmedia.FindControl("repPagination") as Repeater;
            Label lbMessageTab = rowmedia.FindControl("lbMessageTab") as Label;
            TextBox txtSearch = rowmedia.FindControl("txtSearch") as TextBox;
            DropDownList ddlGroup = rowmedia.FindControl("ddlHardCopy") as DropDownList;

            if (groups.Count > 0)
            {
                ddlGroup.Items.Clear();
                ddlGroup.Items.Add(new ListItem("-- Tất cả nhóm --", "0"));
                foreach (var g in groups)
                    ddlGroup.Items.Add(new ListItem(g.Name, g.ID.ToString()));
            }
            else
            {
                ddlGroup.Visible = false;
            }

            ShowListContent(rowmedia.ItemIndex, 1, Convert.ToInt32(hdfID.Value), repMedias, repPagination, lbMessageTab, txtSearch.Text, 0);
        }
    }

    protected void ddlHardCopy_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddl = (DropDownList)sender;
        RepeaterItem rowmedia = ddl.NamingContainer.NamingContainer as RepeaterItem;
        if (rowmedia == null) return;

        HiddenField hdfID = rowmedia.FindControl("hdfID") as HiddenField;
        Repeater repMedias = rowmedia.FindControl("repMedias") as Repeater;
        Repeater repPagination = rowmedia.FindControl("repPagination") as Repeater;
        Label lbMessageTab = rowmedia.FindControl("lbMessageTab") as Label;
        TextBox txtSearch = rowmedia.FindControl("txtSearch") as TextBox;

        ShowListContent(rowmedia.ItemIndex, 1, Convert.ToInt32(hdfID.Value), repMedias, repPagination, lbMessageTab, txtSearch.Text, Convert.ToInt32(ddl.SelectedValue));
    }

    private void ShowListContent(int index, int pageCurrent, int catID, Repeater repmedia, Repeater reppager, Label lbmessage, string keyword, int hardCopyID = 0)
    {
        List<Text> listmedia = busvb.LayTatCa()
                    .Where(b => b.GroupID == GroupIDFilter)
                    .Where(b => GroupIDFilter == 3
                        ? (b.CategoryID != null && b.CategoryID == catID)
                        : b.FolderID == catID)
                    .Where(b => hardCopyID == 0 || b.HardCopyID == hardCopyID)
                    .ToList();

        if (keyword != "")
            listmedia = listmedia.Where(b =>
                    Helper.RejectMarks(b.Description).Contains(Helper.RejectMarks(keyword))).ToList();

        int pageSize = Convert.ToInt32(Application["PageSize"]);
        int howManyPage = (int)Math.Ceiling(listmedia.Count / (double)pageSize);
        int page = Convert.ToInt32(pageCurrent);

        repmedia.DataSource = listmedia.OrderByDescending(b => b.Order).Select((b, i) => new
        {
            Index = index,
            Order = b.Order,
            b.ReceivePlaceID,
            TenCategory = (new Category()).LayTheoID(Convert.ToInt32(b.CategoryID)).Name,
            b.ReceivePlace,
            b.Number,
            b.CategoryID,
            b.HardCopyID,
            b.TextSourceID,
            b.Description,
            b.PlublishPlace,
            b.ID,
            b.Attachments,
            b.InDate,
            b.SendDate,
            b.SignDate,
            b.Deadline,
            b.CreateBy,
            b.CreateDate,
            Page = pageCurrent
        }).Skip((pageCurrent - 1) * pageSize).Take(pageSize);
        repmedia.DataBind();

        foreach (RepeaterItem row in repmedia.Items)
        {
            HiddenField hdfID = row.FindControl("hdfID") as HiddenField;
            HyperLink hplName = row.FindControl("hplName") as HyperLink;
            HyperLink hplViews = row.FindControl("hplViews") as HyperLink;
            Literal ltrInfo = row.FindControl("ltrInfo") as Literal;
            Literal ltrMeta = row.FindControl("ltrMeta") as Literal;
            Text data = busvb.LayTheoID(Convert.ToInt32(hdfID.Value));

            if (data.GroupID == 1)
            {
                hplName.NavigateUrl = Link.TextInDetail(data.ID);
                if (data.Deadline != null && Helper.DateSubtract(Convert.ToDateTime(data.Deadline), DateTime.Now) >= 0)
                    hplName.CssClass = "text-primary";
                hplViews.NavigateUrl = Link.TextInDetail(data.ID);
                ltrMeta.Text = "Số văn bản: " + Helper.GetNumber(data.Number, (new Category()).LayTheoID(Convert.ToInt32(data.CategoryID)).Name) + "<br />";
                ltrInfo.Text = "Nơi phát hành: " + data.PlublishPlace;
                if (data.InDate != null)
                    ltrInfo.Text += ", Ngày đến: " + Helper.ShowDate(Convert.ToDateTime(data.InDate));
            }
            if (data.GroupID == 2)
            {
                hplName.NavigateUrl = Link.TextOutDetail(data.ID);
                hplViews.NavigateUrl = Link.TextOutDetail(data.ID);
                ltrMeta.Text = "Số văn bản: " + Helper.GetNumber(data.Number, (new Category()).LayTheoID(Convert.ToInt32(data.CategoryID)).Name) + "<br />";
                ltrInfo.Text = "Nơi nhận: " + data.ReceivePlace;
                if (data.SendDate != null)
                    ltrInfo.Text += ", Ngày gửi: " + Helper.ShowDate(Convert.ToDateTime(data.SendDate));
            }
            if (data.GroupID == 3)
            {
                hplName.NavigateUrl = Link.TextInternalDetail(data.ID);
                hplViews.NavigateUrl = Link.TextInternalDetail(data.ID);
                ltrMeta.Text = "";
                List<string> info = new List<string>();
                List<string> meta = new List<string>();
                if (data.CategoryID != null)
                    info.Add("Thể loại: " + (new Category()).LayTheoID(Convert.ToInt32(data.CategoryID)).Name);
                if (data.HardCopyID != null)
                    info.Add("Nhóm: " + (new Category()).LayTheoID(Convert.ToInt32(data.HardCopyID)).Name);
                if (data.TextSourceID != null)
                    info.Add("Nguồn: " + (new Category()).LayTheoID(Convert.ToInt32(data.TextSourceID)).Name);
                if (data.SignDate != null)
                    meta.Add("Ban hành: " + Helper.ShowDate(Convert.ToDateTime(data.SignDate)));
                if (data.Deadline != null)
                    meta.Add("Hết hiệu lực: " + Helper.ShowDate(Convert.ToDateTime(data.Deadline)));
                ltrInfo.Text = string.Join(" · ", info);
                ltrMeta.Text = string.Join(" · ", meta);
            }

            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
            HyperLink hplEdit = row.FindControl("hplEdit") as HyperLink;
            HyperLink hplViewWork = row.FindControl("hplViewWork") as HyperLink;
            LinkButton lnkSyncAI = row.FindControl("lnkSyncAI") as LinkButton; // GỌI NÚT ĐỒNG BỘ Ở ĐÂY

            lnkDelete.Visible = false;
            hplEdit.Visible = false;
            hplViewWork.Visible = false;
            if (lnkSyncAI != null) lnkSyncAI.Visible = false; // Mặc định ẩn nút đồng bộ với nhân viên

            Work congv = (new Work()).LayTheoVanBan(data.ID);
            if (congv != null)
            {
                hplViewWork.Visible = true;
                hplViewWork.NavigateUrl = Link.WorkDetail(congv.ID);
            }

            // Nếu là tài khoản quản trị viên -> Hiển thị tất cả Sửa / Xóa / Đồng bộ AI
            if ((new GetControl()).ShowTextControl(Convert.ToInt32(Session["UserID"]), Session["Username"].ToString(), data))
            {
                lnkDelete.Visible = true;
                hplEdit.Visible = true;
                if (lnkSyncAI != null) lnkSyncAI.Visible = true; // Hiện ra cho admin

                switch (data.GroupID)
                {
                    case 1:
                        hplEdit.NavigateUrl = Link.EditTextIn(data.ID);
                        break;
                    case 2:
                        hplEdit.NavigateUrl = Link.EditTextOut(data.ID);
                        break;
                    case 3:
                        hplEdit.NavigateUrl = Link.EditTextInternal(data.ID);
                        break;
                }
            }
        }
        lbmessage.Visible = false;
        if (listmedia.Count == 0)
        {
            Category cat = bustheloai.LayTheoID(catID);
            lbmessage.Text = "Không tìm thấy văn bản nào !";
            lbmessage.CssClass = "text-warning";
            lbmessage.Visible = true;
        }

        List<Pagination> listpage = new List<Pagination>();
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
            DropDownList ddlGroup = rowmedia.FindControl("ddlHardCopy") as DropDownList;
            int hardCopyID = ddlGroup != null ? Convert.ToInt32(ddlGroup.SelectedValue) : 0;
            ShowListContent(index, current, Convert.ToInt32(hdfID.Value), repMedias, repPagination, lbMessageTab, txtSearch.Text, hardCopyID);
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
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn cần nhập 1 từ khóa !')", true);
            else
            {
                DropDownList ddlGroup = rowmedia.FindControl("ddlHardCopy") as DropDownList;
                int hardCopyID = ddlGroup != null ? Convert.ToInt32(ddlGroup.SelectedValue) : 0;
                ShowListContent(rowmedia.ItemIndex, 1, Convert.ToInt32(e.CommandArgument), repMedias, repPagination, lbMessageTab, txtSearch.Text, hardCopyID);
            }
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
            Text multi = busvb.LayTheoID(id);
            if (busvb.Xoa(id))
            {
                (new SendMessage()).SendMessageStatusText(multi, Convert.ToInt32(Session["UserID"]), "Del");
                (new UserInObject()).XoaTheoDoiTuong("Text", id);
                HiddenField hdfTabID = rowmedia.FindControl("hdfID") as HiddenField;
                DropDownList ddlGroup = rowmedia.FindControl("ddlHardCopy") as DropDownList;
                int hardCopyID = ddlGroup != null ? Convert.ToInt32(ddlGroup.SelectedValue) : 0;
                ShowListContent(index, page, Convert.ToInt32(hdfTabID.Value), repMedias, repPagination, lbMessageTab, txtSearch.Text, hardCopyID);
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được văn bản này. Vì đã chứa công việc !')", true);

        }
    }
}