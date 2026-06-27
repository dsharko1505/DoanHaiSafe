using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Discussion_Discussions : System.Web.UI.Page
{
    Discussion busthaoluan = new Discussion();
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

    public void PopulateControls()
    {
        string pageCurrent = Request.QueryString["Page"] ?? "1";
        int PageSize = Convert.ToInt32(Application["PageSize"]);
        string firstPage = "";
        string pageFormath = "";

        List<UserInObject> ngofdis = (new UserInObject()).LayTheoNguoiDung("Discussion", Convert.ToInt32(Session["UserID"]));
        List<Discussion> showthaolu = (new GetList()).LayDanhSachDiscussion(Convert.ToInt32(Session["UserID"]), Session["Username"].ToString());

        firstPage = Link.Discussions();
        pageFormath = Link.Discussions("{0}");
        if (showthaolu.Count > 0)
        {
            DiscussionsControl.Bind(showthaolu.Skip((Convert.ToInt32(pageCurrent) - 1) * PageSize).Take(PageSize).ToList());
            Pager.ShowPages(pageCurrent, showthaolu.Count, firstPage, pageFormath);
        }
        else
        {
            lbMessage.Text = "Không tìm thấy kết quả nào !";
            lbMessage.CssClass = "text-warning icon";
            DiscussionsControl.Visible = false;
        }

    }
}