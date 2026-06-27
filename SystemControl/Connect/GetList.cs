using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Class;
using SystemControl.ClassDB;

namespace SystemControl.Connect
{
    public class GetList
    {
        Permission busquyen = new Permission();
        UserInObject bususerin = new UserInObject();
        
        public List<Work> LayDanhSachWork(int iduser, int vaitro)
        {
            Work buscongviec = new Work();
            List<Work> result = new List<Work>();
            
            // Lại lấy theo công việc đang thực hiện =))
            if (vaitro == 1)
            {
                result = new Work().LayTatCa().Where(b => b.MainResponsibleID == iduser && b.Status != 0).ToList();
            }
            else {
                List<UserInObject> ngincv = bususerin.LayTheoNguoiDungVaVaiTro("Work", iduser, vaitro);

                for (int i = 0; i < ngincv.Count; i++)
                {
                    Work temp = buscongviec.LayTheoID(ngincv[i].ObjectID);
                    if (temp != null)
                    {
                        if (vaitro == 2) // Người dùng được ủy quyền được xem công việc ở bất cứ trạng thái nào.
                            result.Add(temp);
                        else if (temp.Status != 0) // Người dùng khác chỉ được xem công việc khi đang phát hành.
                            result.Add(temp);
                    }

                }
            } 
                
            
            return result.OrderByDescending(b => b.ID).ToList();
        }
        public List<Work> LayDanhSachWork(int iduser)
        {
            Work buscongviec = new Work();
            List<Work> result = new List<Work>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("Work", iduser);
            for (int i = 0; i < ngincv.Count; i++)
            {
                Work temp = buscongviec.LayTheoID(ngincv[i].ObjectID);
                result.Add(temp);
                
            }
            return result.OrderByDescending(b => b.ID).ToList();
        }
        public List<Discussion> LayDanhSachDiscussion(int iduser, string usernme)
        {
            Discussion buscongviec = new Discussion();
            List<Discussion> result = new List<Discussion>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("Discussion", iduser);
            for (int i = 0; i < ngincv.Count; i++)
            {
                Discussion temp = buscongviec.LayTheoID(ngincv[i].ObjectID);
                if (temp != null)
                    result.Add(temp);
            }
            return result.OrderByDescending(b => b.ID).ToList();
        }

        public List<Work> LayDanhSachWork(int iduser, string usernme)
        {
            Work buscongviec = new Work();
            // Neu co quyen quan ly du an thi duoc thay tat ca cong viec thuoc ve du an
            if (busquyen.KiemTraQuyenHan(iduser, "EditProject"))
                return buscongviec.LayTatCa().Where(b => b.ProjectID != null || b.CreateBy == usernme).ToList();
            // Khong thi loc ra nhung cong viec duoc chia se
            List<Work> result = new List<Work>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("Work", iduser);
            for (int i = 0; i < ngincv.Count; i++)
            {
                Work temp = buscongviec.LayTheoID(ngincv[i].ObjectID);
                if (temp != null && temp.Status != 0)
                    result.Add(temp);
            }
            // Them vao nhung cong viec co trong du an duoc chia se
            List<Project> dsduan = LayDanhSachProject(iduser, usernme);
            for (int i = 0; i < dsduan.Count; i++)
            {
                List<Work> dsWork = buscongviec.LayTheoDuAn(dsduan[i].ID);
                for (int j = 0; j < dsWork.Count; j++)
                {
                    bool kiemtra = true;
                    for (int k = 0; k < result.Count; k++)
                        if (result[k].ID == dsWork[j].ID)
                        {
                            kiemtra = false;
                            break;
                        }
                    if (kiemtra)
                        result.Add(dsWork[j]);
                }
            }
            // Neu co quyen them cong viec thi lay them nhung cong viec da tao
            if (busquyen.KiemTraQuyenHan(iduser, "EditWork"))
            {
                List<Work> listtemp = buscongviec.LayTheoNguoiTao(usernme);
                for (int i = 0; i < listtemp.Count; i++)
                {
                    bool kiemtra = true;
                    for (int j = 0; j < result.Count; j++)
                        if (result[j].ID == listtemp[i].ID)
                        {
                            kiemtra = false;
                            break;
                        }
                    if (kiemtra)
                        result.Add(listtemp[i]);
                }
            }
            return result.OrderByDescending(b => b.ID).ToList();
        }

        public List<Project> LayDanhSachProject(int iduser, string usernme)
        {
            Project busduan = new Project();
            User user = new User().LayTheoID(iduser);
            // Nếu là GD thì có thể thấy tất cả dự án
            if (user.TypeID == "GD")
                return busduan.LayTatCa();
            // Khong thi loc ra nhung du an duoc chia se
            List<Project> result = busduan.LayTheoNguoiTao(usernme);
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("Project", iduser);
            for (int i = 0; i < ngincv.Count; i++)
            {
                Project temp = busduan.LayTheoID(ngincv[i].ObjectID);
                if (temp != null)
                    result.Add(temp);
            }
            return result.OrderByDescending(b => b.ID).ToList();
        }

