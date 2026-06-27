using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.Services;
using SystemControl.ClassDB;
using SystemControl.Connect;

public class UserOnline
{
    public int ID { get; set; }
    public string Username { get; set; }
    public string Fullname { get; set; }
    public string Avatar { get; set; }
    public string Link { get; set; }
    public int CountUnread { get; set; }
    public string ChatContent { get; set; }
    public string SendTime { get; set; }
    public bool Status { get; set; }
}

public class ChatContent
{
    public string SendTime { get; set; }
    public string Content { get; set; }
    public string Class { get; set; }
    public string Avatar { get; set; }    
    public string Status { get; set; }    

    public static string PrintMessage(List<UserChat> list, int fromUserID)
    {
        string text = "";
        foreach (UserChat chat in list)
        {
            ChatContent item = new ChatContent();
            item.SendTime = chat.SendTime.ToString("dd/MM/yyyy hh:mm");
            item.Content = chat.Content;
            if (item.Content.Contains("/Uploads/"))
            {
                string filePath = item.Content;
                string content = " <a href='{0}'><i class='fa fa-download'></i> " + HttpUtility.UrlDecode(Path.GetFileName(filePath)) + " </a>";
                if (Path.GetExtension(filePath) == ".jpg" || Path.GetExtension(filePath) == ".png")
                    content = "<a class='fancybox' href='{0}'><i class='fa fa-file-image-o'></i> Click xem hình ảnh !</a>";
                item.Content = String.Format(content,filePath);
            }
            item.Class = "not-me";
            if (chat.FromUserID == fromUserID)
                item.Class = "me";
            item.Avatar = (new User()).LayTheoID(Convert.ToInt32(chat.FromUserID)).Avatar;
            if (chat.FromUserID == fromUserID)
            {
                item.Status = "<small class='viewed'> <i class='fa fa-eye'></i> Đã xem, lúc " + Helper.ShowDateTime(Convert.ToDateTime(chat.TimeView)) + "</small>";
                if (chat.TimeView == null)
                    item.Status = "<small class=\"unview\"> <i class='fa fa-eye-slash'></i> chưa xem </small>";
            }
            else item.Status = "<small class='viewed'> Gởi lúc " + Helper.ShowDateTime(Convert.ToDateTime(chat.SendTime)) + "</small>";
            text += String.Format("<div class='message-item {0}'><img width='25' src='{1}'> <p>{2}</p> {3} </div>",
            item.Class, item.Avatar, item.Content, item.Status);
        }
        return text;
    }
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

public class Chat : System.Web.Services.WebService {

    UserChat bus = new UserChat();
    User busU = new User();
    [WebMethod(EnableSession = true)]
    public List<UserOnline> GetUserOnline()
    {
        List<UserOnline> result = new List<UserOnline>();
        List<User> listuser = busU.LayThanhVien().Where(b => b.ID != Convert.ToInt32(Session["UserID"])).OrderBy(b => b.Fullname).ToList();
        foreach (User user in listuser)
        {
            UserOnline temp = new UserOnline();
            temp.ID = user.ID;
            temp.Username = user.Username;
            temp.Fullname = user.Fullname;
            temp.Avatar = user.Avatar;
            temp.Link = "/ChatOnline/LiveChat.html?UserID=" + Encode.Encrypt(user.ID.ToString());
            if (user.CheckOnline != null && (DateTime.Now - Convert.ToDateTime(user.CheckOnline)).TotalSeconds <= 10)
                temp.Status = true;
            else temp.Status = false;            
            result.Add(temp);
        }
        return result;
    }
    [WebMethod(EnableSession = true)]
    public string GetByUserIDByTime(string timer,string id, string active)
    {
        int userID = Convert.ToInt32(id);
        if(active == "true")
            bus.SuaTimeViewByUserID(userID, Convert.ToInt32(Session["UserID"]));
        string text = "";
        if (Session["UserID"] != null)
        {            
            List<UserChat> listChat = bus.LayTatCa(Convert.ToInt32(Session["UserID"]), userID);
            if (timer != null && timer != "")
            {
                DateTime Getcurrent = Convert.ToDateTime(timer);
                listChat = listChat.Where(b => b.SendTime > Getcurrent).Skip(1).ToList();
            }
            if (listChat.Count > 0)
            {
                text += ChatContent.PrintMessage(listChat,Convert.ToInt32(Session["UserID"]));
                timer = listChat[listChat.Count - 1].SendTime.ToString();
            }
        }
        return text;
    }

    [WebMethod(EnableSession = true)]
    public int CountChatUnread()
    {
        return bus.LayChuaXem(Convert.ToInt32(Session["UserID"])).Count;
    }
    [WebMethod(EnableSession = true)]
    public List<UserOnline> GetChatUnread()
    {
        List<UserChat> listChat = bus.LayChuaXem(Convert.ToInt32(Session["UserID"]));
        List<UserOnline> result = new List<UserOnline>();

        foreach (UserChat chat in listChat)
        {
            User user = busU.LayTheoID(Convert.ToInt32(chat.FromUserID));
            UserOnline temp = new UserOnline();
            temp.ID = user.ID;
            temp.Username = user.Username;
            temp.Fullname = user.Fullname;
            temp.Avatar = user.Avatar;
            temp.Link = "/ChatOnline/LiveChat.html?UserID=" + Encode.Encrypt(user.ID.ToString());
            if (user.CheckOnline != null && (DateTime.Now - Convert.ToDateTime(user.CheckOnline)).TotalSeconds <= 10)
                temp.Status = true;
            else temp.Status = false;
            temp.ChatContent = chat.Content;
            temp.SendTime = Helper.ShowDateTime(Convert.ToDateTime(chat.SendTime));
            result.Add(temp);
        }
        return result;
    }
}
