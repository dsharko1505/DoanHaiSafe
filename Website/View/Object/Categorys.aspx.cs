using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Object_Categorys : System.Web.UI.Page
{
    Category bustheloai = new Category();

    public class ProcessTextView
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string CategoryName { get; set; }
        public string SourceName { get; set; }
        public string SignDateText { get; set; }
        public string ViewsText { get; set; }
        public string DetailUrl { get; set; }
    }

    public class ProcessGroupView
    {
        public int DisplayIndex { get; set; }
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ModuleName { get; set; }
        public string UpdatedText { get; set; }
        public int TotalDocuments { get; set; }
        public string AddDocUrl { get; set; }
        public List<ProcessTextView> Documents { get; set; }
    }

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
        if (Session["UserID"] == null)
            Response.Redirect(Link.Login());

        return true;
    }

    private string CurrentModule
    {
        get { return Request.QueryString["Module"] ?? ""; }
    }

    private bool IsProcessModule
    {
        get { return CurrentModule == "Group_Text"; }
    }

    protected bool CanManageProcess
    {
        get
        {
            // Tài khoản quản trị được phép thêm/sửa/xóa/gắn tài liệu cho quy trình.
            // Nhân sự/Công nhân/Kỹ sư chỉ được xem.
            if (Session["IsAdmin"] != null)
            {
                string value = Session["IsAdmin"].ToString().Trim().ToLower();
                if (value == "true" || value == "1" || value == "admin")
                    return true;
            }

            if (Session["TypeID"] != null)
            {
                string type = Session["TypeID"].ToString().Trim().ToLower();
                if (type == "admin" || type == "administrator" || type == "quantri" || type == "qtv" || type == "qt" || type == "qtht" || type == "1")
                    return true;
            }

            if (Session["Username"] != null)
            {
                string username = Session["Username"].ToString().Trim().ToLower();
                if (username == "admin" || username == "quantri" || username.Contains("quantri") || username.Contains("admin"))
                    return true;
            }

            if (Session["Fullname"] != null)
            {
                string fullname = Session["Fullname"].ToString().Trim().ToLower();
                if (fullname.Contains("quản trị") || fullname.Contains("quan tri") || fullname.Contains("admin"))
                    return true;
            }

            return false;
        }
    }

    private void PopulateControls()
    {
        string idModule = CurrentModule;

        if (idModule == "Cat_Text")
        {
            ltrHeroTitle.Text = "THỂ LOẠI TÀI LIỆU";
            ltrHeroIntro.Text = "Quản lý các thể loại dùng để phân loại tài liệu trong kho sổ tay an toàn HaiSafe.";
            ltrTotalLabel.Text = "Tổng thể loại";
            ltrListTitle.Text = "Danh sách thể loại tài liệu";
            ltrListDesc.Text = "Quản trị viên có thể thêm, chỉnh sửa hoặc xóa thể loại tài liệu.";
            ltrNameLabel.Text = "Tên thể loại";
            txtName.Attributes["placeholder"] = "Ví dụ: Luật và Nghị định";
            txtDescription.Attributes["placeholder"] = "Mô tả ngắn về thể loại";
        }
        else if (idModule == "Source_Text")
        {
            ltrHeroTitle.Text = "NGUỒN TÀI LIỆU";
            ltrHeroIntro.Text = "Quản lý các nguồn ban hành, nguồn tham khảo hoặc đơn vị phát hành tài liệu trong hệ thống.";
            ltrTotalLabel.Text = "Tổng nguồn";
            ltrListTitle.Text = "Danh sách nguồn tài liệu";
            ltrListDesc.Text = "Quản trị viên có thể thêm, chỉnh sửa hoặc xóa nguồn tài liệu.";
            ltrNameLabel.Text = "Tên nguồn";
            txtName.Attributes["placeholder"] = "Ví dụ: Bộ NN&PTNT";
            txtDescription.Attributes["placeholder"] = "Mô tả ngắn về nguồn tài liệu";
        }
        else
        {
            ltrHeroTitle.Text = "QUY TRÌNH AN TOÀN & VẬN HÀNH";
            ltrHeroIntro.Text = "Quản lý quy trình vận hành theo dạng thẻ quy trình: mỗi quy trình có mục tiêu, luồng xử lý 4 bước và các tài liệu căn cứ được gắn kèm để người dùng tra cứu khi vận hành.";
            ltrTotalLabel.Text = "Tổng nhóm quy trình";
            ltrListTitle.Text = "Thẻ quy trình vận hành";
            ltrListDesc.Text = "Mỗi thẻ quy trình thể hiện luồng xử lý riêng, mục tiêu vận hành và nhóm tài liệu căn cứ đi kèm. Cách trình bày này tách biệt với danh sách tài liệu thông thường.";
            ltrNameLabel.Text = "Tên quy trình";
            txtName.Attributes["placeholder"] = "Ví dụ: Vận hành xả lũ khẩn cấp";
            txtDescription.Attributes["placeholder"] = "Mô tả mục tiêu / phạm vi áp dụng quy trình";
        }

        hplAddTextTop.NavigateUrl = Link.AddTextInternal();
        hplAddTextTop.Visible = CanManageProcess;
        pnlManageProcess.Visible = CanManageProcess;
        hplTextListTop.NavigateUrl = "/Text/TextInternals.html";

        List<ProcessGroupView> data = BuildProcessGroups(idModule);
        repCategory.DataSource = data;
        repCategory.DataBind();

        pnlEmpty.Visible = data.Count == 0;
        ltrTotalGroups.Text = data.Count.ToString();
        ltrTotalDocs.Text = data.Sum(b => b.TotalDocuments).ToString();

        SetRepeaterViewMode();
    }

    private List<ProcessGroupView> BuildProcessGroups(string idModule)
    {
        string keyword = (txtKeyword.Text ?? "").Trim();
        string lowerKeyword = keyword.ToLower();

        List<Category> groups = bustheloai.LayTatCa(idModule)
            .OrderBy(b => b.Order == null ? 999999 : b.Order)
            .ThenByDescending(b => b.ID)
            .ToList();

        List<Category> allCategories = bustheloai.LayTatCa();
        Dictionary<int, string> categoryNames = allCategories.ToDictionary(b => b.ID, b => b.Name);
        List<Text> allTexts = (new Text()).LayTatCa();

        List<ProcessGroupView> result = new List<ProcessGroupView>();
        int index = 1;

        foreach (Category group in groups)
        {
            List<Text> docs = allTexts
                .Where(t => t.HardCopyID != null && Convert.ToInt32(t.HardCopyID) == group.ID)
                .OrderByDescending(t => t.ID)
                .ToList();

            bool matchGroup = String.IsNullOrEmpty(lowerKeyword)
                || ContainsKeyword(group.Name, lowerKeyword)
                || ContainsKeyword(group.Description, lowerKeyword);

            bool matchDoc = String.IsNullOrEmpty(lowerKeyword)
                || docs.Any(t => ContainsKeyword(t.Description, lowerKeyword)
                              || ContainsKeyword(t.InternalNote, lowerKeyword));

            if (!matchGroup && !matchDoc)
                continue;

            List<ProcessTextView> docViews = docs.Select(t => new ProcessTextView
            {
                ID = t.ID,
                Title = String.IsNullOrWhiteSpace(t.Description) ? "Tài liệu chưa có tên" : t.Description,
                CategoryName = GetCategoryName(categoryNames, t.CategoryID, "Chưa phân loại"),
                SourceName = GetCategoryName(categoryNames, t.TextSourceID, "Chưa có nguồn"),
                SignDateText = t.SignDate == null ? "Chưa có ngày ban hành" : Convert.ToDateTime(t.SignDate).ToString("dd/MM/yyyy"),
                ViewsText = (t.Views == null ? 0 : Convert.ToInt32(t.Views)).ToString() + " lượt xem",
                DetailUrl = Link.TextInternalDetail(t.ID)
            }).ToList();

            result.Add(new ProcessGroupView
            {
                DisplayIndex = index,
                ID = group.ID,
                Name = group.Name,
                Description = group.Description,
                ModuleName = GetModuleName(idModule),
                UpdatedText = GetUpdatedText(group),
                TotalDocuments = docViews.Count,
                AddDocUrl = Link.AddTextInternal() + "?HardCopyID=" + group.ID,
                Documents = docViews
            });
            index++;
        }

        return result;
    }

    private bool ContainsKeyword(string value, string keyword)
    {
        if (String.IsNullOrEmpty(keyword))
            return true;
        if (String.IsNullOrEmpty(value))
            return false;
        return value.ToLower().Contains(keyword);
    }

    private string GetCategoryName(Dictionary<int, string> dictionary, int? id, string defaultText)
    {
        if (id == null)
            return defaultText;
        int key = Convert.ToInt32(id);
        if (dictionary.ContainsKey(key))
            return dictionary[key];
        return defaultText;
    }

    private string GetModuleName(string idModule)
    {
        if (idModule == "Cat_Text") return "Thể loại tài liệu";
        if (idModule == "Source_Text") return "Nguồn tài liệu";
        return "Quy trình vận hành";
    }

    private string GetUpdatedText(Category category)
    {
        if (category.ModifyDate != null)
            return "Cập nhật " + Convert.ToDateTime(category.ModifyDate).ToString("dd/MM/yyyy");
        if (category.CreateDate != null)
            return "Tạo " + Convert.ToDateTime(category.CreateDate).ToString("dd/MM/yyyy");
        return "Chưa có thời gian";
    }

    private void SetRepeaterViewMode()
    {
        foreach (RepeaterItem row in repCategory.Items)
        {
            TextBox txtName1 = row.FindControl("txtName1") as TextBox;
            TextBox txtDescription1 = row.FindControl("txtDescription1") as TextBox;
            LinkButton lbtSave1 = row.FindControl("lbtSave1") as LinkButton;
            LinkButton lbtEdit1 = row.FindControl("lbtEdit1") as LinkButton;
            LinkButton lbtDelete1 = row.FindControl("lbtDelete1") as LinkButton;
            HyperLink hplAddDoc = row.FindControl("hplAddDoc") as HyperLink;
            Literal ltrName1 = row.FindControl("ltrName1") as Literal;
            Literal ltrDescription1 = row.FindControl("ltrDescription1") as Literal;

            if (txtDescription1 != null) txtDescription1.Visible = false;
            if (txtName1 != null) txtName1.Visible = false;
            if (lbtSave1 != null) lbtSave1.Visible = false;
            if (lbtEdit1 != null) lbtEdit1.Visible = CanManageProcess;
            if (lbtSave1 != null) lbtSave1.Visible = false;
            if (lbtDelete1 != null) lbtDelete1.Visible = CanManageProcess;
            if (hplAddDoc != null) hplAddDoc.Visible = CanManageProcess;
            if (ltrName1 != null) ltrName1.Visible = true;
            if (ltrDescription1 != null) ltrDescription1.Visible = true;
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        PopulateControls();
    }

    protected void btnResetSearch_Click(object sender, EventArgs e)
    {
        txtKeyword.Text = "";
        PopulateControls();
    }

    protected void lbtSave_Click(object sender, EventArgs e)
    {
        if (!CanManageProcess)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn không có quyền thêm/sửa/xóa quy trình vận hành !')", true);
            return;
        }

        if (txtName.Text.Trim() == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn cần nhập tên !')", true);
            return;
        }

        Category theloai = new Category();
        theloai.Name = txtName.Text.Trim();
        theloai.Description = txtDescription.Text.Trim();
        theloai.ModuleID = CurrentModule;
        theloai.CreateDate = DateTime.Now;
        theloai.CreateBy = Session["Username"].ToString();

        int id = bustheloai.Them(theloai);
        if (id > 0)
        {
            txtName.Text = "";
            txtDescription.Text = "";
            (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm danh mục: " + theloai.Name);
            PopulateControls();
        }
    }

    protected void repCategory_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        RepeaterItem row = repCategory.Items[Convert.ToInt32(e.CommandArgument)];
        TextBox txtName1 = row.FindControl("txtName1") as TextBox;
        TextBox txtDescription1 = row.FindControl("txtDescription1") as TextBox;
        HiddenField hdfID = row.FindControl("hdfID") as HiddenField;
        Literal ltrName1 = row.FindControl("ltrName1") as Literal;
        Literal ltrDescription1 = row.FindControl("ltrDescription1") as Literal;
        LinkButton lbtSave1 = row.FindControl("lbtSave1") as LinkButton;
        LinkButton lbtEdit1 = row.FindControl("lbtEdit1") as LinkButton;

        if (!CanManageProcess && (e.CommandName == "Edit" || e.CommandName == "Update" || e.CommandName == "Delete"))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn không có quyền thêm/sửa/xóa quy trình vận hành !')", true);
            return;
        }

        if (e.CommandName == "Edit")
        {
            if (ltrName1 != null) ltrName1.Visible = false;
            if (ltrDescription1 != null) ltrDescription1.Visible = false;
            if (txtDescription1 != null) txtDescription1.Visible = true;
            if (txtName1 != null) txtName1.Visible = true;
            if (lbtSave1 != null) lbtSave1.Visible = true;
            if (lbtEdit1 != null) lbtEdit1.Visible = false;
        }

        if (e.CommandName == "Update")
        {
            if (txtName1.Text.Trim() == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn cần nhập tên !')", true);
                return;
            }

            Category theloai = bustheloai.LayTheoID(Convert.ToInt32(hdfID.Value));
            theloai.Name = txtName1.Text.Trim();
            theloai.Description = txtDescription1.Text.Trim();
            theloai.ModifyDate = DateTime.Now;
            theloai.ModifyBy = Session["Username"].ToString();

            if (bustheloai.Sua(theloai))
            {
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật danh mục: " + theloai.Name);
                PopulateControls();
            }
        }

        if (e.CommandName == "Delete")
        {
            Category theloai = bustheloai.LayTheoID(Convert.ToInt32(hdfID.Value));
            if (bustheloai.Xoa(Convert.ToInt32(hdfID.Value)))
            {
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Xóa danh mục: " + theloai.Name);
                PopulateControls();
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không thể xóa được, vì đã chứa dữ liệu !')", true);
            }
        }
    }

    protected string FormatText(object value)
    {
        if (value == null)
            return "";
        return HttpUtility.HtmlEncode(value.ToString());
    }

    protected string FormatDescription(object value)
    {
        if (value == null || String.IsNullOrWhiteSpace(value.ToString()))
            return "Chưa có mô tả. Có thể bổ sung mô tả để người dùng hiểu rõ phạm vi của quy trình này.";
        return HttpUtility.HtmlEncode(value.ToString());
    }
}
