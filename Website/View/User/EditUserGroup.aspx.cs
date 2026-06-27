using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_User_EditUserGroup : System.Web.UI.Page
{
    UserGroup busnhomnguoidung = new UserGroup();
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
            int id = Convert.ToInt32(Session["UserID"].ToString());
            Permission busquyen = new Permission();
            if (!busquyen.KiemTraQuyenHan(id, "EditUserGroup"))
                Response.Redirect(Link.NoPermission());
        }
        return result;
    }

    private void PopulateControls()
    {
        if (Request.QueryString["ID"] != null)
        {
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            UserGroup group = busnhomnguoidung.LayTheoID(id);
            if (group != null)
                SetData(group);
            else Response.Redirect(Link.UserGroups());
            ltrTitle.Text = "Chỉnh sửa phòng ban";
            if (group.ParentID != null)
            {                
                UserGroup data = busnhomnguoidung.LayTheoID(Convert.ToInt32(group.ParentID));
                ltrTitleSub.Text = "Phòng ban: " + group.Name;
            }
            btnCancel.Text = "Hủy";
            btnSubmit.Text = "Lưu";
            
        }        
        else
        {
            ltrTitle.Text = "Thêm phòng ban mới";
            if (Request.QueryString["Parent"] != null)
            {
                ltrTitle.Text = "Thêm ban mới";
                int idparent = Convert.ToInt32(Encode.Decrypt(Request.QueryString["Parent"]));
                UserGroup group = busnhomnguoidung.LayTheoID(idparent);
                ltrTitleSub.Text = "Phòng: " + group.Name;
            }
            btnCancel.Text = "Xóa";
            btnSubmit.Text = "Thêm";
        }
    }

    private void RefreshForm()
    {
        txtDescription.Text = "";
        txtGroupname.Text = "";
        txtOrder.Text = "10";
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (txtGroupname.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Tên phải < 300 ký tự !";
            result = false;
        }
        if (txtDescription.Text.Length > 500)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Mô tả phải < 500 ký tự !";
            result = false;
        }
        int temp;
        if (!Int32.TryParse(txtOrder.Text, out temp))
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Thứ tự phải nhập số !";
            result = false;
        }
        if (!result)
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
        }
        return result;
    }

    private void SetData(UserGroup data)
    {
        txtOrder.Text = data.Order.ToString();
        txtDescription.Text = data.Description;
        txtGroupname.Text = data.Name;
    }

    private void GetData(ref UserGroup data)
    {
        data.Name = txtGroupname.Text;

        if (txtOrder.Text == "")
            data.Order = 10;
        else data.Order = Convert.ToInt32(txtOrder.Text);
        data.Description = txtDescription.Text;
        if(Request.QueryString["Parent"] != null)
            data.ParentID = Convert.ToInt32(Encode.Decrypt(Request.QueryString["Parent"]));
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (KiemTraDieuKien())
        {
            if (Request.QueryString["ID"] != null)
            {
                int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
                UserGroup group = busnhomnguoidung.LayTheoID(id);
                GetData(ref group);
                group.ModifyDate = DateTime.Now;
                group.ModifyBy = Session["Username"].ToString();
                bool result = busnhomnguoidung.Sua(group);
                if (result)
                {
                    lbMessage.Text = "Cập nhật thông tin đơn vị thành công !";
                    if (group.ParentID != null)
                        lbMessage.Text = "Cập nhật thông tin phòng ban thành công !";
                    lbMessage.CssClass = "text-success";
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật phòng ban: " + group.Name);
                    Response.Redirect(Link.UserGroups() + "?result=2");
                    //ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                    //    " setTimeout(function(){ window.location.href = '"+ Link.UserGroups() +"' },1000);", true);
                }
                else
                {
                    lbMessage.Text = "Không cập nhật được !";
                    lbMessage.CssClass = "text-danger icon";
                }
            }
            else
            {                
                UserGroup data = new UserGroup();
                GetData(ref data);
                data.CreateDate = DateTime.Now;
                data.CreateBy = Session["Username"].ToString();
                if (new UserGroup().TimKiem(data.Name).Count == 0)
                {
                    int result = busnhomnguoidung.Them(data);
                    if (result > 0)
                    {
                        lbMessage.Text = "Thêm đơn vị thành công !";
                        if (Request.QueryString["Parent"] != null)
                            lbMessage.Text = "Thêm thông tin phòng ban thành công !";
                        lbMessage.CssClass = "text-success";
                        (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm phòng ban: " + data.Name);
                        //RefreshForm();
                        Response.Redirect(Link.UserGroups() + "?result=1");
                    }
                    else
                    {
                        lbMessage.Text = "Không thêm được !";
                        lbMessage.CssClass = "text-danger icon";
                    }
                }
                else
                {
                    lbMessage.Text = "Không thêm được. Phòng ban đã tồn tại !";
                    lbMessage.CssClass = "text-danger icon";
                } 
                    
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["ID"] != null)
            Response.Redirect(Link.UserGroups());
        else RefreshForm();
    }

}