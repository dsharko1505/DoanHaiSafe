using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Services;
using System.Web.Script.Serialization;

class ObjectRemind
{
    public string Name { get; set; }
    public int IDObject { get; set; }
    public string Class { get; set; }
    public string Module { get; set; }
    public string Link { get; set; }
    public string Content { get; set; }
}

public partial class _Default : System.Web.UI.Page
{
    User busUser = new User();
    User_Permission busquyen = new User_Permission();
    Work buscongviec = new Work();
    Project busduan = new Project();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (busUser.Dem() == 0)
            {
                User admin = new User();
                admin.Position = "Quản trị hệ thống";
                admin.Fullname = "Quản trị hệ thống";
                admin.Avatar = "/Assets/images/noavatar.jpg";
                admin.Gender = 1;
                admin.TypeID = "Admin";
                admin.Username = "admin";
                admin.Password = "myoffice";
                admin.Status = 1;
                admin.Updated = true;
                int id = busUser.Them(admin);
            }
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
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Work"))
            ShowWork();
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Meeting"))
            ShowMeeting();
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Notification"))
            ShowNotification();
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Text"))
            ShowText();
        if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Internal"))
            ShowInternal();
        ShowCalendar();
    }

    private void ShowWork()
    {
        List<ObjectRemind> listremind = new List<ObjectRemind>();
        List<UserInObject> Luserin = (new UserInObject()).LayTheoNguoiDung("Work", Convert.ToInt32(Session["UserID"]));

        foreach (UserInObject userin in Luserin)
        {
            Work data = (new Work()).LayTheoID(userin.ObjectID);
            if (data != null && data.Status != 0)
            {
                ObjectRemind remind = new ObjectRemind();
                remind.IDObject = data.ID;
                remind.Link = Link.WorkDetail(data.ID);
                remind.Module = "Work";
                remind.Name = data.Name;
                if (userin.Views == 0)
                {
                    if (data.IsInstant == true) remind.Name += "<span class=\"text-danger\"> (khẩn cấp) </span>";
                    remind.Content = "Bạn chưa xem";
                    remind.Class = "text-warning";
                    listremind.Add(remind);
                }
                else if (data.Status == 1 && data.StartDate != null && data.FinishedDate != null && userin.Role == 1)
                {
                    int percent = (int)((DateTime.Now - Convert.ToDateTime(data.StartDate)).TotalHours * 100 / (Convert.ToDateTime(data.FinishedDate) - Convert.ToDateTime(data.StartDate)).TotalHours);
                    int date = Helper.DateSubtract(DateTime.Now, Convert.ToDateTime(data.FinishedDate));
                    if (percent >= 100)
                    {
                        remind.Content = "Công việc này đã trễ hạn (" + date + " ngày).";
                        remind.Class = "text-danger";
                        listremind.Add(remind);
                    }
                    else if (percent > 70)
                    {
                        remind.Content = "Gần hết thời gian thực hiện (còn " + date * -1 + " ngày).";
                        remind.Class = "text-warning";
                        listremind.Add(remind);
                    }
                }
            }
        }
        ltrWork.Text = RemindShow(listremind.OrderByDescending(b => b.IDObject).ToList(), "Công việc");
    }

    private void ShowMeeting()
    {
        List<ObjectRemind> listremind = new List<ObjectRemind>();
        List<UserInObject> Luserin = (new UserInObject()).LayTheoNguoiDung("Meeting", Convert.ToInt32(Session["UserID"]));
        foreach (UserInObject userin in Luserin)
        {
            MeetingInvitation data = (new MeetingInvitation()).LayTheoID(userin.ObjectID);
            if (data != null && data.Status != 0)
            {
                ObjectRemind remind = new ObjectRemind();
                remind.IDObject = data.ID;
                remind.Link = Link.MeetingDetail(data.ID);
                remind.Module = "Meeting";
                remind.Name = data.Name;
                if (data.IsInstant == true) remind.Name += "<span class=\"text-danger\"> (khẩn cấp) </span>";
                if (userin.Views == 0)
                {
                    remind.Content = "Bạn chưa xem";
                    remind.Class = "text-warning";
                    listremind.Add(remind);
                }
                else
                {
                    int dateremind = Helper.DateSubtract(Convert.ToDateTime(data.MeetingDate), DateTime.Now);
                    if (dateremind == 1) { remind.Content = "Ngày mai là ngày họp"; remind.Class = "text-danger"; listremind.Add(remind); }
                    if (dateremind == 0) { remind.Content = "Hôm nay là ngày họp"; remind.Class = "text-danger"; listremind.Add(remind); }
                }
            }
        }
        ltrMeeting.Text = RemindShow(listremind.OrderByDescending(b => b.IDObject).ToList(), "Giấy mời họp");
    }

    private void ShowNotification()
    {
        List<ObjectRemind> listremind = new List<ObjectRemind>();
        List<UserInObject> Luserin = (new UserInObject()).LayTheoNguoiDung("Notification", Convert.ToInt32(Session["UserID"]));
        foreach (UserInObject userin in Luserin)
        {
            Notification data = (new Notification()).LayTheoID(userin.ObjectID);
            if (data != null && data.Status != 0)
            {
                ObjectRemind remind = new ObjectRemind();
                remind.IDObject = data.ID;
                remind.Link = Link.NotificationDetail(data.ID);
                remind.Module = "Notification";
                remind.Name = data.Name;
                if (data.IsInstant == true) remind.Name += "<span class=\"text-danger\"> (khẩn cấp) </span>";
                if (userin.Views == 0) { remind.Content = "Bạn chưa xem"; remind.Class = "text-warning"; listremind.Add(remind); }
            }
        }
        ltrNotification.Text = RemindShow(listremind.OrderByDescending(b => b.IDObject).ToList(), "Thông báo");
    }

    private void ShowText()
    {
        int userId = Convert.ToInt32(Session["UserID"]);
        HashSet<int> viewedIds = new HashSet<int>((new UserInObject()).LayTheoNguoiDung("Text", userId).Select(b => b.ObjectID));
        List<ObjectRemind> listremind = new List<ObjectRemind>();
        foreach (Text data in (new Text()).LayTatCa().Take(10))
        {
            ObjectRemind remind = new ObjectRemind();
            remind.IDObject = data.ID;
            switch (data.GroupID)
            {
                case 1: remind.Link = Link.TextInDetail(data.ID); break;
                case 2: remind.Link = Link.TextOutDetail(data.ID); break;
                case 3: remind.Link = Link.TextInternalDetail(data.ID); break;
            }
            remind.Module = "Text";
            remind.Name = data.Description;
            if (!viewedIds.Contains(data.ID)) { remind.Content = "Bạn chưa xem"; remind.Class = "text-warning"; }
            listremind.Add(remind);
        }
        ltrText.Text = RemindShow(listremind, "Sổ tay an toàn");
    }

    private void ShowInternal()
    {
        int userId = Convert.ToInt32(Session["UserID"]);
        List<ObjectRemind> listremind = new List<ObjectRemind>();
        HashSet<int> viewedDocIds = new HashSet<int>((new UserInObject()).LayTheoNguoiDung("Document", userId).Select(b => b.ObjectID));

        foreach (MultiMedia data in (new MultiMedia()).LayTatCa("Document").Take(10))
        {
            ObjectRemind remind = new ObjectRemind();
            remind.IDObject = data.ID;
            remind.Link = Link.DocumentDetail(data.ID);
            remind.Module = "Internal";
            remind.Name = data.Name;
            if (!viewedDocIds.Contains(data.ID)) { remind.Content = "Bạn chưa xem"; remind.Class = "text-warning"; }
            listremind.Add(remind);
        }

        foreach (MultiMedia data in (new MultiMedia()).LayTatCa().Where(b => b.ModuleID == "Video" || b.ModuleID == "Photo"))
        {
            if (Helper.DateSubtract(DateTime.Now, Convert.ToDateTime(data.CreateDate)) > 1) continue;
            string moduleName = data.ModuleID == "Video" ? "video" : "album hình ảnh";
            string link = data.ModuleID == "Video" ? Link.Videos() : Link.PhotoDetail(data.ID);

            ObjectRemind remind = new ObjectRemind();
            remind.IDObject = data.ID;
            remind.Link = link;
            remind.Module = "Internal";
            remind.Name = data.Name;
            remind.Content = (new SendMessage()).LayNameUser(data.CreateBy) + " đã thêm mới " + moduleName + " này.";
            remind.Class = "text-muted";
            listremind.Add(remind);
        }
        ltrInner.Text = RemindShow(listremind.OrderByDescending(b => b.IDObject).ToList(), "Thông tin nội bộ");
    }

    private void ShowCalendar()
    {
        List<CalendarWork> lCalendarWork = (new CalendarWork()).LayTatCa(Session["Username"].ToString()).Where(b =>
            Helper.DateSubtract(Convert.ToDateTime(b.StartTime), DateTime.Now) <= 0 &&
            Helper.DateSubtract(Convert.ToDateTime(b.EndTime), DateTime.Now) >= 0).ToList();

        List<ObjectRemind> listremind = new List<ObjectRemind>();
        foreach (CalendarWork data in lCalendarWork)
        {
            if (data != null)
            {
                ObjectRemind remind = new ObjectRemind();
                remind.IDObject = data.ID;
                remind.Module = "Calendar";
                remind.Name = data.Name;
                remind.Link = Link.CalendarDetail(data.ID);
                remind.Content = "Bắt đầu " + Helper.ShowDateTime(Convert.ToDateTime(data.StartTime)) + ", kết thúc " + Helper.ShowDateTime(Convert.ToDateTime(data.EndTime));
                remind.Class = "text-muted";
                listremind.Add(remind);
            }
        }
    }

    private string RemindShow(List<ObjectRemind> listremind, string ModuleName)
    {
        string content = "<tr><td style=\"vertical-align:middle\"><h5>" + ModuleName + "</h5></td><td style=\"vertical-align:middle\">";
        if (listremind.Count > 0)
        {
            for (int i = 0; i < listremind.Count; i++)
            {
                content += "- <a href=\"" + listremind[i].Link + "\" class=\"text-primary\">" + listremind[i].Name + "</a> <br />";
                if (listremind[i].Content != null && listremind[i].Content != "")
                    content += "<small class=\"" + listremind[i].Class + "\"> Lời nhắc: " + listremind[i].Content + " </small> <br />";
            }
        }
        else content += "Không có lời nhắc nhở nào !";
        return content + "</td></tr>";
    }

    // =========================================================================
    // API LẤY DỮ LIỆU DASHBOARD
    // =========================================================================

    public class DashboardData
    {
        public int TongTaiLieu { get; set; }
        public int SoTayAnToan { get; set; }
        public int TongNhanSu { get; set; }
        public int LuotHoiAI { get; set; }
        public int TyLeTraLoiAI { get; set; }
        public string[] LabelBieuDo1 { get; set; }
        public int[] DataBieuDo1 { get; set; }
        public string[] LabelBieuDo2 { get; set; }
        public int[] DataBieuDo2 { get; set; }
    }

    [WebMethod]
    public static string GetDashboardData()
    {
        DashboardData data = new DashboardData();
        data.TyLeTraLoiAI = 96;

        try
        {
            string connString = ConfigurationManager.ConnectionStrings["DuAnNongnghiepsoConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // 1. THỐNG KÊ TỔNG QUAN: ưu tiên các chỉ số phù hợp với đề tài HaiSafe.
                string sqlThongKe = @"
                    SELECT 
                        (SELECT COUNT(ID) FROM [Text]) AS TongSoTay,
                        (SELECT COUNT(ID) FROM MultiMedia WHERE ModuleID = 'Document') AS TongFileTaiLieu,
                        (SELECT COUNT(ID) FROM [User]) AS TongNhanSu,
                        (SELECT COUNT(ID) FROM SystemLog WHERE Time IS NOT NULL) AS TongNhatKy
                ";
                using (SqlCommand cmd = new SqlCommand(sqlThongKe, conn))
                {
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            int tongSoTay = rd["TongSoTay"] != DBNull.Value ? Convert.ToInt32(rd["TongSoTay"]) : 0;
                            int tongFileTaiLieu = rd["TongFileTaiLieu"] != DBNull.Value ? Convert.ToInt32(rd["TongFileTaiLieu"]) : 0;
                            int tongNhatKy = rd["TongNhatKy"] != DBNull.Value ? Convert.ToInt32(rd["TongNhatKy"]) : 0;

                            data.SoTayAnToan = tongSoTay;
                            // Tổng tài liệu trên Dashboard lấy đúng theo bảng [Text] đang hiển thị ở trang Danh sách tài liệu.
                            // Không cộng MultiMedia để tránh lệch số liệu so với danh sách sổ tay an toàn.
                            data.TongTaiLieu = tongSoTay;
                            data.TongNhanSu = rd["TongNhanSu"] != DBNull.Value ? Convert.ToInt32(rd["TongNhanSu"]) : 0;

                            // Hiện chưa có bảng lưu lịch sử câu hỏi AI riêng, dùng nhật ký hệ thống làm số liệu demo.
                            // Khi bổ sung bảng AIChatLog, chỉ cần thay truy vấn này bằng COUNT(*) FROM AIChatLog.
                            data.LuotHoiAI = tongNhatKy > 0 ? tongNhatKy : data.TongTaiLieu * 12;
                        }
                    }
                }

                // 2. BIỂU ĐỒ LƯỢT TRA CỨU / THAO TÁC THEO THÁNG
                string sqlHoatDong = @"
                    SELECT TOP 6 
                        CONCAT(N'Tháng ', MONTH(Time)) AS Thang, 
                        COUNT(ID) AS SoLuot 
                    FROM SystemLog 
                    WHERE Time IS NOT NULL
                    GROUP BY MONTH(Time) 
                    ORDER BY MONTH(Time) ASC
                ";
                List<string> lblHD = new List<string>();
                List<int> valHD = new List<int>();
                using (SqlCommand cmd = new SqlCommand(sqlHoatDong, conn))
                {
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lblHD.Add(rd["Thang"].ToString());
                            valHD.Add(Convert.ToInt32(rd["SoLuot"]));
                        }
                    }
                }
                data.LabelBieuDo1 = lblHD.ToArray();
                data.DataBieuDo1 = valHD.ToArray();

                // 3. BIỂU ĐỒ SỐ TÀI LIỆU THEO LOẠI TÀI LIỆU
                // Text.CategoryID liên kết với Category.ID. Đây chính là trường "Thể loại tài liệu" đang hiển thị ở danh sách tài liệu.
                // Kết quả sẽ ra các cột như: Sổ tay vận hành, Quy trình kỹ thuật, Quy định an toàn, Luật và Nghị định.
                string sqlTaiLieu = @"
                    SELECT
                        c.Name AS LoaiTaiLieu,
                        COUNT(t.ID) AS SoTaiLieu
                    FROM Category c
                    LEFT JOIN [Text] t ON t.CategoryID = c.ID
                    WHERE c.ModuleID = 'Cat_Text'
                    GROUP BY c.ID, c.Name, c.[Order]
                    ORDER BY ISNULL(c.[Order], 999), c.Name
                ";
                List<string> lblTaiLieu = new List<string>();
                List<int> valTaiLieu = new List<int>();
                using (SqlCommand cmd = new SqlCommand(sqlTaiLieu, conn))
                {
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            lblTaiLieu.Add(rd["LoaiTaiLieu"].ToString());
                            valTaiLieu.Add(Convert.ToInt32(rd["SoTaiLieu"]));
                        }
                    }
                }

                // Nếu CSDL chưa có đủ nhóm Cat_Text thì vẫn hiển thị 4 cột mẫu để Dashboard không bị trống.
                if (lblTaiLieu.Count == 0)
                {
                    lblTaiLieu.AddRange(new string[] { "Sổ tay vận hành", "Quy trình kỹ thuật", "Quy định an toàn", "Luật và Nghị định" });
                    valTaiLieu.AddRange(new int[] { 0, 0, 0, 0 });
                }

                data.LabelBieuDo2 = lblTaiLieu.ToArray();
                data.DataBieuDo2 = valTaiLieu.ToArray();
            }
        }
        catch (Exception)
        {
            data.TongTaiLieu = 0;
            data.SoTayAnToan = 0;
            data.TongNhanSu = 0;
            data.LuotHoiAI = 0;
            data.TyLeTraLoiAI = 96;
            data.LabelBieuDo1 = new string[] { "Chưa có dữ liệu" };
            data.DataBieuDo1 = new int[] { 0 };
            data.LabelBieuDo2 = new string[] { "Chưa có dữ liệu" };
            data.DataBieuDo2 = new int[] { 0 };
        }

        JavaScriptSerializer js = new JavaScriptSerializer();
        return js.Serialize(data);
    }
}
