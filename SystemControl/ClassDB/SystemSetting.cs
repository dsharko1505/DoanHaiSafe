using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class SystemSetting
    {
        DataClassesDataContext context = new DataClassesDataContext();
        public bool Sua(SystemSetting cauhinh)
        {
            SystemSetting setting = context.SystemSettings.FirstOrDefault(b => b.ID == cauhinh.ID);
            if (setting != null)
            {
                setting.Limit = cauhinh.Limit;
                setting.ModifyBy = cauhinh.ModifyBy;
                setting.ModifyDate = cauhinh.ModifyDate;
                setting.ModuleID = cauhinh.ModuleID;
                setting.Name = cauhinh.Name;
                setting.Order = cauhinh.Order;
                setting.Type = cauhinh.Type;
                setting.Value = cauhinh.Value;
                context.SubmitChanges();
                return true;
            }
            else
            {
                context.SystemSettings.InsertOnSubmit(cauhinh);
                return true;
            }
            return false;
        }

        public SystemSetting GetPageSize()
        {
            SystemSetting data = context.SystemSettings.FirstOrDefault(b => b.ID == "PageSize");
            if (data == null)
            {
                data = new SystemSetting();
                data.ID = "PageSize";
                data.Type = 1;
                data.Order = 1;
                data.ModuleID = "full";
                data.Name = "Kích thước trang";
                data.Description = "Số dòng hiển thị trên 1 trang";
                data.Value = "10";
                context.SystemSettings.InsertOnSubmit(data);
                context.SubmitChanges();
            }

            return data;
        }
        public SystemSetting GetUpdatePassword()
        {
            SystemSetting data = context.SystemSettings.FirstOrDefault(b => b.ID == "UpdatePassword");
            if (data == null)
            {
                data = new SystemSetting();
                data.ID = "UpdatePassword";
                data.Type = 2;
                data.Order = 2;
                data.ModuleID = "full";
                data.Name = "Reset Password";
                data.Description = "Mật khẩu mặc định khi reset password";
                data.Value = "MyOffice";
                context.SystemSettings.InsertOnSubmit(data);
                context.SubmitChanges();
            }

            return data;
        }
        public SystemSetting GetExecutionTime()
        {
            SystemSetting data = context.SystemSettings.FirstOrDefault(b => b.ID == "ExecutionTime");
            if (data == null)
            {
                data = new SystemSetting();
                data.ID = "ExecutionTime";
                data.Type = 1;
                data.Order = 4;
                data.ModuleID = "Work";
                data.Name = "Xử lý công việc";
                data.Description = "Thời gian xử lý công việc mặc định (đơn vị tính: ngày)";
                data.Value = "7";
                context.SystemSettings.InsertOnSubmit(data);
                context.SubmitChanges();
            }

            return data;
        }

        public SystemSetting GetProjectTime()
        {
            SystemSetting data = context.SystemSettings.FirstOrDefault(b => b.ID == "ProjectTime");
            if (data == null)
            {
                data = new SystemSetting();
                data.ID = "ProjectTime";
                data.Type = 1;
                data.Order = 5;
                data.ModuleID = "Work";
                data.Name = "Xử lý dự án";
                data.Description = "Thời gian xử lý dự án mặc định (đơn vị tính: ngày)";
                data.Value = "30";
                context.SystemSettings.InsertOnSubmit(data);
                context.SubmitChanges();
            }

            return data;
        }
        public SystemSetting GetExpireNotification()
        {
            SystemSetting data = context.SystemSettings.FirstOrDefault(b => b.ID == "ExpireNotification");
            if (data == null)
            {
                data = new SystemSetting();
                data.ID = "ExpireNotification";
                data.Type = 1;
                data.Order = 6;
                data.ModuleID = "Notification";
                data.Name = "Thông báo hết hiệu lực";
                data.Description = "Thời gian thông báo hết hiệu lực (đơn vị tính: ngày)";
                data.Value = "30";
                context.SystemSettings.InsertOnSubmit(data);
                context.SubmitChanges();
            }

            return data;
        }
        public SystemSetting GetUnitReceive()
        {
            SystemSetting data = context.SystemSettings.FirstOrDefault(b => b.ID == "UnitSent");
            if (data == null)
            {
                data = new SystemSetting();
                data.ID = "UnitReceive";
                data.Type = 1;
                data.Order = 8;
                data.ModuleID = "InExForm";
                data.Name = "Đơn vị tiếp nhận";
                data.Description = "Ban giám đốc (hoặc bộ phận tiếp nhận thư từ, duyệt phiếu thu/chi,...) ";
                data.Value = "";
                context.SystemSettings.InsertOnSubmit(data);
                context.SubmitChanges();
            }

            return data;
        }
        public SystemSetting GetUnitSent()
        {
            SystemSetting data = context.SystemSettings.FirstOrDefault(b => b.ID == "UnitSent");
            if (data == null)
            {
                data = new SystemSetting();
                data.ID = "UnitSent";
                data.Type = 1;
                data.Order = 7;
                data.ModuleID = "Meeting";
                data.Name = "Đơn vị gởi";
                data.Description = "Đơn vị gởi thông báo và giấy mời họp mặc định";
                data.Value = "";
                context.SystemSettings.InsertOnSubmit(data);
                context.SubmitChanges();
            }

            return data;
        }
        public bool ReInstallDatabase()
        {
            context.UserChats.DeleteAllOnSubmit(
                (from a in context.UserChats select a).ToList());
            context.UserInObjects.DeleteAllOnSubmit(
                (from a in context.UserInObjects select a).ToList());
            context.Discussions.DeleteAllOnSubmit(
                (from a in context.Discussions select a).ToList());
            context.SystemLogs.DeleteAllOnSubmit(
                (from a in context.SystemLogs select a).ToList());
            context.CalendarWorks.DeleteAllOnSubmit(
                (from a in context.CalendarWorks select a).ToList());
            context.MultiMedias.DeleteAllOnSubmit(
                (from a in context.MultiMedias select a).ToList());
            context.Comments.DeleteAllOnSubmit(
                (from a in context.Comments select a).ToList());
         
            context.Notifications.DeleteAllOnSubmit(
                (from a in context.Notifications select a).ToList());
            context.MeetingInvitations.DeleteAllOnSubmit(
                (from a in context.MeetingInvitations select a).ToList());
  
            context.Messages.DeleteAllOnSubmit(
                (from a in context.Messages select a).ToList());            
            context.Texts.DeleteAllOnSubmit(
                (from a in context.Texts select a).ToList());
            context.Leaders.DeleteAllOnSubmit(
                (from a in context.Leaders select a).ToList());
            context.Categories.DeleteAllOnSubmit(
                (from a in context.Categories select a).ToList());
            context.Works.DeleteAllOnSubmit(
                (from a in context.Works select a).ToList());
            context.Projects.DeleteAllOnSubmit(
                (from a in context.Projects select a).ToList());
            context.VacationTimes.DeleteAllOnSubmit(
                (from a in context.VacationTimes select a).ToList());
            //context.BusinessCards.DeleteAllOnSubmit(
            //    (from a in context.BusinessCards select a).ToList());
            //context.WorkScheduleDetails.DeleteAllOnSubmit(
            //    (from a in context.WorkScheduleDetails select a).ToList());
            //context.WorkSchedules.DeleteAllOnSubmit(
            //    (from a in context.WorkSchedules select a).ToList());

            context.EstateTasks.DeleteAllOnSubmit(
                (from a in context.EstateTasks select a).ToList());
            context.Estates.DeleteAllOnSubmit(
                (from a in context.Estates select a).ToList());
            context.Customers.DeleteAllOnSubmit(
                (from a in context.Customers select a).ToList());
            context.Services.DeleteAllOnSubmit(
                (from a in context.Services select a).ToList());

            context.User_Permissions.DeleteAllOnSubmit(
                (from a in context.User_Permissions
                 where a.UserID != 1 select a).ToList());
            context.Users.DeleteAllOnSubmit(
                (from a in context.Users
                 where a.ID != 1 select a).ToList());
            
            var admin = context.Users.FirstOrDefault(b => b.ID == 1);
            if (admin != null)
            {
                admin.GroupID = null;
                admin.Status = 1;
                admin.Password = "MyOffice";
            }

            //context.UserGroups.DeleteAllOnSubmit(
            //    (from a in context.UserGroups where a.ParentID != null
            //     select a).ToList());
            //context.UserGroups.DeleteAllOnSubmit(
            //    (from a in context.UserGroups select a).ToList());
            context.SubmitChanges();
            return true;
        }
    }
}
