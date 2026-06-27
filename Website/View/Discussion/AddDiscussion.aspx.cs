using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Discussion_AddDiscussion : System.Web.UI.Page
{
    Discussion bustraodoi = new Discussion();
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

    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (txtName.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Tên thảo luận phải < 300 ký tự !";
            result = false;
        }
        if (txtContent.Text.Trim() == "")
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Bạn chưa nhập nội dung thảo luận !";
            result = false;
        }
        if (!ViewSelected.KiemTraDieuKien())
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Bạn chưa chọn người tham gia thảo luận !";
            result = false;
        }
        if (!result)
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
        }
        return result;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (KiemTraDieuKien())
        {
            Discussion data = new Discussion();
            data.Name = txtName.Text;
            data.Content = txtContent.Text;
            data.Attachments = AddFiles.GetData();
            data.CreateBy = Session["Username"].ToString();
            data.CreateDate = DateTime.Now;
            int id = bustraodoi.Them(data);
            if (id > 0)
            {
                data.ID = id;
                UserInObject nguoidungin = new UserInObject();
                nguoidungin.ObjectID = id;
                nguoidungin.ModuleID = "Discussion";
                nguoidungin.UserID = Convert.ToInt32(Session["UserID"]);
                nguoidungin.Views = 1;
                nguoidungin.Role = 0;
                nguoidungin.CreateDate = DateTime.Now;
                nguoidungin.CreateBy = Session["Username"].ToString();
                ViewSelected.ThemUserVaoDoiTuong("Discussion", id, 0);
                (new UserInObject()).Them(nguoidungin);
                (new SendMessage()).SendMessageThemTraoDoi(data, Convert.ToInt32(Session["UserID"]));
                //(new NhatKyHeThong()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm chủ đề thảo luận: " + data.Name);
                Response.Redirect(Link.DiscussionDetail(id)+"&result=1");
                //ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                //    "alert('Thêm thảo luận thành công !');window.location.href = '" + Link.DiscussionDetail(id) + "';", true);
            }
            else
            {
                lbMessage.Text = "Không thêm được !";
                lbMessage.CssClass = "text-danger icon";
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {

    }
}