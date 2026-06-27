using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Class;
using SystemControl.ClassDB;

namespace SystemControl.Connect
{
    public class GetControl
    {
        Permission buspermission = new Permission();
        public bool ShowWorkControl(int userID, string username, Work work)
        {
            // Nguoi quan ly du an thi co toan quyen
            //if (buspermission.KiemTraQuyenHan(userID, "EditProject"))
            //    return true;
            // Neu cong viec ho da tao va ho co quyen chinh sua cong viec thi se co toan quyen      
            User current = new User().LayTheoID(userID);
            //if (current.TypeID == "GD")
            //    return true;
            if (work.CreateBy == username)
                //&& buspermission.KiemTraQuyenHan(userID, "EditWork"))
                return true;
            // Neu cong viec cua cap duoi tao thì cap trên có toàn quyền
            //List<User> dsUser = new User().LayDsPhanViec(userID);
            //foreach (User item in dsUser)
            //    if (work.CreateBy == item.Username)
            //        return true;
            return false;
        }
        public bool ShowProjectControl(int userID, string username, Project project)
        {
            User user = new User().LayTheoID(userID);
            if (user.TypeID == "GD")
                return true;
            if ( //project.CreateBy == user.Username &&
                buspermission.KiemTraQuyenHan(userID, "EditProject"))
                return true;

            return false;
        }
        public bool ShowMeetingControl(int userID, string username, MeetingInvitation gmh)
        {
            // Neu co quyen quan ly du an co toan quyen
            if (buspermission.KiemTraQuyenHan(userID, "EditMeeting"))
                return true;
            return false;
        }
        public bool ShowNotificationControl(int userID, string username, Notification gmh)
        {
            // Neu co quyen quan ly du an co toan quyen
            if (buspermission.KiemTraQuyenHan(userID, "EditNotification"))
                return true;
            return false;
        }
        public bool ShowTextControl(int userID, string username, Text data)
        {
            // Neu co quyen quan ly du an co toan quyen
            if (buspermission.KiemTraNhieuQuyen(userID, "EditTextFull"))
                return true;
            if (data.CreateBy == username && buspermission.KiemTraQuyenHan(userID, "EditText"))
                return true;
            return false;
        }
    }
}
