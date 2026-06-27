using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_User_SystemSetting : System.Web.UI.Page
{
    SystemSetting buscauhinh = new SystemSetting();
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
            if (!busquyen.KiemTraQuyenHan(id, "System"))
                Response.Redirect(Link.NoPermission());
        }
        return result;
    }

    private void PopulateControls()
    {
        hplLogs.NavigateUrl = Link.SystemLogs();
        hplHome.NavigateUrl = Link.Home();
        pnUnitsent.Visible = false;
        pnExpireNotification.Visible = false;
        pnProjectTime.Visible = false;
        pnExecutionTime.Visible = false;

        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "InExForm"))
        {
            pnUnitReceive.Visible = true;
            txtUnitReceive.Text = buscauhinh.GetUnitReceive().Value;
        }
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Meeting"))
        {
            pnUnitsent.Visible = true;
            txtUnitSent.Text = buscauhinh.GetUnitSent().Value;
        }
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Notification"))
        {
            pnExpireNotification.Visible = true;
            txtExpireNotification.Text = buscauhinh.GetExpireNotification().Value;
        }
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Work"))
        {
            pnProjectTime.Visible = true;
            pnExecutionTime.Visible = true;
            txtProjectTime.Text = buscauhinh.GetProjectTime().Value;
            txtExecutionTime.Text = buscauhinh.GetExecutionTime().Value;
        }
        if (!Convert.ToBoolean(Session["IsAdmin"]))
            btnReInstall.Visible = false;
        txtPageSize.Text = buscauhinh.GetPageSize().Value;
        txtUpdatePassword.Text = buscauhinh.GetUpdatePassword().Value;
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect(Link.Home());
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Meeting"))
            if (txtUnitSent.Text.Length > 300)
            {
                if (message != String.Empty)
                    message += "<br />";
                message += "Đơn vị gửi phải < 300 ký tự !";
                result = false;
            }
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "InExForm"))
            if (txtUnitReceive.Text.Length > 300)
            {
                if (message != String.Empty)
                    message += "<br />";
                message += "Đơn vị tiếp nhận (Kính gửi) < 300 ký tự !";
                result = false;
            }
        int tryint = 0;
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Notification"))
            if (!Int32.TryParse(txtExpireNotification.Text, out tryint))
            {
                if (message != String.Empty)
                    message += "<br />";
                message += "Thời gian thông báo hiệu lực phải là số !";
                result = false;
            }
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Work"))
        {
            if (!Int32.TryParse(txtExecutionTime.Text, out tryint))
            {
                if (message != String.Empty)
                    message += "<br />";
                message += "Thời gian xử lý công việc phải là số !";
                result = false;
            }

            if (!Int32.TryParse(txtProjectTime.Text, out tryint))
            {
                if (message != String.Empty)
                    message += "<br />";
                message += "Thời gian thực hiện dự án phải là số !";
                result = false;
            }
        }
        if (!Int32.TryParse(txtPageSize.Text, out tryint))
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Kích thước trang phải là số !";
            result = false;
        }

        if (!result)
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
        }
        return result;
    }

    private void UpdateSetting()
    {
        Application["PageSize"] = buscauhinh.GetPageSize().Value;
        Application["LimitSystemLog"] = 1000;
        Application["ExecutionTime"] = buscauhinh.GetExecutionTime().Value;
        Application["ProjectTime"] = buscauhinh.GetProjectTime().Value;
        Application["UpdatePassword"] = buscauhinh.GetUpdatePassword().Value;
        Application["ExpireNotification"] = buscauhinh.GetExpireNotification().Value;
        Application["UnitSent"] = buscauhinh.GetUnitSent().Value;
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (KiemTraDieuKien())
        {
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Meeting"))
            {
                SystemSetting UnitSent = buscauhinh.GetUnitSent();
                UnitSent.Value = txtUnitSent.Text;
                UnitSent.ModifyBy = Session["Username"].ToString();
                UnitSent.ModifyDate = DateTime.Now;
                buscauhinh.Sua(UnitSent);
            }
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "InExForm"))
            {
                SystemSetting UnitReceive = buscauhinh.GetUnitSent();
                UnitReceive.Value = txtUnitReceive.Text;
                UnitReceive.ModifyBy = Session["Username"].ToString();
                UnitReceive.ModifyDate = DateTime.Now;
                buscauhinh.Sua(UnitReceive);
            }
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Notification"))
            {
                SystemSetting ExpireNotification = buscauhinh.GetExpireNotification();
                ExpireNotification.Value = txtExpireNotification.Text;
                ExpireNotification.ModifyBy = Session["Username"].ToString();
                ExpireNotification.ModifyDate = DateTime.Now;
                buscauhinh.Sua(ExpireNotification);
            }
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Work"))
            {
                SystemSetting ExecutionTime = buscauhinh.GetExecutionTime();
                ExecutionTime.Value = txtExecutionTime.Text;
                ExecutionTime.ModifyBy = Session["Username"].ToString();
                ExecutionTime.ModifyDate = DateTime.Now;
                buscauhinh.Sua(ExecutionTime);

                SystemSetting ProjectTime = buscauhinh.GetProjectTime();
                ProjectTime.Value = txtProjectTime.Text;
                ProjectTime.ModifyBy = Session["Username"].ToString();
                ProjectTime.ModifyDate = DateTime.Now;
                buscauhinh.Sua(ProjectTime);
            }
            SystemSetting PageSize = buscauhinh.GetPageSize();
            PageSize.Value = txtPageSize.Text;
            PageSize.ModifyBy = Session["Username"].ToString();
            PageSize.ModifyDate = DateTime.Now;
            buscauhinh.Sua(PageSize);
            SystemSetting UpdatePassword = buscauhinh.GetUpdatePassword();
            UpdatePassword.Value = txtUpdatePassword.Text;
            UpdatePassword.ModifyBy = Session["Username"].ToString();
            UpdatePassword.ModifyDate = DateTime.Now;
            buscauhinh.Sua(UpdatePassword);
            UpdateSetting();

            lbMessage.Text = "Cấu hình hệ thống đã được cập nhật !";
            lbMessage.CssClass = "text-success";
        }
    }

    protected void btnReInstall_Click(object sender, EventArgs e)
    {
        new SystemSetting().ReInstallDatabase();
    }
}