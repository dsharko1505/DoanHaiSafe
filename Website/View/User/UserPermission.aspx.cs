using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_User_UserPermission : System.Web.UI.Page
{
    Permission busquyen = new Permission();
    User_Permission busndquyen = new User_Permission();
    User busnguoidung = new User();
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
            User user = busnguoidung.LayTheoID(id);
            Permission busquyen = new Permission();
            if (!(user.TypeID == "Admin" || busquyen.KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditUserPermission")))
                Response.Redirect(Link.NoPermission());
        }
        return result;
    }
    private void PopulateControls()
    {
        string id = Request.QueryString["ID"] ?? "";
        if (id != "")
        {
            id = Encode.Decrypt(id);
            User user = busnguoidung.LayTheoID(Convert.ToInt32(id));
            lbTitleSmall.Text = "Tài khoản: " + user.Username;
            List<Permission> dsQuyen = new List<Permission>();
            List<Permission> allQuyen = busquyen.LayTatCa();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Work"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "Work"));
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Meeting"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "Meeting"));
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Notification"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "Notification"));
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Text"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "Text"));
            
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Internal"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "Internal"));
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "ReceiptPayment"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "ReceiptPayment"));
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Service"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "Service"));
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "VacationTime"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "VacationTime"));
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Estate"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "Estate"));
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "WorkSchedule"))
                dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "WorkSchedule"));
            dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "User"));
            dsQuyen.AddRange(allQuyen.Where(b => b.IDModule == "System"));
            repPermission.DataSource = dsQuyen;
            repPermission.DataBind();

            foreach (RepeaterItem row in repPermission.Items)
            {
                HiddenField hdfID = row.FindControl("hdfID") as HiddenField;
                Literal ltrCheckbox = row.FindControl("ltrCheckbox") as Literal;
                //if(user.TypeID == "GD" || user.TypeID == "PGD")
                //    ltrCheckbox.Text = "<input type=\"checkbox\" value=\"" + hdfID.Value + "\" name=\"table_records\" checked />";
                //else 
                if (busquyen.KiemTraQuyenHan(Convert.ToInt32(id), hdfID.Value))
                    ltrCheckbox.Text = "<input type=\"checkbox\" value=\"" + hdfID.Value + "\" name=\"table_records\" checked />";
                else 
                    ltrCheckbox.Text = "<input type=\"checkbox\" value=\"" + hdfID.Value + "\" name=\"table_records\" />";
            }
        }
        else Response.Redirect(Link.Users());
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect(Link.Users());
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string listQuyen = Request.Form["table_records"] ?? "";
        string id = Request.QueryString["ID"] ?? "";
        if (id != "")
        {
            id = Encode.Decrypt(id);
            User user = busnguoidung.LayTheoID(Convert.ToInt32(id));
            bool kq = busndquyen.SuaNhieu(listQuyen, Convert.ToInt32(id));
            if (kq)
            {
                lbMessage.Text = "Đã cập nhật thành công quyền tài khoản này !";
                lbMessage.CssClass = "text-success";
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Phân quyền cho tài khoản: " + user.Username);
                PopulateControls();
            }
            else
            {
                lbMessage.Text = "Cập nhật bị lỗi. Hãy kiểm tra lại !";
                lbMessage.CssClass = "text-danger icon";
                PopulateControls();
            }
        }
        else Response.Redirect(Link.Users());
    }
}