        public List<MeetingInvitation> LayDanhSachMeetingInvitation(int iduser, string usernme)
        {
            MeetingInvitation busduan = new MeetingInvitation();
            // Neu co quyen quan ly du an thi duoc thay tat ca du an
            if (busquyen.KiemTraQuyenHan(iduser, "EditMeeting"))
                return busduan.LayTatCa();
            // Khong thi loc ra nhung du an duoc chia se va da phat hanh
            List<MeetingInvitation> result = new List<MeetingInvitation>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("Meeting", iduser);
            for (int i = 0; i < ngincv.Count; i++)
            {
                MeetingInvitation temp = busduan.LayTheoID(ngincv[i].ObjectID);
                if (temp != null && temp.Status == 1)
                    result.Add(temp);
            }
            return result.OrderByDescending(b => b.ID).ToList();
        }

        public List<Notification> LayDanhSachNotification(int iduser, string usernme)
        {
            Notification busnotice = new Notification();
            // Neu co quyen quan ly du an thi duoc thay tat ca du an
            if (busquyen.KiemTraQuyenHan(iduser, "EditNotification"))
                return busnotice.LayTatCa();
            // Khong thi loc ra nhung du an duoc chia se va da phat hanh
            List<Notification> result = new List<Notification>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("Notification", iduser);
            for (int i = 0; i < ngincv.Count; i++)
            {
                Notification temp = busnotice.LayTheoID(ngincv[i].ObjectID);
                if (temp != null && temp.Status == 1)
                    result.Add(temp);
            }
            return result.OrderByDescending(b => b.ID).ToList();
        }

        public List<Text> LayDanhSachText(int iduser, string usernme)
        {
            Text buscongviec = new Text();
            // Neu co quyen quan ly tat ca van ban thi duoc lay tat ca
            if (busquyen.KiemTraQuyenHan(iduser, "EditTextFull"))
                return buscongviec.LayTatCa();
            // Khong thi loc ra nhung van ban duoc chia se
            List<Text> result = new List<Text>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("Text", iduser);
            for (int i = 0; i < ngincv.Count; i++)
            {
                Text temp = buscongviec.LayTheoID(ngincv[i].ObjectID);
                if (temp != null)
                    result.Add(temp);
            }
            // Neu co quyen them nhap van ban thi lay them nhung van ban da tao
            if (busquyen.KiemTraQuyenHan(iduser, "EditText"))
            {
                List<Text> listtemp = buscongviec.LayTheoNguoiTao(usernme);
                for (int i = 0; i < listtemp.Count; i++)
                {
                    bool kiemtra = true;
                    for (int j = 0; j < result.Count; j++)
                        if (result[j].ID == listtemp[i].ID)
                        {
                            kiemtra = false;
                            break;
                        }
                    if (kiemtra)
                        result.Add(listtemp[i]);
                }
            }
            return result.OrderByDescending(b => b.ID).ToList();
        }
        public List<BusinessCard> LayDanhSachKhachHangDuocXem(int iduser, string usernme)
        {
            BusinessCard busmuti = new BusinessCard();

            List<BusinessCard> result = new List<BusinessCard>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("CustomerCard", iduser)
                                    .OrderByDescending(b => b.CreateBy).ToList();
            for (int i = 0; i < ngincv.Count; i++)
            {
                BusinessCard temp = busmuti.LayTheoID(ngincv[i].ObjectID);
                if (temp != null)
                    result.Add(temp);
            }
            // Bo Di nhung ho so da tao            
            return result.Where(b => b.CreateBy != usernme).ToList();
        }
        public List<MultiMedia> LayDanhSachHoSoDuocXem(int iduser, string usernme)
        {
            MultiMedia busmuti = new MultiMedia();

            List<MultiMedia> result = new List<MultiMedia>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("PDocument", iduser)
                                    .OrderByDescending(b => b.CreateBy).ToList();
            for (int i = 0; i < ngincv.Count; i++)
            {
                MultiMedia temp = busmuti.LayTheoID(ngincv[i].ObjectID);
                if (temp != null)
                    result.Add(temp);
            }
            // Bo Di nhung ho so da tao            
            return result.Where(b => b.CreateBy != usernme).ToList();
        }
        public List<CalendarWork> LayDanhSachCalendarDuocXem(int iduser, string usernme)
        {
            CalendarWork busmuti = new CalendarWork();

            List<CalendarWork> result = new List<CalendarWork>();
            List<UserInObject> ngincv = bususerin.LayTheoNguoiDung("Calendar", iduser).ToList();
            for (int i = 0; i < ngincv.Count; i++)
            {
                CalendarWork temp = busmuti.LayTheoID(ngincv[i].ObjectID);
                if (temp != null)
                    result.Add(temp);
            }
            // Bo Di nhung ho so da tao            
            return result.Where(b => b.CreateBy != usernme).ToList();
        }
    }
}
