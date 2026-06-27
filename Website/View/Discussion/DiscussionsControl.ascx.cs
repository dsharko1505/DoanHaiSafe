using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Discussion_DiscussionsControl : System.Web.UI.UserControl
{
    User busnd = new User();
    Discussion bustl = new Discussion();
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void Bind(List<Discussion> congviec)
    {
        repDiscussion.DataSource = congviec;
        repDiscussion.DataBind();

        for (int dem = 0; dem < congviec.Count; dem++)
        {
            RepeaterItem row = repDiscussion.Items[dem];
            Literal ltrName = row.FindControl("ltrName") as Literal;
            Literal ltrCreate = row.FindControl("ltrCreate") as Literal;
            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
            Repeater repMember = row.FindControl("repMember") as Repeater;
            HyperLink hplViewSeleted = row.FindControl("hplViewSeleted") as HyperLink;
            hplViewSeleted.Visible = false;
            lnkDelete.Visible = false;

            Discussion data = congviec[dem];

            ltrName.Text = "<a href=\"" + Link.DiscussionDetail(data.ID) + "\" class=\"text-muted\">" + data.Name + "</a>";
            ltrCreate.Text = "Tạo bởi: " + (new SendMessage()).LayNameUser(data.CreateBy)
                        + "<br />Vào lúc " + Helper.ShowDateTime(Convert.ToDateTime(data.CreateDate));
            if (data.CreateBy == Session["Username"].ToString())
            {
                ltrName.Text = "<a href=\"" + Link.DiscussionDetail(data.ID) + "\" class=\"text-primary\">" + data.Name + "</a>";
                lnkDelete.Visible = true;
                hplViewSeleted.Visible = true;
            }

            List<UserInObject> dsnguoidung = (new UserInObject()).LayTheoDoiTuong("Discussion", data.ID);
            List<User> dsThanhVien = new List<User>();
            for (int i = 0; i < dsnguoidung.Count; i++)
            {
                User nguoidung = busnd.LayTheoID(dsnguoidung[i].UserID);
                dsThanhVien.Add(nguoidung);
            }
            /* repMember.DataSource = dsThanhVien.Select(b => new
            {
                ID = b.ID,
                Fullname = b.Fullname,
                HinhAnh = b.Avatar,
                AddClass = "avatar " + dsnguoidung.Find(x => x.UserID == b.ID).Views == null ? "bd-warning" :
                        dsnguoidung.Find(x => x.UserID == b.ID).Views > 0 ? "" : "bd-warning",
                Status = dsnguoidung.Find(x => x.UserID == b.ID).Views == null ? "Chưa xem" :
                        dsnguoidung.Find(x => x.UserID == b.ID).Views > 0 ? "Đã xem" : "Chưa xem"

            });
            repMember.DataBind(); */
            View_UserControl_UserInObject UserInObject = row.FindControl("UserInObject") as View_UserControl_UserInObject;
            UserInObject.ShowData(dsThanhVien, dsnguoidung);
        }
    }

    protected void repDiscussion_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "DeleteDiscussions")
        {
            int id = Convert.ToInt32(e.CommandArgument.ToString());
            Discussion data = bustl.LayTheoID(id);
            if (bustl.Xoa(id))
            {
                (new SendMessage()).SendMessageXoaTraoDoi(data, Convert.ToInt32(Session["UserID"]));
                (new UserInObject()).XoaTheoDoiTuong("Discussion", id);
                (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Xóa thảo luận: " + data.Name);

                Response.Redirect(HttpContext.Current.Request.Url.AbsoluteUri);
            }
        }
    }
}