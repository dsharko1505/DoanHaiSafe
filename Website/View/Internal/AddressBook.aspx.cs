using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Internal_AddressBook : System.Web.UI.Page
{
    User busnd = new User();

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
        string page = Request.QueryString["Page"] ?? "1";
        string key = Request.QueryString["Key"] ?? "";
        int pageSize = Convert.ToInt32(Application["PageSize"]);
        string firstPage = "";
        string pageFormath = "";

        List<User> dsnd = busnd.LayThanhVien().OrderBy(b => b.Fullname).ToList();

        if (key != String.Empty)
        {
            key = Helper.RestoreWhite(key);
            lbTitleSmall.Text = "Kết quả tìm kiếm với từ khóa: " + key;
            dsnd = dsnd.Where(b => Helper.RejectMarks(b.Fullname).Contains(Helper.RejectMarks(key))).ToList();
            firstPage = Link.AddressBook_Search(key);
            pageFormath = Link.AddressBook_Search(key, "{0}");
        }

        repAddress.DataSource = dsnd.Select(b => new
        {
            Fullname = b.Fullname,
            b.Avatar,
            b.Email,
            b.Phone,
            b.Address,
            b.Position,
            b.Birthday,
            GroupName = (new UserGroup()).LayTheoID(Convert.ToInt32( b.GroupID)).Name,
        }).Skip((Convert.ToInt32(page) - 1) * pageSize).Take(pageSize);
        repAddress.DataBind();
        firstPage = Link.AddressBook();
        pageFormath = Link.AddressBook("{0}");
        Pager.ShowPages(page, dsnd.Count, firstPage, pageFormath);
        if (dsnd.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy kết quả nào !";
            lbMessage.CssClass = "text-warning";
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            Response.Redirect(Link.AddressBook_Search(txtSearch.Text));
    }
}