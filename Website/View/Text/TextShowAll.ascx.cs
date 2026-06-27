using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Text_TextShowAll : System.Web.UI.UserControl
{
    Text busvb = new Text();

    private int GroupID
    {
        get { return ViewState["GroupID"] != null ? Convert.ToInt32(ViewState["GroupID"]) : 0; }
        set { ViewState["GroupID"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    public void ShowAll(int idGroup)
    {
        GroupID = idGroup;
        if (!Page.IsPostBack)
        {
            var groups = new Category().LayTatCa("Group_Text").OrderBy(b => b.Order).ToList();
            if (groups.Count > 0)
            {
                ddlHardCopy.Items.Clear();
                ddlHardCopy.Items.Add(new ListItem("-- Tất cả nhóm --", "0"));
                foreach (var g in groups)
                    ddlHardCopy.Items.Add(new ListItem(g.Name, g.ID.ToString()));
            }
            else
            {
                ddlHardCopy.Visible = false;
            }
        }
        ShowContent(idGroup, Convert.ToInt32(ddlHardCopy.SelectedValue));
    }

    protected void ddlHardCopy_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowContent(GroupID, Convert.ToInt32(ddlHardCopy.SelectedValue));
    }

    private void ShowContent(int idGroup, int hardCopyID)
    {
        List<Text> listtext = busvb.LayTatCa()
                .Where(b => b.GroupID == idGroup)
                .Where(b => hardCopyID == 0 || b.HardCopyID == hardCopyID)
                .ToList();

        string keyword = Request.QueryString["Key"] ?? "";
        string firstPage = "";
        string pageFormat = "";
        if (keyword != "")
        {
            keyword = Helper.RestoreWhite(keyword);
            listtext = listtext.Where(b =>
                    Helper.RejectMarks(b.Description).Contains(Helper.RejectMarks(keyword))).ToList();
            firstPage = Link.Documents_Search(keyword);
            pageFormat = Link.Documents_Search(keyword, "{0}");
        }
        else
        {
            firstPage = Link.Documents();
            pageFormat = Link.Documents("{0}");
        }

        string page = Request.QueryString["Page"] ?? "1";
        int pageCurrent = Convert.ToInt32(page);
        int pageSize = Convert.ToInt32(Application["PageSize"]);
        hdfGroupID.Value = idGroup.ToString();

        repMedias.DataSource = listtext.OrderByDescending(b => b.Order).Select((b, i) => new
        {
            Order = b.Order,
            b.ReceivePlaceID,
            TenTheLoai = (new Category()).LayTheoID(Convert.ToInt32(b.CategoryID)).Name,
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
        repMedias.DataBind();

        lbMessage.Visible = false;
        if (listtext.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy văn bản nào !";
            lbMessage.CssClass = "text-warning";
            lbMessage.Visible = true;
        }

        foreach (RepeaterItem row in repMedias.Items)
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
                    case 1: hplEdit.NavigateUrl = Link.EditTextIn(data.ID); break;
                    case 2: hplEdit.NavigateUrl = Link.EditTextOut(data.ID); break;
                    case 3: hplEdit.NavigateUrl = Link.EditTextInternal(data.ID); break;
                }
            }
        }

        Pager.ShowPages(pageCurrent.ToString(), listtext.Count, firstPage, pageFormat);
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
        {
            int idNhom = Convert.ToInt32(hdfGroupID.Value);
            switch (idNhom)
            {
                case 1: Response.Redirect(Link.TextIns_Search(txtSearch.Text)); break;
                case 2: Response.Redirect(Link.TextOuts_Search(txtSearch.Text)); break;
                case 3: Response.Redirect(Link.TextInternals_Search(txtSearch.Text)); break;
            }
        }
    }

    protected void repMedias_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string[] lname = e.CommandName.ToString().Split('_');
        string action = lname[0];
        int id = Convert.ToInt32(lname[1]);

        if (action == "Delete")
        {
            Text multi = busvb.LayTheoID(id);
            if (busvb.Xoa(id))
            {
                (new SendMessage()).SendMessageStatusText(multi, Convert.ToInt32(Session["UserID"]), "Del");
                (new UserInObject()).XoaTheoDoiTuong("Text", id);
                ShowContent(GroupID, Convert.ToInt32(ddlHardCopy.SelectedValue));
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được văn bản này. Vì đã chứa công việc !')", true);
        }
    }
}