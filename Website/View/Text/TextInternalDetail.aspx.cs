using System;
using System.Web.UI;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Text_TextInternalDetail : System.Web.UI.Page
{
    Text busgmh = new Text();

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
    }

    private void PopulateControls()
    {
        int id = 0;
        if (!Int32.TryParse(Encode.Decrypt(Request.QueryString["ID"]), out id))
            Response.Redirect(Link.Notfound());

        (new Message()).SuaTrangThai(Convert.ToInt32(Session["UserID"]), "Text", id, true);
        (new UserInObject()).CongLuotXem(Convert.ToInt32(Session["UserID"]), "Text", id);

        Text data = busgmh.LayTheoID(id);
        if (data == null)
            Response.Redirect(Link.Notfound());


        // Tiêu đề & meta
        ltrProjectName.Text = data.Description;
        if (data.CreateDate != null)
            lbInfo.Text = "Tạo bởi: " + (new SendMessage()).LayNameUser(data.CreateBy)
                        + ", vào lúc " + Helper.ShowDateTime(Convert.ToDateTime(data.CreateDate));

        // Thông tin cơ bản
        if (data.CategoryID != null)
            ltrCategory.Text = (new Category()).LayTheoID(Convert.ToInt32(data.CategoryID)).Name;
        if (data.HardCopyID != null)
            ltrHardCopy.Text = (new Category()).LayTheoID(Convert.ToInt32(data.HardCopyID)).Name;
        if (data.TextSourceID != null)
            ltrSourceText.Text = (new Category()).LayTheoID(Convert.ToInt32(data.TextSourceID)).Name;

        // File đính kèm
        if (data.Attachments != null && data.Attachments.Trim() != "")
            AttractmentList.ShowListFile("File đính kèm", data.Attachments);
        else
            AttractmentList.Visible = false;

        // Thông tin thời gian
        if (data.SignDate != null)
            ltrSignDate.Text = Helper.ShowDate(Convert.ToDateTime(data.SignDate));
        if (data.Deadline != null)
            ltrDeadline.Text = Helper.ShowDate(Convert.ToDateTime(data.Deadline));

        // Thông tin khác
        ltrInternalNote.Text = data.InternalNote;

        // Nút chỉnh sửa (chỉ admin/người có quyền)
        hplEdit.Visible = false;
        if ((new GetControl()).ShowTextControl(Convert.ToInt32(Session["UserID"]), Session["Username"].ToString(), data))
        {
            hplEdit.Visible = true;
            hplEdit.NavigateUrl = Link.EditTextInternal(data.ID);
        }
    }
}
