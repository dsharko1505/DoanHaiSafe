using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Class;
using SystemControl.ClassDB;

namespace SystemControl.Connect
{
    public class CheckView
    {
        Permission busquyen = new Permission();
        UserInObject bususerin = new UserInObject();
        
        public bool CheckWork(int iduser, string username, Work data)
        {
            /* Neu co quyen chinh sua cong viec
            if (busquyen.KiemTraQuyenHan(iduser, "EditWork"))
                return true;
             Neu co quyen quan ly du an
            if (busquyen.KiemTraQuyenHan(iduser, "EditProject"))
                return true;      */
            // Nếu tạo thì có quyền xem
            if (data.CreateBy == username)
                return true;
            User current = new User().LayTheoID(iduser);
            if (current.TypeID == "GD" || current.TypeID == "PGD")
                return true;
            // Tim trong ds chia se
            if (bususerin.DemTheoID(iduser, "Work", data.ID) > 0)
                return true;
            // Cấp trên có quyền xem công việc do cấp dưới tạo
            List<User> dsUser = new User().LayDsPhanViec(iduser);
            foreach (var user in dsUser)
                if (user.Username == data.CreateBy)
                    return true;
            // Người có quyền xem dự án, hoặc người tạo dự án thì có quyền xem công việc trong dự án
            if (data.ProjectID != null)
            {                
                if(bususerin.DemTheoID(iduser, "Project", Convert.ToInt32(data.ProjectID)) > 0)
                    return true;
                Project duan = new Project().LayTheoID(Convert.ToInt32(data.ProjectID));
                if (duan.CreateBy == username)
                    return true;
            }
            return false;
        }

        public bool CheckDiscussion(int iduser, string username, Discussion data)
        {
            if (data.CreateBy == username)
                return true;
            // Tim trong ds chia se
            if (bususerin.DemTheoID(iduser, "Discussion", data.ID) > 0)
                return true;
            return false;
        }
        public bool CheckPDocument(int iduser, string username, MultiMedia data)
        {
            if (data.CreateBy == username)
                return true;
            // Tim trong ds chia se
            if (bususerin.DemTheoID(iduser, "PDocument", data.ID) > 0)
                return true;
            return false;
        }
        public bool CheckCalendar(int iduser, string username, CalendarWork data)
        {
            if (data.CreateBy == username)
                return true;
            // Tim trong ds chia se
            if (bususerin.DemTheoID(iduser, "Calendar", data.ID) > 0)
                return true;
            return false;
        }
        public bool CheckProject(int iduser, string username, Project data)
        {
            if (busquyen.KiemTraQuyenHan(iduser, "EditProject"))
                return true;
            if (bususerin.DemTheoID(iduser, "Project", data.ID) > 0)
                return true;
            return false;
        }
        public bool CheckMeeting(int iduser, string username, MeetingInvitation data)
        {
            if (busquyen.KiemTraQuyenHan(iduser, "EditMeeting"))
                return true;
            if (bususerin.DemTheoID(iduser, "Meeting", data.ID) > 0)
                return true;
            return false;
        }
        public bool CheckNotification(int iduser, string username, Notification data)
        {
            if (busquyen.KiemTraQuyenHan(iduser, "EditNotification"))
                return true;
            if (bususerin.DemTheoID(iduser, "Notification", data.ID) > 0)
                return true;
            return false;
        }
        public bool CheckText(int iduser, string username, Text data)
        {
            if (data.CreateBy == username && busquyen.KiemTraQuyenHan(iduser, "EditText"))
                return true;
            if (busquyen.KiemTraQuyenHan(iduser, "EditTextFull"))
                return true;
            if (bususerin.DemTheoID(iduser, "Text", data.ID) > 0)
                return true;
            return false;
        }
    }
}
