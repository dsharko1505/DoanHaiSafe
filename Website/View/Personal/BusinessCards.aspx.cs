using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Personal_BusinessCards : System.Web.UI.Page
{
    Category bustheloai = new Category();
    BusinessCard busmedia = new BusinessCard();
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
        hplAddCard.NavigateUrl = Link.AddBusinessCard();
        // Lay tat ca
        List<BusinessCard> listmedia = busmedia.LayTatCa(Session["Username"].ToString());
        string keyword = Request.QueryString["Key"] ?? "";
        string firstPage = "";
        string pageFormat = "";
        if (keyword != "")
        {
            keyword = Helper.RestoreWhite(keyword);
            lbTitleSmall.Text = "Kết quả tìm kiếm với từ khóa: " + keyword;
            listmedia = listmedia.Where(b =>
                    Helper.RejectMarks(b.FullName).Contains(Helper.RejectMarks(keyword))).ToList();
            firstPage = Link.BusinessCards_Search(keyword);
            pageFormat = Link.BusinessCards_Search(keyword, "{0}");
        }
        else
        {
            firstPage = Link.BusinessCards();
            pageFormat = Link.BusinessCards("{0}");
        }
        if (listmedia.Count == 0)
        {
            lbMessage.Text = "Không tìm thấy danh thiếp nào !";
            lbMessage.Visible = true;
        }
        else { lbMessage.Visible = false; }
        string page = Request.QueryString["Page"] ?? "1";
        int pageCurrent = Convert.ToInt32(page);
        int pageSize = Convert.ToInt32(Application["PageSize"]);
        int howManyPage = (int)Math.Ceiling(listmedia.Count / (double)pageSize);
        List<BusinessCard> list = listmedia.OrderBy(b => b.FullName).Skip((pageCurrent - 1) * pageSize).Take(pageSize).ToList();
        repMedia.DataSource = list;
        repMedia.DataBind();
        Pager.ShowPages(pageCurrent.ToString(), listmedia.Count, firstPage, pageFormat);

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text == String.Empty)
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Bạn chưa nhập từ khóa !')", true);
        else
            Response.Redirect(Link.BusinessCards_Search(txtSearch.Text));
    }

    protected void repMedia_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string[] lname = e.CommandName.ToString().Split('_');
        int id = Convert.ToInt32(lname[1]);
        string action = lname[0];
        if (action == "Delete")
        {
            BusinessCard multi = busmedia.LayTheoID(id);
            if (busmedia.Xoa(id))
            {
                PopulateControls();
            }
            else ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Không xóa được danh thiếp này !')", true);
        }
    }
}