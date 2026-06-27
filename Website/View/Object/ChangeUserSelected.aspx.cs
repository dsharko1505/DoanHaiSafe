using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Object_ChangeUserSelected : System.Web.UI.Page
{
    UserInObject busndin = new UserInObject();
    Message bustinnhan = new Message();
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
        ViewSelected.LoadDanhSachUser();

        string idModule = Request.QueryString["Module"] ?? "";
        string object1 = Request.QueryString["Object"] ?? "";

        if (idModule == "" || object1 == "")
            Response.Redirect(Link.Notfound());
        int idobject = Convert.ToInt32(Encode.Decrypt(object1));

        if (idModule == "Project")
        {
            Project data = (new Project()).LayTheoID(idobject);
            ltrObjectName.Text = data.Name;
            ltrEditName.Text = "Được xem dự án";
        }
        if (idModule == "Meeting")
        {
            MeetingInvitation data = (new MeetingInvitation()).LayTheoID(idobject);
            ltrObjectName.Text = data.Name;
            ltrEditName.Text = "Thành phần mời họp";
        }
        if (idModule == "Notification")
        {
            Notification data = (new Notification()).LayTheoID(idobject);
            ltrObjectName.Text = data.Name;
            ltrEditName.Text = "Thành phần tiếp nhận";
        }
        if (idModule == "Discussion")
        {
            Discussion data = (new Discussion()).LayTheoID(idobject);
            ltrObjectName.Text = data.Name;
            ltrEditName.Text = "Tham gia thảo luận";
        }
        if (idModule == "PDocument")
        {
            MultiMedia data = (new MultiMedia()).LayTheoID(idobject);
            ltrObjectName.Text = data.Name;
            ltrEditName.Text = "Thành viên được xem";
        }
        List<UserInObject> userin = busndin.LayTheoDoiTuong(idModule, idobject);
        ViewSelected.SetData(userin);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string idModule = Request.QueryString["Module"] ?? "";
        string object1 = Request.QueryString["Object"] ?? "";
        int idobject = Convert.ToInt32(Encode.Decrypt(object1));
        string namemess = "";
        string desadd = Session["Fullname"].ToString();
        string desdele = Session["Fullname"].ToString();
        string linkmess = "";
        if (idModule == "Project")
        {
            Project data = (new Project()).LayTheoID(idobject);
            linkmess = Link.ProjectDetail(idobject);
            namemess = "<i class=\"fa fa-clipboard\" aria-hidden=\"true\"></i> " + data.Name;
            desadd += " đã mời bạn theo dõi dự án này !";
            desdele += " đã xóa bạn khỏi dự án này !";
        }
        if (idModule == "Discussion")
        {
            Discussion data = (new Discussion()).LayTheoID(idobject);
            linkmess = Link.DiscussionDetail(idobject);
            namemess = "<i class=\"fa fa-comments\" aria-hidden=\"true\"></i> " + data.Name;
            desadd += " đã mời bạn tham gia nhóm thảo luận này !";
            desdele += " đã xóa bạn khỏi nhóm thảo luận này !";
        }
        if (idModule == "Meeting")
        {
            MeetingInvitation data = (new MeetingInvitation()).LayTheoID(idobject);
            linkmess = Link.MeetingDetail(idobject);
            namemess = "<i class=\"fa fa-users\" aria-hidden=\"true\"></i> " + data.Name;
            desadd += " đã gửi giấy mời họp này cho bạn !";
            desdele += " đã xóa bạn khỏi giấy mời họp này !";
        }
        if (idModule == "Notification")
        {
            Notification data = (new Notification()).LayTheoID(idobject);
            linkmess = Link.NotificationDetail(idobject);
            namemess = "<i class=\"fa fa-bell\" aria-hidden=\"true\"></i> " + data.Name;
            desadd += " đã gửi thông báo này cho bạn !";
            desdele += " đã xóa bạn khỏi thông báo này !";
        }
        if (idModule == "PDocument")
        {
            MultiMedia data = (new MultiMedia()).LayTheoID(idobject);
            linkmess = Link.PDocumentDetail(idobject);
            namemess = "<i class=\"fa fa-share-alt\" aria-hidden=\"true\"></i> " + data.Name;
            desadd += " đã chia sẻ hồ sơ này với bạn !";
            desdele += " đã xóa bạn khỏi hồ sơ này !";
        }
        #region Xu ly them
        List<UserInObject> userinworks = busndin.LayTheoDoiTuong(idModule, idobject);
        List<Message> listinnhan = new List<Message>();
        List<int> resultxem = ViewSelected.GetData();

        foreach (int iduser in resultxem)
        {
            bool kiemtra = true;
            foreach (UserInObject userin in userinworks) // Tim trong danh sach nhung nguoi da them

                if (iduser == userin.UserID) // Neu da ton tai nguoi dung nay 
                {
                    kiemtra = false;
                    break;
                }
            if (kiemtra) // Neu khong ton tai thi them
            {
                UserInObject userwork = new UserInObject();
                userwork.ObjectID = idobject;
                userwork.ModuleID  = idModule;
                userwork.UserID = iduser;
                userwork.Views = 0;
                userwork.Role = 1;
                userwork.CreateDate = DateTime.Now;
                userwork.CreateBy = Session["Username"].ToString();
                busndin.Them(userwork);
                Message tinnhan = new Message();
                tinnhan.ObjectID = idobject;
                tinnhan.ModuleID  = idModule;
                tinnhan.Link = linkmess;
                tinnhan.Name = namemess;
                tinnhan.CreateBy = Session["Username"].ToString();
                tinnhan.CreateDate = DateTime.Now;
                tinnhan.Status = false;
                tinnhan.UserID = iduser;
                tinnhan.Description = desadd;
                if (Convert.ToInt32(Session["UserID"]) != iduser)
                    listinnhan.Add(tinnhan);
            }
        }

        foreach (UserInObject userin in userinworks) // Tim trong danh sach nguoi da them                    
        {
            bool kiemtra = true;
            foreach (int iduser in resultxem)
                if (userin.UserID == iduser)
                {
                    kiemtra = false;
                    break;
                }
            if (kiemtra) // Neu tim khong thay thi xoa
            {
                busndin.Xoa(userin);
                Message tinnhan = new Message();
                tinnhan.ObjectID = idobject;
                tinnhan.ModuleID  = idModule;
                tinnhan.Link = linkmess;
                tinnhan.Name = namemess;
                tinnhan.CreateBy = Session["Username"].ToString();
                tinnhan.CreateDate = DateTime.Now;
                tinnhan.Status = false;
                tinnhan.UserID = userin.UserID;
                tinnhan.Description = desdele;
                if (Convert.ToInt32(Session["UserID"]) != userin.UserID)
                    listinnhan.Add(tinnhan);
            }
        }
        bustinnhan.ThemNhieu(listinnhan);
        lbMessage.Text = "Đã cập nhật thành công !";
        lbMessage.CssClass = "text-success";
        #endregion
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.UrlReferrer.ToString());
    }
}