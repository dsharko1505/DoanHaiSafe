using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using SystemControl.ClassDB;
using SystemControl.Connect;
using SystemControl.Class;

public partial class View_Text_EditTextInternal : System.Web.UI.Page
{
    Category bustheloai = new Category();
    Text bustext = new Text();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            LoadCategory();
            PopulateControls();
        }
    }

    private void CheckAccess()
    {
        if (Session["UserID"] == null)
            Response.Redirect(Link.Login());
        else
        {
            int id = Convert.ToInt32(Session["UserID"].ToString());
            Permission busquyen = new Permission();
            if (!busquyen.KiemTraNhieuQuyen(id, "EditText"))
                Response.Redirect(Link.NoPermission());
        }
    }

    private void LoadCategory()
    {
        ddlHardCopy.DataValueField = "ID";
        ddlHardCopy.DataTextField = "Name";
        ddlHardCopy.DataSource = bustheloai.LayTatCa("Group_Text").OrderBy(b => b.Order);
        ddlHardCopy.DataBind();

        ddlCategory.DataValueField = "ID";
        ddlCategory.DataTextField = "Name";
        ddlCategory.DataSource = bustheloai.LayTatCa("Cat_Text").OrderBy(b => b.Name);
        ddlCategory.DataBind();

        ddlTextSource.DataValueField = "ID";
        ddlTextSource.DataTextField = "Name";
        ddlTextSource.DataSource = bustheloai.LayTatCa("Source_Text").OrderBy(b => b.Name);
        ddlTextSource.DataBind();
    }

    private void PopulateControls()
    {
        if (Request.QueryString["ID"] != null)
        {
            ltrTitle.Text = "Chỉnh sửa tài liệu";
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            SetData(bustext.LayTheoID(id));
        }
        else
        {
            ltrTitle.Text = "Thêm tài liệu";

            // Nếu đi từ trang Quy trình vận hành sang Thêm tài liệu,
            // tự chọn sẵn quy trình tương ứng trong combobox.
            if (Request.QueryString["HardCopyID"] != null)
            {
                int hardCopyID;
                if (Int32.TryParse(Request.QueryString["HardCopyID"], out hardCopyID))
                {
                    ListItem item = ddlHardCopy.Items.FindByValue(hardCopyID.ToString());
                    if (item != null)
                        ddlHardCopy.SelectedValue = hardCopyID.ToString();
                }
            }
        }
    }

    private void SetData(Text data)
    {
        if (data.Attachments != null)
            AddFiles.SetData(data.Attachments);

        txtDescription.Text = data.Description;

        if (data.CategoryID != null)
            ddlCategory.SelectedValue = data.CategoryID.ToString();

        if (data.HardCopyID != null)
            ddlHardCopy.SelectedValue = data.HardCopyID.ToString();

        if (data.TextSourceID != null)
            ddlTextSource.SelectedValue = data.TextSourceID.ToString();

        if (data.SignDate != null)
            txtSignDate.Text = Convert.ToDateTime(data.SignDate).ToString("dd/MM/yyyy");

        if (data.Deadline != null)
            txtTimeHanding.Text = Convert.ToDateTime(data.Deadline).ToString("dd/MM/yyyy");

        txtInternalNote.Text = data.InternalNote;
    }

    private void GetData(ref Text data)
    {
        data.Attachments = AddFiles.GetData();
        data.Description = txtDescription.Text;

        data.CategoryID = null;
        if (ddlCategory.SelectedValue != "0")
            data.CategoryID = Convert.ToInt32(ddlCategory.SelectedValue);

        data.HardCopyID = null;
        if (ddlHardCopy.SelectedValue != "0")
            data.HardCopyID = Convert.ToInt32(ddlHardCopy.SelectedValue);

        data.TextSourceID = null;
        if (ddlTextSource.SelectedValue != "0")
            data.TextSourceID = Convert.ToInt32(ddlTextSource.SelectedValue);

        data.SignDate = null;
        if (txtSignDate.Text != "")
            data.SignDate = DateTime.ParseExact(txtSignDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        data.Deadline = null;
        if (txtTimeHanding.Text != "")
            data.Deadline = DateTime.ParseExact(txtTimeHanding.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

        data.InternalNote = txtInternalNote.Text;
    }

    private bool KiemTraDieuKien()
    {
        string message = "";

        if (txtDescription.Text.Trim() == "")
            message += "Bạn chưa nhập tên tài liệu !";

        if (txtSignDate.Text.Trim() != "")
        {
            DateTime test;
            if (!DateTime.TryParseExact(txtSignDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out test))
            {
                if (message != "") message += "<br />";
                message += "Ngày ban hành không hợp lệ !";
            }
        }

        if (txtTimeHanding.Text.Trim() != "")
        {
            DateTime test;
            if (!DateTime.TryParseExact(txtTimeHanding.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out test))
            {
                if (message != "") message += "<br />";
                message += "Ngày hết hiệu lực không hợp lệ !";
            }
        }

        if (message != "")
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger";
            return false;
        }
        return true;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!KiemTraDieuKien()) return;

        if (Request.QueryString["ID"] != null)
        {
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            Text text = bustext.LayTheoID(id);
            GetData(ref text);
            text.ModifyBy = Session["Username"].ToString();
            text.ModifyDate = DateTime.Now;
            if (bustext.Sua(text))
            {
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật tài liệu: " + text.Description);
                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('Cập nhật tài liệu thành công !');window.location.href = '" + Link.TextInternalDetail(id) + "';", true);
            }
            else
            {
                lbMessage.Text = "Không cập nhật được !";
                lbMessage.CssClass = "text-danger";
            }
        }
        else
        {
            Text giaymoi = new Text();
            GetData(ref giaymoi);
            giaymoi.GroupID = 3;
            giaymoi.Views = 0;
            giaymoi.CreateDate = DateTime.Now;
            giaymoi.CreateBy = Session["Username"].ToString();
            int result = bustext.Them(giaymoi);
            if (result > 0)
            {
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm tài liệu: " + giaymoi.Description);
                ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                    "alert('Thêm tài liệu thành công !');window.location.href = '" + Link.TextInternalDetail(result) + "';", true);
            }
            else
            {
                lbMessage.Text = "Không thêm được !";
                lbMessage.CssClass = "text-danger";
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        txtDescription.Text = "";
        txtSignDate.Text = "";
        txtTimeHanding.Text = "";
        txtInternalNote.Text = "";
        ddlCategory.SelectedValue = "0";
        ddlHardCopy.SelectedValue = "0";
        ddlTextSource.SelectedValue = "0";
        AddFiles.RefreshForm();
    }
}
