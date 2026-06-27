using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_EditBusinessCard : System.Web.UI.Page
{
    BusinessCard busnotice = new BusinessCard();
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
        if (Request.QueryString["ID"] != null)
        {
            ltrTitle.Text = "Chỉnh sửa danh thiếp";
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            BusinessCard giaymoi = busnotice.LayTheoID(id);
            SetData(giaymoi);
            btnSubmit.CssClass += " btn-required";
        }
        else
        {
            ltrTitle.Text = "Thêm danh thiếp";
        }
    }

    private void RefreshForm()
    {
        txtAddress.Text = "";
        txtEmail.Text = "";
        txtName.Text = "";
        txtNote.Text = "";
        txtPhone.Text = "";
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (txtName.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Họ tên phải < 300 ký tự !";
            result = false;
        }
        if (txtAddress.Text.Length > 500)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Địa chỉ phải < 300 ký tự !";
            result = false;
        }
        if (txtEmail.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Email phải < 300 ký tự !";
            result = false;
        }
        if (txtPhone.Text.Length > 50)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Số điện thoại phải < 300 ký tự !";
            result = false;
        }
        if (txtPhone.Text != "" && !Helper.CheckInt32(txtPhone.Text))
        {
            message += "Điện thoại phải là số !";
            result = false;
        }

        if (txtEmail.Text != "" && !Helper.CheckEmail(txtEmail.Text))
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Địa chỉ mail không hợp lệ !";
            result = false;
        }
        if (!result)
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
        }
        return result;
    }

    private void SetData(BusinessCard media)
    {
        txtAddress.Text = media.Address;
        txtEmail.Text = media.Email;
        txtName.Text = media.FullName;
        txtNote.Text = media.Note;
        txtPhone.Text = media.Phone;
    }

    private void GetData(ref BusinessCard media)
    {
        media.Address = txtAddress.Text;
        media.Email = txtEmail.Text;
        media.FullName = txtName.Text;
        media.Note = txtNote.Text;
        media.Phone = txtPhone.Text;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (KiemTraDieuKien())
        {
            if (Request.QueryString["ID"] != null)
            {
                int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
                BusinessCard media = busnotice.LayTheoID(id);
                GetData(ref media);
                media.ModifyDate = DateTime.Now;
                media.ModifyBy = Session["Username"].ToString();
                if (busnotice.Sua(media))
                {
                    (new UserInObject()).XoaTheoDoiTuong("PDocument", id);

                    //(new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật hồ sơ: " + media.Name);
                    //lbMessage.Text = "Cập nhật hồ sơ thành công !";
                    //lbMessage.CssClass = "text-success";
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Cập nhật danh thiếp thành công !');window.location.href = '" + Link.BusinessCardDetail(id) + "';", true);
                }
            }
            else
            {
                BusinessCard media = new BusinessCard();
                GetData(ref media);
                media.CreateDate = DateTime.Now;
                media.CreateBy = Session["Username"].ToString();
                int id = busnotice.Them(media);
                if (id > 0)
                {
                    media.ID = id;
                    //(new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm hồ sơ cá nhân: " + media.Name);
                    //lbMessage.Text = "Thêm hồ sơ thành công !";
                    //lbMessage.CssClass = "text-success";
                    //RefreshForm();
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Thêm danh thiếp thành công !');window.location.href = '" + Link.BusinessCardDetail(id) + "';", true);
                }
                else
                {
                    lbMessage.Text = "Không thêm được !";
                    lbMessage.CssClass = "text-danger icon";
                }
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        RefreshForm();
    }

}