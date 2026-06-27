using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_Internal_PhotoDetail : System.Web.UI.Page
{
    MultiMedia busmedia = new MultiMedia();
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
        int id = 0;
        if (!Int32.TryParse(Encode.Decrypt(Request.QueryString["ID"]), out id))
            Response.Redirect(Link.Notfound());

        // Update thong bao
        (new Message()).SuaTrangThai(Convert.ToInt32(Session["UserID"]), "Photo", id, true); // Bỏ tin nhắn của công việc này.
        (new UserInObject()).CongLuotXem(Convert.ToInt32(Session["UserID"]), "Photo", id); // Công thêm lượt xem.

        MultiMedia data = busmedia.LayTheoID(id);
        if (data == null)
            Response.Redirect(Link.Notfound());
        ltrAlbumName.Text = data.Name;
        List<String> listImages = new List<String>();
        string[] images = data.Attachments.Split('\'');
        foreach (string temp in images)
        {
            if (temp != "")
                listImages.Add(temp);
        }

        if (data.CreateDate != null)
            lbInfo.Text = "Tạo bởi: " + (new SendMessage()).LayNameUser(data.CreateBy) + ", vào lúc " + Helper.ShowDateTime(Convert.ToDateTime(data.CreateDate));
        repImages.DataSource = listImages;
        repImages.DataBind();
    }
}