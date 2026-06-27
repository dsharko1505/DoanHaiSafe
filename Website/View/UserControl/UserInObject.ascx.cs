using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;

public partial class View_UserControl_UserInObject : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void ShowData(List<User> dsUser, List<UserInObject> dsnguoidung)
    {
        /*repListUser.DataSource = dsUser.Select(b => new
        {
            ID = b.ID,
            Fullname = b.Fullname,
            Avatar = b.Avatar,
            AddClass = "avatar " + dsnguoidung.Find(x => x.UserID == b.ID).Views == null ? "text-warning" :
                    dsnguoidung.Find(x => x.UserID == b.ID).Views > 0 ? "" : "text-warning",
            Status = dsnguoidung.Find(x => x.UserID == b.ID).Views == null ? "Chưa xem" :
                    dsnguoidung.Find(x => x.UserID == b.ID).Views > 0 ? "Đã xem" : "Chưa xem"

        });
        repListUser.DataBind(); */

        var dsNew = new List<User>();
        dsnguoidung = dsnguoidung.OrderByDescending(b => b.Views).ToList();
        foreach (var item in dsnguoidung)
        {
            dsNew.AddRange(dsUser.Where(b => b.ID == item.UserID));
        }
        int i = 0;

        foreach (var item in dsnguoidung)
        {
            if (i == 5 && Request.QueryString["ID"] == null)
            {
                ltrListUser.Text += String.Format("(+{0})", dsnguoidung.Count - 5);
                break;
            }
            ltrListUser.Text += String.Format("<a class='{0}' title='{1}'> {2} </a>",
                item.Views == null ? "" : item.Views > 0 ? "" : "",
                item.Views == null ? "Chưa xem" : item.Views > 0 ? "Đã xem" : "Chưa xem",
                dsUser.Where(b => b.ID == item.UserID).ToList()[0].Fullname);
            if (i < dsnguoidung.Count - 1)
                ltrListUser.Text += ", ";
            i++;
        }

    }
}