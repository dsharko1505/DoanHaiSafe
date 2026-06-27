using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SystemControl.Connect;
using SystemControl.ClassDB;
using SystemControl.Class;

public partial class View_UserControl_NavSidebar : System.Web.UI.UserControl
{
    Permission busquyen = new Permission();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadLink();
            UnableAllLink();
            EnableUser();
            EnableSystem();
            EnablePersonal();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Work"))
                EnableWork();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Service"))
                EnableService();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "VacationTime"))
                EnableVacationTime();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Estate"))
                EnableEstate();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Meeting"))
                EnableMeeting();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Notification"))
                EnableNotification();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Internal"))
                EnableInternal();
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "Text"))
                EnableText();
            /*
            if ((new HostKey()).CheckModule(HttpContext.Current.Request.Url.Host, "WorkSchedule"))
                EnableWordSchedule(); */
        }
    }

    private void LoadLink()
    {
        hplHome.NavigateUrl = Link.Home();
        // Work
        //hplMWork.NavigateUrl = Link.WorksExecute();
        //if(Session["TypeID"].ToString() == "GD")
        //    hplMWork.NavigateUrl = Link.WorksAssign();
        hplAddWork.NavigateUrl = Link.AddWork();
        hplProjects.NavigateUrl = Link.Projects();
        hplWorks.NavigateUrl = Link.WorksAssign();
        hplViewWork.NavigateUrl = Link.WorksView();
        hplSystemWork.NavigateUrl = Link.WorksSystem();
        hplExecuteWork.NavigateUrl = Link.WorksExecute();
        hplStatisticWork.NavigateUrl = Link.Statistics();
        // System
        hplSystemLogs.NavigateUrl = Link.SystemLogs();
        hplSetting.NavigateUrl = Link.SystemSetting();
        // Users
        hplAddUser.NavigateUrl = Link.AddUser();
        hplUsers.NavigateUrl = Link.Users();
        hplUsersGroup.NavigateUrl = Link.UserGroups();
        hplDiscussion.NavigateUrl = Link.Discussions();
        // Meeting
        hplAddInvation.NavigateUrl = Link.AddMeeting();
        hplMeetings.NavigateUrl = Link.Meetings();
        hplMLeader.NavigateUrl = Link.Leaders();
        hplMCatMeeting.NavigateUrl = Link.Categorys("Meeting");
        hplInvationMember.NavigateUrl = Link.Meetings();
        // Notifications
        hplAddNot.NavigateUrl = Link.AddNotification();
        hplNotifications.NavigateUrl = Link.Notifications();
        hplMLeader2.NavigateUrl = Link.Leaders();
        hplCatNot.NavigateUrl = Link.Categorys("Notification");
        hplNotificationMember.NavigateUrl = Link.Notifications();
        // Services
        //hplAddService.NavigateUrl = Link.AddService();
        hplServicesRentOut.NavigateUrl = Link.Services() + "?Rent=false";
        hplServices.NavigateUrl = Link.Services() + "?Rent=true";
        hplServiceCustomers.NavigateUrl = Link.Customers();
        hplCatService.NavigateUrl = Link.CategoryServices("Service");

        // Internal
        //hplAddressBook.NavigateUrl = Link.AddressBook();
        hplDocuments.NavigateUrl = Link.Documents();
        //hplPhotos.NavigateUrl = Link.Photos();
        hplVideos.NavigateUrl = Link.Videos();
        // Text
        //hplTextIn.NavigateUrl = Link.TextIns();
        //hplTextOut.NavigateUrl = Link.TextOuts();
        hplTextInternal.NavigateUrl = Link.TextInternals();
        hplSouceText.NavigateUrl = Link.Sources("Source_Text");
        hplCatText.NavigateUrl = Link.Categorys("Cat_Text");
        hplGroupText.NavigateUrl = Link.Categorys("Group_Text");
        // Personal
        hplDocumentsP.NavigateUrl = Link.PDocuments();
        hplDocumentsS.NavigateUrl = Link.SDocuments();
        hplCalendars.NavigateUrl = Link.Calendars();
        hplBusinessCard.NavigateUrl = Link.BusinessCards();
        // Vacation Time
        hplAddVacation.NavigateUrl = Link.AddVacation();
        hplMgerVacation.NavigateUrl = Link.Vacation();
        hplStatisticsVacation.NavigateUrl = Link.Vacations();
        // Estate Manager
        hplMembers.NavigateUrl = Link.Members();
        hplEstates.NavigateUrl = Link.Estates();
        hplEstateCategory.NavigateUrl = Link.CategoryEstates();
        /* Work Schedule
        //hplWorkSchedule.NavigateUrl = ;
        //hplWorkSchedules.NavigateUrl = ;
        hplCustomerCard.NavigateUrl = Link.CustomerCards();
        hplCatWorkSchedule.NavigateUrl = Link.CategoryWorkSchedule();
        hplWorkSchedule.NavigateUrl = Link.WorkSchedule("Today");
        //hplWorkSchedules.NavigateUrl = Link.WorkSchedule("Today");
        hplWorkScheduleStatistics.NavigateUrl = Link.WorkScheduleStatistics();
        string html = "<li> <a href='{0}'> <i class='fa {1}'></i> {2} {3} </a> </li>";
        //WorkSchedule tomorrow = new WorkSchedule().LayTatCa(Convert.ToInt32(Session["UserID"]))
        //    .FirstOrDefault(b => b.CreateDate > DateTime.Today && b.CreateDate < DateTime.Today.AddDays(1));
        //if (tomorrow == null)
        {
            // Chỉ đơn giản là đếm những kế hoạch làm việc chưa có lịch
            int count = new WorkScheduleDetail().LayTatCa(Convert.ToInt32(Session["UserID"]))
                .Where(b => b.EffectiveDate >= DateTime.Today && b.ScheduleID == null).Count();
            string notice = "";
            
            notice = "<span class='bg-red' style='width:15px;display:inline-block;text-align:center;border-radius:3px;float:right;'>" + count + "</span>";
            ltrEditSchedule.Text = String.Format(html, Link.AddWorkSchedule(), "fa-plus", " Lập lịch làm việc mới", notice);
        }
        ltrEditSchedule.Visible = false; */
    }

    private void UnableAllLink()
    {
        // Works
        hplMWork.Visible = false;
        hplAddWork.Visible = false;
        hplWorks.Visible = false;
        hplProjects.Visible = false;
        hplExecuteWork.Visible = false;
        hplViewWork.Visible = false;
        hplSystemWork.Visible = false;
        hplDiscussion.Visible = false;
        hplStatisticWork.Visible = false;
        // Service
        //hplMService.Visible = false;
        //hplServicesRentOut.Visible = false;
        //hplServices.Visible = false;
        //hplServiceCustomers.Visible = false;
        //hplCatService.Visible = false;

        /*Lịch làm việc
        hplMWordSchedule.Visible = false;
        hplWorkSchedule.Visible = false;
        //hplWorkSchedules.Visible = false;
        hplCustomerCard.Visible = false;
        hplCatWorkSchedule.Visible = false;
        hplWorkScheduleStatistics.Visible = false; */
        // Notifications
        hplAddNot.Visible = false;
        hplNotifications.Visible = false;
        hplCatNot.Visible = false;
        hplMLeader2.Visible = false;
        hplNotificationMember.Visible = false;
        hplMNotification.Visible = false;
        //Meeting
        hplMInvation.Visible = false;
        hplAddInvation.Visible = false;
        hplMeetings.Visible = false;
        hplMLeader.Visible = false;
        hplMCatMeeting.Visible = false;
        hplInvationMember.Visible = false;

        //Users
        hplMUser.Visible = false;
        hplAddUser.Visible = false;
        hplUsers.Visible = false;
        hplUsersGroup.Visible = false;
        //hplAddressBook.Visible = false;
        // System
        hplSystemLogs.Visible = false;
        hplMSystem.Visible = false;
        hplSetting.Visible = false;
        // Text 
        hplMText.Visible = false;
        //hplTextIn.Visible = false;
        //hplTextOut.Visible = false;
        hplTextInternal.Visible = false;
        hplSouceText.Visible = false;
        hplCatText.Visible = false;
        hplGroupText.Visible = false;
        // Internal
        //hplInternal.Visible = false;
        //hplAddressBook.Visible = false;
        hplDocuments.Visible = false;
        //hplPhotos.Visible = false;
        hplVideos.Visible = false;
        // Personal
        hplDocumentsP.Visible = false;
        hplDocumentsS.Visible = false;
        hplCalendars.Visible = false;
        hplBusinessCard.Visible = false;

        // Vacation Time
        hplMVacationTime.Visible = false;
        hplAddVacation.Visible = false;
        hplMgerVacation.Visible = false;
        hplStatisticsVacation.Visible = false;

        // Estate
        hplMEstate.Visible = false;
        hplMembers.Visible = false;
        hplEstates.Visible = false;
        hplEstateCategory.Visible = false;

    }
    private void EnableVacationTime()
    {
        hplMVacationTime.Visible = true;

        int userID = Convert.ToInt32(Session["UserID"]);
        User user = new User().LayTheoID(Convert.ToInt32(userID));
        if (busquyen.KiemTraNhieuQuyen(userID, "SendVacation") || busquyen.KiemTraNhieuQuyen(userID, "ConfirmVacation"))
            hplStatisticsVacation.Visible = true;
        if (busquyen.KiemTraNhieuQuyen(userID, "ConfirmVacation"))
        {
            hplMgerVacation.Visible = false;
            hplAddVacation.Visible = false;
            hplMVacationTime.NavigateUrl = Link.Vacations();
        }
        if (user.TypeID != "GD" && user.TypeID != "PGD")
        {
            hplAddVacation.Visible = true;
            hplMgerVacation.Visible = true;
        }
    }
    private void EnableEstate()
    {
        hplMEstate.Visible = true;
        hplMembers.Visible = true;
        hplEstates.Visible = true;
        hplEstateCategory.Visible = true;
    }
    private void EnableText()
    {
        hplMText.Visible = true;
        //hplTextIn.Visible = true;
        //hplTextOut.Visible = true;
        hplTextInternal.Visible = true;
        //if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditSourceText"))
        //hplSouceText.Visible = true;
        // if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditCatText"))
        //hplCatText.Visible = true;
        // Hiển thị mục Quy trình vận hành để người dùng vào xem/quản lý nhóm quy trình
        // Mục này dùng dữ liệu Category với ModuleID = Group_Text.
        hplGroupText.Visible = true;
    }
    private void EnableService()
    {
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditService"))
        {
            hplMService.Visible = true;
            hplServicesRentOut.Visible = true;
            hplServices.Visible = true;
            hplServiceCustomers.Visible = true;
            hplCatService.Visible = true;
        }

    }
    private void EnableMeeting()
    {
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditCatMeeting"))
            hplMCatMeeting.Visible = true;
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditLeader"))
            hplMLeader.Visible = true;
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditMeeting"))
        {
            hplAddInvation.Visible = true;
            hplMeetings.Visible = true;
        }
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditCatMeeting,EditLeader,EditMeeting"))
        {
            hplMInvation.Visible = true;
            hplMeetings.Visible = true;
        }
        else
            hplInvationMember.Visible = true;
    }

    private void EnableNotification()
    {
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditCatNotification"))
            hplCatNot.Visible = true;
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditLeader"))
            hplMLeader2.Visible = true;
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditNotification"))
        {
            hplAddNot.Visible = true;
            hplNotifications.Visible = true;
        }
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditCatNotification,EditNotification"))
        {
            hplMNotification.Visible = true;
            hplNotifications.Visible = true;
        }
        else
            hplNotificationMember.Visible = true;
    }

    private void EnableInternal()
    {
        //hplAddressBook.Visible = true;
        //hplInternal.Visible = true;
        hplDocuments.Visible = true;
        //hplPhotos.Visible = true;
        hplVideos.Visible = true;
    }

    private void EnableUser()
    {
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditUser"))
        {
            hplMUser.Visible = true;
            hplAddUser.Visible = true;
            hplUsers.Visible = true;
        }
        if (busquyen.KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditUserGroup"))
        {
            hplMUser.Visible = true;
            hplUsersGroup.Visible = true;
        }

        if (busquyen.KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "EditUserPermission"))
        {
            hplMUser.Visible = true;
            hplUsers.Visible = true;
        }
    }

    private void EnableSystem()
    {
        if (busquyen.KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "System"))
        {
            hplSystemLogs.Visible = true;
            hplMSystem.Visible = true;
            // Ẩn mục Cấu hình hệ thống theo yêu cầu, chỉ giữ Nhật ký hệ thống
            hplSetting.Visible = false;
        }
    }

    private void EnableWork()
    {
        hplMWork.Visible = true;
        if (Session["TypeID"].ToString() != "GD")
            hplExecuteWork.Visible = true;
        //hplViewWork.Visible = true;
        hplDiscussion.Visible = true;
        hplStatisticWork.Visible = true;
        if (Session["TypeID"].ToString() != "GD")
            hplExecuteWork.Visible = true;
        hplWorks.Visible = true;
        hplAddWork.Visible = true;
        if (busquyen.KiemTraNhieuQuyen(Convert.ToInt32(Session["UserID"]), "EditWork")
            && new User().LayDsPhanViec(Convert.ToInt32(Session["UserID"])).Count > 0)
        {

            //hplWorks.Visible = true;
            hplSystemWork.Visible = true;
            hplProjects.Visible = true;
        }
    }

    public void EnablePersonal()
    {
        // Personal
        hplDocumentsP.Visible = true;
        hplDocumentsS.Visible = true;
        //hplBusinessCard.Visible = true;        
        //hplCalendars.Visible = true;
        //hplBusinessCard.Visible = true;
    }
    /*
    public void EnableWordSchedule()
    {
        hplMWordSchedule.Visible = true;
        hplCustomerCard.Visible = true;
        hplCatWorkSchedule.Visible = true;
        hplWorkScheduleStatistics.Visible = true;
        hplWorkSchedule.Visible = true;
        //hplWorkSchedules.Visible = true;
        if (//new Permission().KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "SendWorkSchedule") ||
            new Permission().KiemTraQuyenHan(Convert.ToInt32(Session["UserID"]), "ConfirmWorkSchedule") || 
            Session["TypeID"].ToString() == "Admin" )
        {            
        }   
        else
        {            
            ltrEditSchedule.Visible = true;            
        }
    } */
}