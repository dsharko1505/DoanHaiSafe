using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_DocumentDetail : System.Web.UI.Page
{
    MultiMedia busmedia = new MultiMedia();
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
        return result;
    }

    private void PopulateControls()
    {
        int id = 0;
        if (!Int32.TryParse(Encode.Decrypt(Request.QueryString["ID"]), out id))
            Response.Redirect(Link.Notfound());

        // Update thong bao
        (new Message()).SuaTrangThai(Convert.ToInt32(Session["UserID"]), "PDocument", id, true); // Bỏ tin nhắn của công việc này.
        (new UserInObject()).CongLuotXem(Convert.ToInt32(Session["UserID"]), "PDocument", id); // Công thêm lượt xem.

        MultiMedia data = busmedia.LayTheoID(id);
        if (data == null)
            Response.Redirect(Link.Notfound());
        // Kiem Tra Quyen Truy Cap
        if (!(new CheckView()).CheckPDocument(Convert.ToInt32(Session["UserID"]), Session["Username"].ToString(), data))
            Response.Redirect(Link.NoPermission());

        ltrAlbumName.Text = data.Name;
        ltrDetail.Text = data.Note;
        if (data.CreateDate != null)
            lbInfo.Text = "Tạo bởi: " + (new SendMessage()).LayNameUser(data.CreateBy) + ", vào lúc " + Helper.ShowDateTime(Convert.ToDateTime(data.CreateDate));
        if (data.Attachments != null && data.Attachments.Trim() != "")
            AttractmentList.ShowListFile("File đính kèm", data.Attachments);
        else AttractmentList.Visible = false;
        List<UserInObject> vaitrolist = (new UserInObject()).LayTheoDoiTuong("PDocument", data.ID);
        List<User> userlist = new List<User>();
        foreach (UserInObject item in vaitrolist)
        {
            User temp = busnguoidung.LayTheoID(item.UserID);
            userlist.Add(temp);
        }
        UserExecute.ShowData(userlist, vaitrolist);
    }
}