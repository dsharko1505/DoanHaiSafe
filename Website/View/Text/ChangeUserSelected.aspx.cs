using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Text_ChangeUserSelected : System.Web.UI.Page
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
        string object1 = Request.QueryString["Object"] ?? "";

        if (object1 == "")
            Response.Redirect(Link.Notfound());
        int idobject = Convert.ToInt32(Encode.Decrypt(object1));

        Text data = (new Text()).LayTheoID(idobject);
        ltrObjectName.Text = data.Description;
        ltrEditName.Text = "Được xem văn bản";
        ViewTextSelected.SetData(data);

    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string object1 = Request.QueryString["Object"] ?? "";
        int idobject = Convert.ToInt32(Encode.Decrypt(object1));
        string namemess = "";
        string desadd = Session["Fullname"].ToString();
        string desdele = Session["Fullname"].ToString();
        string linkmess = "";

        Text data = (new Text()).LayTheoID(idobject);

        linkmess = Link.ProjectDetail(idobject);
        namemess = "<i class=\"fa fa-file-word-o\" aria-hidden=\"true\"></i> " + data.Description;
        desadd += " đã mời bạn xem văn bản này !";
        desdele += " đã xóa bạn khỏi văn bản này !";

        #region Xu ly them
        List<UserInObject> userinworks = busndin.LayTheoDoiTuong("Text", idobject);
        List<Message> listinnhan = new List<Message>();
        List<int> resultxem = ViewTextSelected.GetData();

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
                userwork.ModuleID = "Text";
                userwork.UserID = iduser;
                userwork.Views = 0;
                userwork.Role = 1;
                userwork.CreateDate = DateTime.Now;
                userwork.CreateBy = Session["Username"].ToString();
                busndin.Them(userwork);
                Message tinnhan = new Message();
                tinnhan.ObjectID = idobject;
                tinnhan.ModuleID = "Text";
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
                tinnhan.ModuleID = "Text";
                tinnhan.Link = linkmess;
                tinnhan.Name = namemess;
                tinnhan.CreateBy = Session["Username"].ToString();
                tinnhan.CreateDate = DateTime.Now;
                tinnhan.Status = false;
                tinnhan.UserID = userin.UserID;
                tinnhan.Description = (new SendMessage()).LayNameUser(Session["Username"].ToString()) + " đã cập nhật bạn là người chuyển văn bản này thành công việc !";
                if (Convert.ToInt32(Session["UserID"]) != userin.UserID)
                    listinnhan.Add(tinnhan);
            }
        }

        int main = ViewTextSelected.GetIDMainMember();
        if (main != 0 && data.IDUserCreateWork != null && data.IDUserCreateWork != main)
        {
            data.IDUserCreateWork = main;
            (new Text()).Sua(data);
            Message tinnhan = new Message();
            tinnhan.ObjectID = idobject;
            tinnhan.ModuleID = "Text";
            tinnhan.Link = linkmess;
            tinnhan.Name = namemess;
            tinnhan.CreateBy = Session["Username"].ToString();
            tinnhan.CreateDate = DateTime.Now;
            tinnhan.Status = false;
            tinnhan.UserID = main;
            tinnhan.Description = desdele;
            if (Convert.ToInt32(Session["UserID"]) != main)
                listinnhan.Add(tinnhan);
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