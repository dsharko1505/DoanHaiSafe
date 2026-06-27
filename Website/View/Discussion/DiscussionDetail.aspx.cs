using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Discussion_DiscussionDetail : System.Web.UI.Page
{
    Discussion busThaoluan = new Discussion();
    User busnguoidung = new User();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CheckAccess();
            PopulateControls();
            if (Request.QueryString["result"] == "1")
                lbResult.Text = "Thêm mới thảo luận mới thành công !";
            if (Request.QueryString["result"] == "2")
                lbResult.Text = "Cập nhật thảo luận mới thành công !";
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
        (new Message()).SuaTrangThai(Convert.ToInt32(Session["UserID"]), "Discussion", id, true); // Bỏ tin nhắn của công việc này.
        (new UserInObject()).CongLuotXem(Convert.ToInt32(Session["UserID"]), "Discussion", id); // Công thêm lượt xem.

        Discussion data = busThaoluan.LayTheoID(id);
        if (data == null)
            Response.Redirect(Link.Notfound());
        if (!(new CheckView()).CheckDiscussion(Convert.ToInt32(Session["UserID"]), Session["Username"].ToString(), data))
            Response.Redirect(Link.NoPermission());
        ltrName.Text = data.Name;
        lbTitleSmall.Text = "Tạo bởi: " + (new SendMessage()).LayNameUser(data.CreateBy) + ", lúc " + Helper.ShowDateTime(Convert.ToDateTime(data.CreateDate));
        ltrContent.Text = data.Content;
        if (data.Attachments != null && data.Attachments.Trim() != "")
            AttractmentList.ShowListFile("File đính kèm", data.Attachments);
        else AttractmentList.Visible = false;
        CommentControl.ShowComment("Discussion", data.ID);

        List<UserInObject> vaitrolist = (new UserInObject()).LayTheoDoiTuong("Discussion", id);
        List<User> xemlist = new List<User>();

        foreach (UserInObject item in vaitrolist)
        {
            User temp = busnguoidung.LayTheoID(item.UserID);
            xemlist.Add(temp);
        }

        UserView.ShowData(xemlist, vaitrolist);

    }
}