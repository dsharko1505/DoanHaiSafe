using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;

public partial class View_UserControl_CommentControl : System.Web.UI.UserControl
{
    Comment busbinhluan = new Comment();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadEditor();
        }
    }

    private void LoadEditor()
    {
        txtContent.Language = "vi";
        CKFinder.FileBrowser _FileBrowser = new CKFinder.FileBrowser();
        _FileBrowser.BasePath = "../ckfinder";
        _FileBrowser.SetupCKEditor(txtContent);
    }

    public void DisableComment()
    {
        pnEditor.Visible = false;
    }

    public void ShowComment(string idmodule, int idobject)
    {
        repComments.DataSource = busbinhluan.LayTheoDoiTuong(idmodule, idobject).OrderBy(b => b.ID).Select(b => new
        {
            Fullname = (new SendMessage()).LayNameUser(b.CreateBy),
            b.CreateDate,
            b.Content,
            b.ID,
        });
        repComments.DataBind();

        foreach (RepeaterItem row in repComments.Items)
        {
            HiddenField hdfID = row.FindControl("hdfID") as HiddenField;
            View_UserControl_AttractmentList AttractmentList = row.FindControl("AttractmentList") as View_UserControl_AttractmentList;
            Comment binhluan = busbinhluan.LayTheoID(Convert.ToInt32(hdfID.Value));
            if (binhluan.Attachments != null && binhluan.Attachments.Trim() != "")
                AttractmentList.ShowListFile("Đính kèm", binhluan.Attachments);
            else AttractmentList.Visible = false;
        }

        btnSubmit.CommandName = idmodule;
        btnSubmit.CommandArgument = idobject.ToString();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (txtContent.Text.Trim() == "")
        {
            lbMessageReport.Text = "Bạn chưa nhập nội dung thảo luận.";
            lbMessageReport.CssClass = "text-danger icon";
        }
        else
        {
            int idobject = Convert.ToInt32(btnSubmit.CommandArgument);
            string idmodule = btnSubmit.CommandName;
            Comment data = new Comment();
            data.IDObject = idobject;
            data.IDModule = idmodule;
            data.Attachments = AddFiles2.GetData();
            data.Content = txtContent.Text;
            data.CreateDate = DateTime.Now;
            data.CreateBy = Session["Username"].ToString();
            long result = busbinhluan.Them(data);
            if (result > 0)
            {
                if (idmodule == "Work")
                {
                    Work congviec = (new Work()).LayTheoID(idobject);
                    (new SendMessage()).SendMessageBinhLuanWork(congviec, Convert.ToInt32(Session["UserID"]), data.Content);
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Bình luận công việc: " + congviec.Name);
                }
                if (idmodule == "Discussion")
                {
                    Discussion thaoluan = (new Discussion()).LayTheoID(idobject);
                    (new SendMessage()).SendMessageBinhLuanTraoDoi(thaoluan, Convert.ToInt32(Session["UserID"]), data.Content);
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Bình luận chủ đề thảo luận: " + thaoluan.Name);
                }
                if (idmodule == "Project")
                {
                    Project project = (new Project()).LayTheoID(idobject);
                    (new SendMessage()).SendMessageBinhLuanProject(project, Convert.ToInt32(Session["UserID"]), data.Content);
                    (new SystemLog()).CapNhatHanhDong(Convert.ToInt64(Session["IDSystemLog"].ToString()), "Bình luận dự án: " + project.Name);
                }
               
                txtContent.Text = "";
                AddFiles2.RefreshForm();
                lbMessageReport.Text = "";

                ShowComment(idmodule, idobject);
            }
            else
            {
                lbMessageReport.Text = "Gửi bình luận thất bại.";
                lbMessageReport.CssClass = "text-danger icon";
            }
        }
    }
}