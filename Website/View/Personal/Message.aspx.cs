using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Personal_Message : System.Web.UI.Page
{
    private Message busnoti = new Message();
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
        int PageSize = Convert.ToInt32(Application["PageSize"]);
        string page = Request.QueryString["Page"] ?? "1";
        int record;
        string fistPage = Link.Message();
        string pageFormat = Link.Message("{0}");
        List<Message> listThongbao = busnoti.PhanTrang(Convert.ToInt32(page), PageSize, out record, Convert.ToInt32(Session["UserID"]));
        if (listThongbao.Count > 0)
        {
            repMessage.DataSource = listThongbao;
            repMessage.DataBind();
        }
        else
        {
            lbMessage.Text = "Không có tin nhắn nào cho bạn !";
            lbMessage.CssClass = "text-muted";
            btnDelete.Visible = false;
            btnViewed.Visible = false;
            repMessage.Visible = false;
        }

        foreach (RepeaterItem row in repMessage.Items)
        {
            HiddenField hdfStatus = row.FindControl("hdfStatus") as HiddenField;
            LinkButton lbtViewed = row.FindControl("lbtViewed") as LinkButton;
            LinkButton lbtDeleted = row.FindControl("lbtDeleted") as LinkButton;
            if (Convert.ToBoolean(hdfStatus.Value))
                lbtViewed.Visible = false;
            else lbtDeleted.Visible = false;
        }

        Pager.ShowPages(page, record, fistPage, pageFormat);
    }

    protected void repMessage_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "CheckViewed")
        {
            busnoti.SuaTrangThai(Convert.ToInt64(e.CommandArgument), true);
            PopulateControls();
        }
        if (e.CommandName == "DeleteIt")
        {
            busnoti.Xoa(Convert.ToInt64(e.CommandArgument));
            PopulateControls();
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        List<Message> listThongbao = busnoti.LayTheoNguoiDung(Convert.ToInt32(Session["UserID"]));
        foreach (Message tinhan in listThongbao)            
            busnoti.Xoa(tinhan.ID);
        PopulateControls();
    }

    protected void btnViewed_Click(object sender, EventArgs e)
    {
        List<Message> listThongbao = busnoti.LayTheoNguoiDung(Convert.ToInt32(Session["UserID"]));
        foreach(Message tinhan in listThongbao)
            if (tinhan.Status != true)
                busnoti.SuaTrangThai(tinhan.ID, true);
        
        PopulateControls();
    }

}