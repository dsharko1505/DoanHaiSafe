using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_EditCalendar : System.Web.UI.Page
{
    CalendarWork busnotice = new CalendarWork();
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
            ltrTitle.Text = "Chỉnh sửa lịch làm việc";
            int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
            CalendarWork giaymoi = busnotice.LayTheoID(id);
            if (giaymoi.CreateBy != Session["Username"].ToString())
                Response.Redirect(Link.NoPermission());
            SetData(giaymoi);
            btnSubmit.CssClass += " btn-required";
        }
        else
        {
            ltrTitle.Text = "Thêm lịch làm việc";
        }
    }

    private void RefreshForm()
    {
        txtContent.Text = "";
        AddFiles.RefreshForm();
        txtName.Text = "";
        txtStartTime.Text = "";
        txtEndTime.Text = "";
        txtPlace.Text = "";
        ViewSelected.RefreshForm();
    }

    private bool KiemTraDieuKien()
    {
        bool result = true;
        string message = "";
        if (txtName.Text.Length > 300)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Tên lịch làm việc phải < 300 ký tự !";
            result = false;
        }

        if (txtStartTime.Text.Trim() != "")
        {
            DateTime test = new DateTime();
            if (!DateTime.TryParseExact(txtStartTime.Text, "dd/MM/yyyy HH:mm",
                       CultureInfo.InvariantCulture,
                       DateTimeStyles.None,
                       out test))
            {
                if (message != String.Empty)
                    message += "<br />";
                message += "Thời gian bắt đầu không hợp lệ !";
                result = false;
            }
        }

        if (txtEndTime.Text.Trim() != "")
        {
            DateTime test = new DateTime();
            if (!DateTime.TryParseExact(txtEndTime.Text, "dd/MM/yyyy HH:mm",
                       CultureInfo.InvariantCulture,
                       DateTimeStyles.None,
                       out test))
            {
                if (message != String.Empty)
                    message += "<br />";
                message += "Thời gian kết thúc không hợp lệ !";
                result = false;
            }

        }

        if (txtEndTime.Text.Trim() != "" && txtStartTime.Text.Trim() != "")
        {
            DateTime test1 = new DateTime();
            DateTime test2 = new DateTime();
            if (DateTime.TryParseExact(txtStartTime.Text, "dd/MM/yyyy HH:mm",
                       CultureInfo.InvariantCulture,
                       DateTimeStyles.None,
                       out test1) && DateTime.TryParseExact(txtEndTime.Text, "dd/MM/yyyy HH:mm",
                       CultureInfo.InvariantCulture,
                       DateTimeStyles.None,
                       out test2))
            {
                if (DateTime.Compare(test1, test2) > 0)
                {
                    if (message != String.Empty)
                        message += "<br />";
                    message += "Thời gian bắt đầu phải bé hơn thời gian kết thúc !";
                    result = false;
                }
            }
        }

        if (txtPlace.Text.Length > 500)
        {
            if (message != String.Empty)
                message += "<br />";
            message += "Địa điểm phải < 500 ký tự !";
            result = false;
        }

        if (!result)
        {
            lbMessage.Text = message;
            lbMessage.CssClass = "text-danger icon";
        }
        return result;
    }

    private void SetData(CalendarWork calendar)
    {
        if(calendar.Attachments != null)
            AddFiles.SetData(calendar.Attachments);
        txtContent.Text = calendar.Content;
        txtName.Text = calendar.Name;
        txtStartTime.Text = Convert.ToDateTime(calendar.StartTime).ToString("dd/MM/yyyy HH:mm");
        txtEndTime.Text = Convert.ToDateTime(calendar.EndTime).ToString("dd/MM/yyyy HH:mm");
        txtPlace.Text = calendar.Place;
        ViewSelected.SetData((new UserInObject()).LayTheoDoiTuong("Calendar", calendar.ID));
    }

    private void GetData(ref CalendarWork calendar)
    {
        calendar.Attachments = AddFiles.GetData();
        calendar.Content = txtContent.Text;
        calendar.StartTime = DateTime.ParseExact(txtStartTime.Text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        calendar.EndTime = DateTime.ParseExact(txtEndTime.Text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        calendar.Name = txtName.Text;
        calendar.Place = txtPlace.Text;
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (KiemTraDieuKien())
        {
            if (Request.QueryString["ID"] != null)
            {
                int id = Convert.ToInt32(Encode.Decrypt(Request.QueryString["ID"]));
                CalendarWork calendar = busnotice.LayTheoID(id);
                GetData(ref calendar);
                calendar.ModifyDate = DateTime.Now;
                calendar.ModifyBy = Session["Username"].ToString();
                if (busnotice.Sua(calendar))
                {
                    (new UserInObject()).XoaTheoDoiTuong("Calendar", id);
                    ViewSelected.ThemUserVaoDoiTuong("Calendar", id, 0);
                    (new SendMessage()).SendMessageCalendarLamViec(calendar, Convert.ToInt32(Session["UserID"]), "Edit");
                    //(new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Cập nhật lịch làm việc: " + calendar.Name);
                    //lbMessage.Text = "Cập nhật lịch làm việc thành công !";
                    //lbMessage.CssClass = "text-success";
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Cập nhật lịch làm việc thành công !');window.location.href = '" + Link.CalendarDetail(id) + "';", true);
                }
            }
            else
            {
                CalendarWork calendar = new CalendarWork();
                GetData(ref calendar);
                calendar.Status = 1;
                calendar.Views = 0;
                calendar.CreateDate = DateTime.Now;
                calendar.CreateBy = Session["Username"].ToString();
                int id = busnotice.Them(calendar);
                if (id > 0)
                {
                    calendar.ID = id;
                    ViewSelected.ThemUserVaoDoiTuong("Calendar", id, 0);
                    (new SendMessage()).SendMessageCalendarLamViec(calendar, Convert.ToInt32(Session["UserID"]), "Add");
                    //(new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Thêm lịch làm việc: " + calendar.Name);
                    //lbMessage.Text = "Thêm lịch làm việc thành công !";
                    //lbMessage.CssClass = "text-success";
                    //RefreshForm();
                    ScriptManager.RegisterStartupScript(this, GetType(), "ServerControlScript",
                        "alert('Thêm lịch làm việc thành công !');window.location.href = '" + Link.CalendarDetail(id) + "';", true);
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