using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;
using SystemControl.Connect;

public partial class View_Personal_BusinessCardDetail : System.Web.UI.Page
{
    BusinessCard busmedia = new BusinessCard();
    User busnguoidung = new User();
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
        (new Message()).SuaTrangThai(Convert.ToInt32(Session["UserID"]), "PDocument", id, true); // Bỏ tin nhắn của công việc này.
        (new UserInObject()).CongLuotXem(Convert.ToInt32(Session["UserID"]), "PDocument", id); // Công thêm lượt xem.

        BusinessCard data = busmedia.LayTheoID(id);
        if (data == null)
            Response.Redirect(Link.Notfound());

        ltrAlbumName.Text = "Danh Thiếp";
        ltrAddress.Text = data.Address;
        ltrEmail.Text = data.Email;
        ltrFullname.Text = data.FullName;
        ltrNote.Text = data.Note;
        ltrPhone.Text = data.Phone;

    }
}