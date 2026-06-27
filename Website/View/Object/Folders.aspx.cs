using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Object_Folders : System.Web.UI.Page
{
    Category bustheloai = new Category();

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
        else
        {
            string idModule = Request.QueryString["Module"] ?? "";
            if (idModule == "")
                Response.Redirect(Link.Notfound());

            int id = Convert.ToInt32(Session["UserID"].ToString());
            Permission busquyen = new Permission();

            if (!busquyen.KiemTraNhieuQuyen(id, "EditFolInternal") && !busquyen.KiemTraNhieuQuyen(id, "EdiFolderText"))
                Response.Redirect(Link.NoPermission());
        }
        return result;
    }
    private void PopulateControls()
    {
        string idModule = Request.QueryString["Module"] ?? "";
        NavText.Visible = false;
        NavDocument.Visible = false;
        txtDescription.Text = "10";

        if (idModule == "Fol_Document")
        {
            ltrTitle.Text = "Quản lý thể loại thông tin nội bộ";
            NavDocument.Visible = true;
        }
        if (idModule == "Fol_Photo")
        {
            ltrTitle.Text = "Quản lý thể loại hình ảnh";
            NavDocument.Visible = true;
        }
        if (idModule == "Fol_Video")
        {
            ltrTitle.Text = "Quản lý thể loại video";
            NavDocument.Visible = true;
        }

        if (idModule == "Fol_Project")
        {
            NavText.Visible = true;
            ltrTitle.Text = "Thể loại dự án";
        }

        if (idModule == "Fol_TextIn")
        {
            NavText.Visible = true;
            ltrTitle.Text = "Quản lý thể loại tài liệu đến";
        }
        if (idModule == "Fol_TextOut")
        {
            ltrTitle.Text = "Quản lý thể loại tài liệu đi";
            NavText.Visible = true;
        }
        if (idModule == "Fol_TextInternal")
        {
            ltrTitle.Text = "Quản lý thể loại tài liệu";
            NavText.Visible = true;
        }
        repCategory.DataSource = bustheloai.LayTatCa(idModule).OrderBy(b => b.ID);
        repCategory.DataBind();

        foreach (RepeaterItem row in repCategory.Items)
        {
            TextBox txtName1 = row.FindControl("txtName1") as TextBox;
            TextBox txtDescription1 = row.FindControl("txtDescription1") as TextBox;
            LinkButton lbtSave1 = row.FindControl("lbtSave1") as LinkButton;
            LinkButton lbtEdit1 = row.FindControl("lbtEdit1") as LinkButton;
            Literal ltrName1 = row.FindControl("ltrName1") as Literal;
            Literal ltrDescription1 = row.FindControl("ltrDescription1") as Literal;
            txtDescription1.Visible = false;
            txtName1.Visible = false;
            lbtSave1.Visible = false;
            lbtEdit1.Visible = true;
            ltrName1.Visible = true;
            ltrDescription1.Visible = true;
        }
    }

    protected void lbtSave_Click(object sender, EventArgs e)
    {
        int thutu = 0;
        if (txtName.Text.Trim() == "")
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn cần nhập tên thể loại !')", true);
        }
        if (!Int32.TryParse(txtDescription.Text, out thutu))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Thứ tự phải là số !')", true);
        }
        else
        {
            Category theloai = new Category();
            theloai.Name = txtName.Text;
            theloai.Order = thutu;
            theloai.ModuleID = Request.QueryString["Module"];
            theloai.CreateDate = DateTime.Now;
            theloai.CreateBy = Session["Username"].ToString();
            int id = bustheloai.Them(theloai);
            if (id > 0)
            {
                txtName.Text = "";
                txtDescription.Text = "10";
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm thể loại: " + theloai.Name);
                PopulateControls();
            }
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
        if (e.CommandName == "Edit")
        {
            ltrName1.Visible = false;
            ltrDescription1.Visible = false;
            txtDescription1.Visible = true;
            txtName1.Visible = true;
            lbtSave1.Visible = true;
            lbtEdit1.Visible = false;
        }
        if (e.CommandName == "Update")
        {
            int thutu = 0;
            if (txtName1.Text.Trim() == "")
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn cần nhập tên thể loại !')", true);
            }
            else if (!Int32.TryParse(txtDescription1.Text, out thutu))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Thứ tự phải là số !')", true);
            }
            else
            {
                Category theloai = bustheloai.LayTheoID(Convert.ToInt32(hdfID.Value));
                theloai.Name = txtName1.Text;
                theloai.Order = thutu;
                theloai.ModifyDate = DateTime.Now;
                theloai.ModifyBy = Session["Username"].ToString();

                if (bustheloai.Sua(theloai))
                {
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật thể loại: " + theloai.Name);
                    PopulateControls();
                }
            }
        }
        if (e.CommandName == "Delete")
        {
            Category theloai = bustheloai.LayTheoID(Convert.ToInt32(hdfID.Value));
            if (bustheloai.Xoa(Convert.ToInt32(hdfID.Value)))
            {
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Xóa thể loại: " + theloai.Name);
                PopulateControls();
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không thể xóa được. Vì đã chứa dữ liệu !')", true);
            }
        }
    }
}