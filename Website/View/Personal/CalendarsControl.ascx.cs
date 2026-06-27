using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Personal_CalendarsControl : System.Web.UI.UserControl
{
    CalendarWork busmedia = new CalendarWork();
    User busnd = new User();

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void Bind(int index, string keyword)
    {
        hdfKeyWord.Value = keyword;
        ShowListContent(index, keyword, 1);
    }

    private void ShowListContent(int index, string keyword, int page)
    {
        List<CalendarWork> listmedia = new List<CalendarWork>();
        if (index == 1)
            listmedia = busmedia.LayTatCa(Session["Username"].ToString());
        else listmedia = (new GetList()).LayDanhSachCalendarDuocXem(Convert.ToInt32(Session["UserID"]), Session["Username"].ToString());
        if (keyword != "")
            listmedia = listmedia.Where(b => Helper.RejectMarks(b.Name).Contains(Helper.RejectMarks(keyword))
                        || Helper.RejectMarks(b.Place).Contains(Helper.RejectMarks(keyword))).ToList();
        int pageSize = Convert.ToInt32(Application["PageSize"]);
        int howManyPage = (int)Math.Ceiling(listmedia.Count / (double)pageSize);
        List<Pagination> listpage = new List<Pagination>();
        lbMessage.Visible = false;

        if (listmedia.Count == 0)
        {
            lbMessage.Visible = true;
            lbMessage.Text = "Không tìm thấy lịch làm việc nào !";
            lbMessage.CssClass = "text-warning";
        }

        List<CalendarWork> list = listmedia.OrderByDescending(b => b.StartTime).Skip((page - 1) * pageSize).Take(pageSize).ToList();
        repMedia.DataSource = list.Select((b, i) => new
        {
            Order = i + 1,
            b.Name,
            b.ID,
            Index = index,
            b.Attachments,
            b.StartTime,
            b.EndTime,
            b.CreateBy,
            b.CreateDate,
            Page = page,
        });
        repMedia.DataBind();

        for (int dem = 0; dem < repMedia.Items.Count; dem++)
        {
            RepeaterItem row = repMedia.Items[dem];
            Repeater repViewSeleted = row.FindControl("repViewSeleted") as Repeater;
            CalendarWork data = list[dem];
            List<UserInObject> dsnguoidung = (new UserInObject()).LayTheoDoiTuong("Calendar", data.ID);
            List<User> dsXem = new List<User>();

            for (int i = 0; i < dsnguoidung.Count; i++)
            {
                User nguoidung = busnd.LayTheoID(dsnguoidung[i].UserID);
                dsXem.Add(nguoidung);
            }
            /*repViewSeleted.DataSource = dsXem.Select(b => new
            {
                ID = b.ID,
                Fullname = b.Fullname,
                HinhAnh = b.Avatar,
                AddClass = "avatar " + dsnguoidung.Find(x => x.UserID == b.ID).Views == null ? "bd-warning" :
                        dsnguoidung.Find(x => x.UserID == b.ID).Views > 0 ? "" : "bd-warning",
                Status = dsnguoidung.Find(x => x.UserID == b.ID).Views == null ? "Chưa xem" :
                        dsnguoidung.Find(x => x.UserID == b.ID).Views > 0 ? "Đã xem" : "Chưa xem"

            });
            repViewSeleted.DataBind(); */
            View_UserControl_UserInObject UserInObject = row.FindControl("UserInObject") as View_UserControl_UserInObject;
            UserInObject.ShowData(dsXem, dsnguoidung);
            Literal ltrProgressbar = row.FindControl("ltrProgressbar") as Literal;
            Literal ltrName = row.FindControl("ltrName") as Literal;
            ltrName.Text = "<a class=\"text-muted\" href=\"" + Link.CalendarDetail(data.ID) + "\">" + data.Name + "</a>";
            if (DateTime.Compare(Convert.ToDateTime(data.EndTime), DateTime.Now) >= 0)
            {
                ltrName.Text = "<a class=\"text-primary\" href=\"" + Link.CalendarDetail(data.ID) + "\">" + data.Name + "</a>";
                int percent = (int)((DateTime.Now - Convert.ToDateTime(data.StartTime)).TotalMinutes * 100 / (Convert.ToDateTime(data.EndTime) - Convert.ToDateTime(data.StartTime)).TotalMinutes);
                ltrProgressbar.Text = "<div class=\"progress progress_sm\"><div class=\"progress-bar bg-blue\" role=\"progressbar\" data-transitiongoal=\"" +
                            percent + "\"></div></div>";

                if (percent > 70)
                {
                    ltrProgressbar.Text = "<div class=\"progress progress_sm\"><div class=\"progress-bar bg-orange\" role=\"progressbar\" data-transitiongoal=\"" +
                    percent + "\"></div></div>";
                }
                if (percent > 100)
                    ltrProgressbar.Text = "<div class=\"progress progress_sm\"><div class=\"progress-bar bg-muted\" role=\"progressbar\" data-transitiongoal=\"100\"></div></div>";
            }
            else
                ltrProgressbar.Text = "<div class=\"progress progress_sm\"><div class=\"progress-bar bg-muted\" role=\"progressbar\" data-transitiongoal=\"100\"></div></div>";

            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
            HyperLink hplEdit = row.FindControl("hplEdit") as HyperLink;
            lnkDelete.Visible = false;
            hplEdit.Visible = false;

            if (data.CreateBy == Session["Username"].ToString())
            {
                lnkDelete.Visible = true;
                hplEdit.Visible = true;
            }
        }

        if (howManyPage > 1)
        {
            int start = page - 4;
            int end = page + 4;
            if (end > howManyPage)
            {
                end = howManyPage;
                start = howManyPage - 9;
            }
            if (start < 1)
            {
                start = 1;
                end = 9;
            }

            if (start > 1)
            {
                Pagination pagination = new Pagination();
                pagination.Number = 1;
                pagination.Text = "<i class=\"fa fa-angle-double-left\" aria-hidden=\"true\"></i>";
                pagination.Class = "";
                pagination.Index = index;
                listpage.Add(pagination);
            }

            for (int i = start; i <= end; i++)
            {
                if (i < 1)
                    i++;
                else if (i > howManyPage)
                    break;
                else
                {
                    Pagination item = new Pagination();
                    item.Number = i;
                    item.Index = index;
                    item.Text = i.ToString();
                    if (i == page)
                        item.Class = "active";
                    else
                        item.Class = "";
                    listpage.Add(item);
                }
            }
            if (end < howManyPage)
            {
                Pagination pagination = new Pagination();
                pagination.Number = howManyPage;
                pagination.Text = "<i class=\"fa fa-angle-double-right\" aria-hidden=\"true\"></i>";
                pagination.Class = "";
                pagination.Index = index;
                listpage.Add(pagination);
            }
        }

        repPagination.DataSource = listpage;
        repPagination.DataBind();
    }

    protected void repMedia_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string[] lname = e.CommandName.ToString().Split('_');
        int id = Convert.ToInt32(lname[1]);
        string[] largument = e.CommandArgument.ToString().Split('_');
        int index = Convert.ToInt32(largument[0]);
        int page = Convert.ToInt32(largument[1]);
        string keyword = hdfKeyWord.Value;
        string action = lname[0];
        if (action == "Delete")
        {
            CalendarWork multi = busmedia.LayTheoID(id);
            if (busmedia.Xoa(id))
            {
                (new SendMessage()).SendMessageCalendarLamViec(multi, Convert.ToInt32(Session["UserID"]), "Del");
                (new UserInObject()).XoaTheoDoiTuong("Calendar", id);
                ShowListContent(index, keyword, page);
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được lịch làm việc này !')", true);
        }
    }

    protected void repPagination_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "pagination")
        {
            string[] lvalue = e.CommandArgument.ToString().Split('_');
            int current = Convert.ToInt32(lvalue[0]);
            int index = Convert.ToInt32(lvalue[1]);
            string keyword = hdfKeyWord.Value;
            ShowListContent(index, keyword, current);
        }
    }
}