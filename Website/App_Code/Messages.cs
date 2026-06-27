using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services;
using SystemControl.Class;
using SystemControl.ClassDB;
using SystemControl.Connect;

public class SendNoti
{
    public string Ten { get; set; }
    public string MoTa { get; set; }
    public string Link { get; set; }
    public bool? TrangThai { get; set; }
    public int? MucDo { get; set; }
    public string NguoiTao { get; set; }
    public DateTime? NgayTao { get; set; }
}

/// <summary>
/// Summary description for Message
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.ComponentModel.ToolboxItem(false)]
[System.Web.Script.Services.ScriptService]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]    

public class Messages : System.Web.Services.WebService
{
    [WebMethod(EnableSession = true)]
    public int CountNew()
    {
        (new User()).SuaCheckOnline(Convert.ToInt32(Session["UserID"].ToString()), DateTime.Now);
        return (new Message()).DemTheoNguoiDung(Convert.ToInt32(Session["UserID"].ToString()), false);
    }
    [WebMethod(EnableSession = true)]
    public List<SendNoti> GetTop(string top)
    {        
        List<SendNoti> result = new List<SendNoti>();
        List<Message> listnoti = (new Message()).LayTheoNguoiDung(Convert.ToInt32(Session["UserID"].ToString()))
            .OrderBy(b => b.Status).ToList();
        int i = 0;
        foreach (Message noti in listnoti)
        {            
            if (i.ToString() == top)
                break;
            SendNoti temp = new SendNoti();
            temp.Ten = noti.Name;
            string content = noti.Description ?? "Đối tượng đã bị xóa !";
            temp.MoTa = content;
            temp.MucDo = noti.Level;
            temp.NgayTao = noti.CreateDate;
            temp.NguoiTao = noti.CreateBy;
            temp.Link = noti.Link;
            temp.TrangThai = noti.Status;
            if (noti.Status == null)
                temp.TrangThai = false;
            result.Add(temp);
            i++;
        }
        return result;
    }
    [WebMethod(EnableSession = true)]
    public void SendtoEMailService()
    {
        // lấy danh sách dịch vụ sắp hết hạn hoặc đã hết hạn
        List<Service> ds = new Service().LayTatCa();
        List<Message> dsgoimail = new List<Message>();
        int dem = 0;
        string noidung = " <ul>";
        foreach(var data in ds)
        {
            int trangthai = new Service().LayTrangThai(data);
            if(trangthai == 1 || trangthai == 0)
            {
                int countdowndates = Convert.ToInt32(new Category().LayTheoID(Convert.ToInt32(data.TypeID)).CountdownDates);
                int date = Helper.DateSubtract(Convert.ToDateTime(data.EndDate), DateTime.Now);                
                if (date < 0)
                {
                    noidung += "<li style='color:red'> "+data.Name+": Đã trễ ("+ (-1*date) +") ngày. </li>";
                    dem++;
                }
                else if (date <= countdowndates)
                {
                    noidung += "<li> " + data.Name + ": Còn lại (" + date + ") ngày. </li>";                    
                    dem++;
                }
            }    
        }
        noidung += "</ul>";
        if(dem != 0)
        {
            Message goimail = new Message();
            goimail.ModuleID = "Service";
            goimail.ObjectID = 0;
            goimail.CreateDate = DateTime.Now;
            goimail.Name = "Có ("+dem+") dịch vụ cần gia hạn ngày: " + DateTime.Now.ToString("dd/MM/yyyyy");
            goimail.Description = "Click xem ngay";
            goimail.Status = false;
            goimail.Level = 0; // mức độ bình thường
            goimail.Link = Link.Services_Alert();
            List<User> dsngdung = new User().LayTatCa();
            List<Message> dsmessage = new Message().LayTheoDoiTuong("Service", 0);

            foreach (var user in dsngdung)
                if(new Permission().KiemTraQuyenHan(user.ID, "EditService"))
                {
                    goimail.UserID = user.ID;                    
                    bool kiemtra = false;
                    foreach (var item in dsmessage)
                        if(item.Name == goimail.Name && item.UserID == goimail.UserID)                    
                        kiemtra = true;
                    if (!kiemtra)
                    {
                        new Message().Them(goimail);
                        dsgoimail.Add(goimail);
                    }
                }

            foreach (Message msg in dsgoimail)
            {
                User ngdung = new User().LayTheoID(msg.UserID);
                if (ngdung.Email != null && ngdung.Email != "")
                {
                    string title = Regex.Replace(msg.Name, "<[^>]*(>|$)", string.Empty);
                    string content = String.Format("<h3>{0}</h3> {1}",msg.Name, noidung);
                    content += String.Format("<h1><a href='{0}'><span style='background-color: rgb(255, 255, 0);'>Click vào đây và đăng nhập vào My Office để xem thông báo của bạn!</span></a></h1>"
                                    , "http://" + HttpContext.Current.Request.Url.Host + msg.Link);

                    //content += "<hr /> <p> <strong>C&Ocirc;NG TY TNHH ĐẦU TƯ PH&Aacute;T TRIỂN C&Ocirc;NG NGHỆ BIỂN V&Agrave;NG</strong></p>"
                    //    + "<p>Địa chỉ: 649/12/2 Trần Hưng Đạo, TP. Phan Thiết, B&igrave;nh Thuận<br /> Điện thoại/Zalo: 0901 541 149<br />"
                    //    + "Email: info@thanhsangmos.com - tran.sang.sang.ntg@gmail.com<br />Web:&nbsp;<a href='https://thanhsangmos.com/'>www.thanhsangmos.com</a></p>";

                    string mailto = ngdung.Email;
                    //if (ngdung.Status == 1 && msg.Level != null && msg.Level > 0 && msg.Description.Contains("xử lý công việc"))
                        SendMail.SendMail1(title, content, mailto);
                    //break;                
                }               
            }

        }           
    }
    [WebMethod(EnableSession = true)]
    public void SendtoEMail()
    {
        List<Message> listChuaSendMail = (new Message()).LayChuaGoiMail();
        foreach (Message msg in listChuaSendMail)
        {
            User ngdung = new User().LayTheoID(msg.UserID);
            if (ngdung.Email != null && ngdung.Email != "")
            {
                string title = Regex.Replace(msg.Name, "<[^>]*(>|$)", string.Empty);
                string content = String.Format("<h3>{0}</h3>", msg.Description);
                content += String.Format("<h1><a href='{0}'><span style='background-color: rgb(255, 255, 0);'>Click vào đây và đăng nhập vào My Office để xem thông báo của bạn!</span></a></h1>"
                                , "http://" + HttpContext.Current.Request.Url.Host + msg.Link);

                //content += "<hr /> <p> <strong>C&Ocirc;NG TY TNHH ĐẦU TƯ PH&Aacute;T TRIỂN C&Ocirc;NG NGHỆ BIỂN V&Agrave;NG</strong></p>"
                //    + "<p>Địa chỉ: 649/12/2 Trần Hưng Đạo, TP. Phan Thiết, B&igrave;nh Thuận<br /> Điện thoại/Zalo: 0901 541 149<br />"
                //    + "Email: info@thanhsangmos.com - tran.sang.sang.ntg@gmail.com<br />Web:&nbsp;<a href='https://thanhsangmos.com/'>www.thanhsangmos.com</a></p>";

                string mailto = ngdung.Email;
                if(ngdung.Status == 1 && msg.Level != null && msg.Level > 0 && msg.Description.Contains("xử lý công việc"))
                    SendMail.SendMail1(title, content, mailto);                
                //break;                
            }
            new Message().SuaTrangThai(msg.ID, false);
        }        
    }
    [WebMethod(EnableSession = true)]
    public bool SetReadAll()
    {
        List<Message> list = (new Message()).LayTheoTrangThai(Convert.ToInt32(Session["UserID"]),false);
        foreach (Message msg in list)
        {
            new Message().SuaTrangThai(msg.ID, true);
        }
        return true;
    }
}