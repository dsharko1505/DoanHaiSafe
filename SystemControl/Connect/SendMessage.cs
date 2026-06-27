using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using SystemControl.ClassDB;

namespace SystemControl.Connect
{
    public class SendMessage
    {
        #region Send thong bao cong viec
        public bool SendMessageStatusWork(Work word, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = word.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Work", word.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(word.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {   
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Work";
                    not.UserID = temp.UserID;
                    not.Link = Link.WorkDetail(idWork);

                    if (word.Status == 0)
                        not.Description = user.Fullname + " đã thu hồi công việc này !";
                    if (word.Status == 1 && temp.Role == 1)
                        not.Description = user.Fullname + " đã thêm bạn vào danh sách xử lý công việc này !";
                    if (word.Status == 1 && temp.Role == 0)
                        not.Description = user.Fullname + " đã thêm bạn vào danh sách được xem công việc này !";
                    if (word.Status == 2)
                        not.Description = user.Fullname + " đã đề xuất kết thúc công việc này !";
                    if (word.Status == 3)
                        not.Description = user.Fullname + " đã kết thúc công việc này !";

                    if (word.IsInstant == true || word.IsImportant == true || word.IsUnexpected == true)
                        not.Level = 1; // Muc do 1 la cong viec khan cap
                    else
                        not.Level = 0; // Muc do 0 la cong viec binh thuong

                    not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }
            // Nếu chưa gởi thông báo cho người tạo công việc
            if (kiemtra && word.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Work";
                not.UserID = nguoitao.ID;
                not.Link = Link.WorkDetail(idWork);

                if (word.Status == 0)
                    not.Description = user.Fullname + " đã thu hồi công việc này !";
                if (word.Status == 1)
                    not.Description = user.Fullname + " đã phát hành công việc này !";
                if (word.Status == 2)
                    not.Description = user.Fullname + " đã đề xuất kết thúc công việc này !";
                if (word.Status == 3)
                    not.Description = user.Fullname + " đã kết thúc công việc này !";
                if (word.IsInstant == true || word.IsImportant == true || word.IsUnexpected == true)
                    not.Level = 1; // Muc do 1 la cong viec khan cap
                else
                    not.Level = 0; // Muc do 0 la cong viec binh thuong
                not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }
            if (word.Status == 0)                           
                new Message().XoaNhieu(new Message().LayTheoDoiTuong("Work",word.ID));
            
            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        public bool SendMessageUpdateWorkTime(Work word, int idUser)
        { // Chỉnh sửa thời gian công việc gởi thông báo cho các thành viên đang thực hiện công việc và người tạo công việc.
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = word.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuongVaVaiTro("Work", word.ID, 1);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(word.CreateBy);
            foreach (UserInObject temp in ndincv) // Gởi thông báo cho những người đang thực hiện
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Work";
                    not.UserID = temp.UserID;
                    not.Link = Link.WorkDetail(idWork);
                    not.Description = user.Fullname + " đã cập nhật thời gian xử lý công việc này !";

                    if (word.IsInstant == true || word.IsImportant == true || word.IsUnexpected == true)
                        not.Level = 1; // Muc do 1 la cong viec khan cap
                    else
                        not.Level = 0; // Muc do 0 la cong viec binh thuong

                    not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }
            // Nếu chưa gởi thông báo cho người tạo công việc
            if (kiemtra && word.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Work";
                not.UserID = nguoitao.ID;
                not.Link = Link.WorkDetail(idWork);
                not.Description = user.Fullname + " đã cập nhật thời gian xử lý công việc này !";

                if (word.IsInstant == true)
                    not.Level = 1; // Muc do 1 la cong viec khan cap
                else
                    not.Level = 0; // Muc do 0 la cong viec binh thuong

                not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;
                notis.Add(not);
            }
            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        // Làm gì có cái này ????
        public bool SendMessageAssignWork(Work word, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = word.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuongVaVaiTro("Work", word.ID, 2);
            List<Message> notis = new List<Message>();            
            User nguoitao = busnd.LayThongTin(word.CreateBy);
            foreach (UserInObject temp in ndincv)
            {                
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Work";
                    not.UserID = temp.UserID;
                    not.Link = Link.WorkDetail(idWork);
                    not.Description = user.Fullname + " đã thêm bạn vào danh sách được ủy quyền công việc này !";
                    
                    if (word.IsInstant == true)
                        not.Level = 1; // Muc do 1 la cong viec khan cap
                    else
                        not.Level = 0; // Muc do 0 la cong viec binh thuong

                    not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }
            
            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        // Làm gì có cái này ????
        public bool SendMessageUpdateWork(Work word, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = word.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuongVaVaiTro("Work", word.ID, 2);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(word.CreateBy);
            foreach (UserInObject temp in ndincv) // Gởi thông báo cho những người được ủy quyền
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Work";
                    not.UserID = temp.UserID;
                    not.Link = Link.WorkDetail(idWork);
                    not.Description = user.Fullname + " đã cập nhật công việc này !";

                    if (word.IsInstant == true || word.IsImportant == true || word.IsUnexpected == true)
                        not.Level = 1; // Muc do 1 la cong viec khan cap
                    else
                        not.Level = 0; // Muc do 0 la cong viec binh thuong

                    not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }
            // Nếu chưa gởi thông báo cho người tạo công việc
            if (kiemtra && word.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Work";
                not.UserID = nguoitao.ID;
                not.Link = Link.WorkDetail(idWork);
                not.Description = user.Fullname + " đã cập nhật công việc này !";

                if (word.IsInstant == true || word.IsImportant == true || word.IsUnexpected == true)
                    not.Level = 1; // Muc do 1 la cong viec khan cap
                else
                    not.Level = 0; // Muc do 0 la cong viec binh thuong

                not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;
                notis.Add(not);
            }
            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        
        public bool SendMessageBinhLuanWork(Work word, int idUser, string content)
        {
            string desc = Helper.GetText(content);

            if (desc.Length > 120)
                desc = Helper.SpitText(desc, 120);

            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = word.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Work", word.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(word.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Work";
                    not.UserID = temp.UserID;
                    not.Link = Link.WorkDetail(idWork);
                    not.Description = user.Fullname + ": " + desc;

                    not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && word.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Work";
                not.UserID = nguoitao.ID;
                not.Link = Link.WorkDetail(idWork);
                not.Description = user.Fullname + ": " + desc;

                not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }

        public bool SendMessageDanhGiaWork(Work word, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = word.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Work", word.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(word.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Work";
                    not.UserID = temp.UserID;
                    not.Link = Link.WorkDetail(idWork);
                    not.Description = user.Fullname + " đã đánh giá công việc này !";

                    not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && word.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Work";
                not.UserID = nguoitao.ID;
                not.Link = Link.WorkDetail(idWork);
                not.Description = user.Fullname + " đã đánh giá công việc này !";

                not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + word.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        #endregion
        #region Send thong bao ngay nghi
        public bool SendMessageStatusVacationTime(VacationTime word, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idVacationTime = word.ID;            
            List<Message> notis = new List<Message>();
            
            User nguoitao = busnd.LayTheoID(Convert.ToInt32(word.UserID));
            User hrd = new User_Permission().LayNguoiDungTheoQuyen("SendVacation");            
            User manager = new User_Permission().LayNguoiDungTheoQuyen("ConfirmVacation");
            List<User> ndincv = new List<User>();
            //ndincv.Add(manager);
            //ndincv.Add(hrd);
            string tieude = "Đơn xin nghỉ phép";
            string mota = "";
            string link = Link.VacationDetail(idVacationTime);
            List<VacationTime> vacations = new VacationTime().LayTatCa();
            //new Message().XoaTheoModule("VacationTime");
            switch (word.Status)
            {
                case 1: // Gởi đơn tới phòng nhân sự thì cần thông báo cho phòng nhân sự.
                    int countns = vacations.Where(b => b.Status != null && b.Status == 1).Count();
                    mota = String.Format("Có ({0}) đơn nghỉ phép đã gởi Phòng nhân sự !", countns);
                    link = Link.Vacations() + "?status=1";
                    if (hrd != null && countns > 0)
                        ndincv.Add(hrd);
                    break;
                case 2: // Gởi đơn tới ban giám đốc thì cần thông báo cho ban giám đốc.
                    int countgd = vacations.Where(b => b.Status != null && b.Status == 2).Count();
                    mota = String.Format("Có ({0}) đơn nghỉ phép chờ phê duyệt !", countgd);
                    link = Link.Vacations() + "?status=2";
                    if (manager != null && countgd > 0)
                        ndincv.Add(manager);
                    break;
                case 3: // BGĐ đã phê duyệt thì thông báo lại cho PNS và nhân viên.
                    mota = user.Fullname + " đã phê duyệt đơn xin nghỉ phép này !";
                    if (nguoitao != null)
                        ndincv.Add(nguoitao);
                    if (hrd != null)
                        ndincv.Add(hrd);
                    break;
                case -1: // Chờ cập nhật lại thì thông báo lại cho nhân viên
                    mota = user.Fullname + " đã trả về đơn xin nghỉ phép này !";
                    if (nguoitao != null)
                        ndincv.Add(nguoitao);
                    break;
                case -2:  // BGĐ không duyệt thì thông báo lại cho PNS và nhân viên
                    mota = user.Fullname + " không phê duyệt đơn xin nghỉ phép này !";
                    if (hrd != null)
                        ndincv.Add(hrd);
                    if (nguoitao != null)
                        ndincv.Add(nguoitao);
                    break;
                
                default: break;
            }           

            foreach (User temp in ndincv)                            
                //if (temp.ID != idUser) // Neu khong phai la nguoi dung hien tai
            {
                Message not = new Message();
                not.ObjectID = idVacationTime;
                not.ModuleID = "VacationTime";
                not.UserID = temp.ID;
                not.Link = link;
                not.Description = mota;
                not.Name = "<i class=\"fa fa-calendar-times-o\" aria-hidden=\"true\"></i> " + tieude;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;
                notis.Add(not);
            }

            if (notis.Count > 0)
            {
                (new Message()).ThemNhieu(notis);
                return true;
            }
            return false;
        }
        #endregion
        #region Send thong bao lich lam viec
        // Sau này ko cần thông báo cho giám đốc nữa. để cho phòng nhân sự tự duyệt
        public bool SendMessageUpdateWorkSchedule(WorkSchedule word, int idUser, string content)
        {
            string desc = Helper.GetText(content);
            if (desc.Length > 120)
                desc = Helper.SpitText(desc, 120);
                        
            string link = Link.WorkScheduleDetails(Convert.ToInt32(word.ID)) ;
            User nguoitao = new User().LayTheoID(Convert.ToInt32(word.MainResponsibleID));
            User hrd = new User_Permission().LayNguoiDungTheoQuyen("SendWorkSchedule");
            User manager = new User_Permission().LayNguoiDungTheoQuyen("ConfirmWorkSchedule");
            string name = "Lịch làm việc - " + Convert.ToDateTime(word.EffectiveDate).ToString("dd/MM/yyyy");
            if (nguoitao != null)
                name += " - " + nguoitao.Fullname;

            List<User> ndincv = new List<User>();
            //ndincv.Add(nguoitao);
            if (hrd != null)
                ndincv.Add(hrd);
            if (manager != null)
                ndincv.Add(manager);

            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = word.ID;
            //List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Work", word.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;

            foreach (User temp in ndincv)
            {
                if (temp.ID == nguoitao.ID)
                    kiemtra = false;
                if (temp.ID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "WorkSchedule";
                    not.UserID = temp.ID;
                    not.Link = link;
                    not.Description = user.Fullname + " - " + desc;

                    not.Name = "<i class=\"fa fa-comments\" aria-hidden=\"true\"></i> " + name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && word.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "WorkSchedule";
                not.UserID = nguoitao.ID;
                not.Link = link;
                not.Description = user.Fullname + " - " + desc;

                not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        public bool SendMessageBinhLuanWorkScheduleDetail(WorkScheduleDetail word, int idUser, string content)
        {
            string desc = Helper.GetText(content);
            if (desc.Length > 120)
                desc = Helper.SpitText(desc, 120);
            BusinessCard card = new BusinessCard().LayTheoID(Convert.ToInt32(word.CardID));
            string name = "Lịch làm việc - " + Convert.ToDateTime(word.EffectiveDate).ToString("dd/MM/yyyy");
            if (card != null)
                name += " - " + card.FullName;
            string link = Link.WorkScheduleDetails(Convert.ToInt32(word.ScheduleID)) + "#" + word.ID;
            User nguoitao = new User().LayTheoID(Convert.ToInt32(word.MainResponsibleID));
            User hrd = new User_Permission().LayNguoiDungTheoQuyen("SendWorkSchedule");
            User manager = new User_Permission().LayNguoiDungTheoQuyen("ConfirmWorkSchedule");

            List<User> ndincv = new List<User>();
            ndincv.Add(nguoitao);
            if (hrd != null)
                ndincv.Add(hrd);
            if (manager != null)
                ndincv.Add(manager);

            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = word.ID;
            //List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Work", word.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;

            foreach (User temp in ndincv)
            {
                if (temp.ID == nguoitao.ID)
                    kiemtra = false;
                if (temp.ID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "WorkScheduleDetail";
                    not.UserID = temp.ID;
                    not.Link = link;
                    not.Description = user.Fullname + ": " + desc;

                    not.Name = "<i class=\"fa fa-comments\" aria-hidden=\"true\"></i> " + name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && word.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "WorkScheduleDetail";
                not.UserID = nguoitao.ID;
                not.Link = link;
                not.Description = user.Fullname + ": " + desc;

                not.Name = "<i class=\"fa fa-tasks\" aria-hidden=\"true\"></i> " + name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }

        public bool SendMessageDanhGiaWorkScheduleDetail(WorkScheduleDetail word, int idUser)
        {
            return SendMessageBinhLuanWorkScheduleDetail(word, idUser, "Đã đánh giá & chỉ đạo 1 công việc !");
        }
        #endregion
        #region Send thong bao du an
        public bool SendMessageProject(Project duan, int idUser, string action)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idProject = duan.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Project", duan.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(duan.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idProject;
                    not.ModuleID = "Project";
                    not.UserID = temp.UserID;
                    not.Link = Link.ProjectDetail(idProject);
                    if (action == "Add")
                        not.Description = user.Fullname + " đã mời bạn theo dõi dự án này !";
                    if (action == "Edit")
                        not.Description = user.Fullname + " đã cập nhật dự án này !";
                    if (action == "Del")
                        not.Description = user.Fullname + " đã xóa dự án này !";
                    if (action == "End")
                        not.Description = user.Fullname + " đã kết thúc dự án này !";
                    if (action == "Rest")
                        not.Description = user.Fullname + " đã mở lại dự án này !";
                    not.Level = 0;
                    not.Name = "<i class=\"fa fa-clipboard\" aria-hidden=\"true\"></i> " + duan.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && duan.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idProject;
                not.ModuleID = "Project";
                not.UserID = nguoitao.ID;
                not.Link = Link.ProjectDetail(idProject);
                if (action == "Add")
                    not.Description = user.Fullname + " đã mời bạn theo dõi dự án này !";
                if (action == "Edit")
                    not.Description = user.Fullname + " đã cập nhật dự án này !";
                if (action == "Del")
                    not.Description = user.Fullname + " đã xóa dự án này !";
                if (action == "End")
                    not.Description = user.Fullname + " đã kết thúc dự án này !";
                if (action == "Rest")
                    not.Description = user.Fullname + " đã mở lại dự án này !";
                not.Level = 0;
                not.Name = "<i class=\"fa fa-clipboard\" aria-hidden=\"true\"></i> " + duan.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        public bool SendMessageBinhLuanProject(Project duan, int idUser, string content)
        {
            string desc = Helper.GetText(content);

            if (desc.Length > 120)
                desc = Helper.SpitText(desc, 120);
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idProject = duan.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Project", duan.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(duan.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idProject;
                    not.ModuleID = "Project";
                    not.UserID = temp.UserID;
                    not.Link = Link.ProjectDetail(idProject);
                    not.Description = user.Fullname + ": " + desc;

                    not.Name = "<i class=\"fa fa-clipboard\" aria-hidden=\"true\"></i> " + duan.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && duan.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idProject;
                not.ModuleID = "Project";
                not.UserID = nguoitao.ID;
                not.Link = Link.ProjectDetail(idProject);
                not.Description = user.Fullname + ": " + desc;

                not.Name = "<i class=\"fa fa-clipboard\" aria-hidden=\"true\"></i> " + duan.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        #endregion
        #region Send thong bao trao doi
        public bool SendMessageThemTraoDoi(Discussion traodoi, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = traodoi.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Discussion", traodoi.ID);
            List<Message> notis = new List<Message>();

            User nguoitao = busnd.LayThongTin(traodoi.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Discussion";
                    not.UserID = temp.UserID;
                    not.Link = Link.DiscussionDetail(idWork);
                    not.Description = user.Fullname + " đã mời bạn tham gia nhóm thảo luận này";

                    not.Name = "<i class=\"fa fa-comments\" aria-hidden=\"true\"></i> " + traodoi.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        public bool SendMessageXoaTraoDoi(Discussion traodoi, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = traodoi.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Discussion", traodoi.ID);
            List<Message> notis = new List<Message>();

            User nguoitao = busnd.LayThongTin(traodoi.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Discussion";
                    not.UserID = temp.UserID;
                    not.Link = Link.DiscussionDetail(idWork);
                    not.Description = user.Fullname + " đã xóa nhóm thảo luận này";
                    not.Name = "<i class=\"fa fa-comments\" aria-hidden=\"true\"></i> " + traodoi.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        public bool SendMessageBinhLuanTraoDoi(Discussion traodoi, int idUser, string content)
        {
            string desc = Helper.GetText(content);

            if (desc.Length > 120)
                desc = Helper.SpitText(desc, 120);
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = traodoi.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Discussion", traodoi.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(traodoi.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Discussion";
                    not.UserID = temp.UserID;
                    not.Link = Link.DiscussionDetail(idWork);
                    not.Description = user.Fullname + ": " + desc;

                    not.Name = "<i class=\"fa fa-comments\" aria-hidden=\"true\"></i> " + traodoi.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && traodoi.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Discussion";
                not.UserID = nguoitao.ID;
                not.Link = Link.WorkDetail(idWork);
                not.Description = user.Fullname + ": " + desc;

                not.Name = "<i class=\"fa fa-comments\" aria-hidden=\"true\"></i> " + traodoi.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        #endregion
        #region Send tin nhan thong bao
        public bool SendMessageStatusNotification(Notification gmh, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = gmh.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Notification", gmh.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(gmh.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Notification";
                    not.UserID = temp.UserID;
                    not.Link = Link.NotificationDetail(idWork);

                    if (gmh.Status == 0)
                    {
                        not.Description = user.Fullname + " đã thu hồi thông báo này !";
                    }
                    if (gmh.Status == 1)
                        not.Description = user.Fullname + " đã gởi thông báo này cho bạn !";
                    if (gmh.Status == 2)
                        not.Description = user.Fullname + " đã kết thúc thông báo này !";

                    if (gmh.IsInstant == true)
                        not.Level = 1; // Muc do 1 la cong viec khan cap
                    else
                        not.Level = 0; // Muc do 0 la cong viec binh thuong

                    not.Name = "<i class=\"fa fa-bell\" aria-hidden=\"true\"></i> " + gmh.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && gmh.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Notification";
                not.UserID = nguoitao.ID;
                not.Link = Link.NotificationDetail(idWork);

                if (gmh.Status == 0)
                    not.Description = user.Fullname + " đã thu hồi thông báo này !";
                if (gmh.Status == 1)
                    not.Description = user.Fullname + " đã phát hành thông báo này !";
                if (gmh.Status == 2)
                    not.Description = user.Fullname + " đã kết thúc thông báo này !";
                if (gmh.IsInstant == true)
                    not.Level = 1; // Muc do 1 la cong viec khan cap
                else
                    not.Level = 0; // Muc do 0 la cong viec binh thuong
                not.Name = "<i class=\"fa fa-bell\" aria-hidden=\"true\"></i> " + gmh.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }
            if (gmh.Status == 0)
                new Message().XoaNhieu(new Message().LayTheoDoiTuong("Notification", gmh.ID));

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        #endregion
        #region Send thong bao giay moi hop
        public bool SendMessageStatusMeetingInvitation(MeetingInvitation gmh, int idUser)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = gmh.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Meeting", gmh.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(gmh.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Meeting";
                    not.UserID = temp.UserID;
                    not.Link = Link.MeetingDetail(idWork);

                    if (gmh.Status == 0)
                    {
                        not.Description = user.Fullname + " đã thu hồi giấy mời họp này !";
                    }
                    if (gmh.Status == 1)
                        not.Description = user.Fullname + " đã gởi giấy mời họp này cho bạn !";
                    if (gmh.Status == 2)
                        not.Description = user.Fullname + " đã kết thúc giấy mời họp này !";

                    if (gmh.IsInstant == true)
                        not.Level = 1; // Muc do 1 la cong viec khan cap
                    else
                        not.Level = 0; // Muc do 0 la cong viec binh thuong

                    not.Name = "<i class=\"fa fa-users\" aria-hidden=\"true\"></i> " + gmh.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && gmh.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Meeting";
                not.UserID = nguoitao.ID;
                not.Link = Link.MeetingDetail(idWork);

                if (gmh.Status == 0)
                    not.Description = user.Fullname + " đã thu hồi giấy mời họp này !";
                if (gmh.Status == 1)
                    not.Description = user.Fullname + " đã phát hành giấy mời họp này !";
                if (gmh.Status == 2)
                    not.Description = user.Fullname + " đã kết thúc giấy mời họp này !";
                if (gmh.IsInstant == true)
                    not.Level = 1; // Muc do 1 la cong viec khan cap
                else
                    not.Level = 0; // Muc do 0 la cong viec binh thuong
                not.Name = "<i class=\"fa fa-users\" aria-hidden=\"true\"></i> " + gmh.Name;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }
            if (gmh.Status == 0)
                new Message().XoaNhieu(new Message().LayTheoDoiTuong("Meeting", gmh.ID));

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        #endregion
        #region Van Ban
        public bool SendMessageStatusText(Text vanban, int idUser, string action)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = vanban.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Text", vanban.ID);
            List<Message> notis = new List<Message>();
            bool kiemtra = true;
            User nguoitao = busnd.LayThongTin(vanban.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID == nguoitao.ID)
                    kiemtra = false;
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Text";
                    not.UserID = temp.UserID;
                    if (vanban.GroupID == 1)
                        not.Link = Link.TextInDetail(idWork);
                    if (vanban.GroupID == 2)
                        not.Link = Link.TextOutDetail(idWork);
                    if (vanban.GroupID == 3)
                        not.Link = Link.TextInternalDetail(idWork);
                    not.Level = 0;
                    if (action == "Add")
                        not.Description = user.Fullname + " đã chia sẻ văn bản này với bạn !";
                    if (action == "Edit")
                        not.Description = user.Fullname + " đã cập nhật văn bản này !";
                    if (action == "Del")
                        not.Description = user.Fullname + " đã xóa văn bản này !";
                    not.Name = "<i class=\"fa fa-file-word-o\" aria-hidden=\"true\"></i> " + vanban.Description;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (kiemtra && vanban.CreateBy != user.Username)
            {
                Message not = new Message();
                not.ObjectID = idWork;
                not.ModuleID = "Text";
                not.UserID = nguoitao.ID;
                if (vanban.GroupID == 1)
                    not.Link = Link.TextInDetail(idWork);
                if (vanban.GroupID == 2)
                    not.Link = Link.TextOutDetail(idWork);
                if (vanban.GroupID == 3)
                    not.Link = Link.TextInternalDetail(idWork);
                not.Level = 0;
                if (action == "Add")
                    not.Description = user.Fullname + " đã thêm mới 1 văn bản !";
                if (action == "Edit")
                    not.Description = user.Fullname + " đã cập nhật văn bản này !";
                if (action == "Del")
                    not.Description = user.Fullname + " đã xóa văn bản này !";
                not.Name = "<i class=\"fa fa-file-word-o\" aria-hidden=\"true\"></i> " + vanban.Description;
                not.Status = false;
                not.CreateBy = user.Username;
                not.CreateDate = DateTime.Now;

                notis.Add(not);
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        #endregion
        #region Da Phuong Tien
        public bool SendMessageMultiMedia(MultiMedia gmh, int idUser, string idModule, string action)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = gmh.ID;
            List<User> ndincv = busnd.LayThanhVien();
            List<Message> notis = new List<Message>();
            string linkdetail = "";
            string doituong = "đối tượng";
            string fontas = "";
            switch (idModule)
            {
                //case "Notice":
                //    doituong = "thông báo nội bộ";
                //    fontas = "fa-bullhorn";
                //    linkdetail = Link.Notices();
                //    break;
                case "Document":
                    doituong = "thông tin nội bộ";
                    fontas = "fa-file-text";
                    linkdetail = Link.DocumentDetail(gmh.ID);
                    break;
                case "Photo":
                    doituong = "album ảnh";
                    fontas = "fa-file-image-o";
                    linkdetail = Link.PhotoDetail(gmh.ID);
                    break;
                case "Video":
                    doituong = "video";
                    fontas = "fa-film";
                    linkdetail = Link.VideoDetail(gmh.ID);
                    break;
            }

            User nguoitao = busnd.LayThongTin(gmh.CreateBy);
            foreach (User temp in ndincv)
            {
                if (temp.ID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = idModule;
                    not.UserID = temp.ID;
                    not.Link = linkdetail;
                    if (action == "Add")
                        not.Description = user.Fullname + " đã thêm mới 1 " + doituong + " !";
                    if (action == "Edit")
                        not.Description = user.Fullname + " đã cập nhật " + doituong + " này !";
                    if (action == "Del")
                        not.Description = user.Fullname + " đã xóa " + doituong + " này !";
                    not.Level = 0; // Muc do 0 la cong viec binh thuong
                    not.Name = "<i class=\"fa " + fontas + "\" aria-hidden=\"true\"></i> " + gmh.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        #endregion
        #region Send tin nhan Ca nhan
        public bool SendMessageHoSoCaNhan(MultiMedia gmh, int idUser, string action)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = gmh.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("PDocument", gmh.ID);
            List<Message> notis = new List<Message>();

            User nguoitao = busnd.LayThongTin(gmh.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "PDocument";
                    not.UserID = temp.UserID;
                    not.Link = Link.PDocumentDetail(idWork);

                    if (action == "Add")
                        not.Description = user.Fullname + " đã chia sẻ hồ sơ này với bạn !";
                    if (action == "Edit")
                        not.Description = user.Fullname + " đã cập nhật hồ sơ này !";
                    if (action == "Del")
                        not.Description = user.Fullname + " đã xóa hồ sơ này !";
                    not.Level = 0; // Muc do 0 la cong viec binh thuong
                    not.Name = "<i class=\"fa fa-share-alt\" aria-hidden=\"true\"></i> " + gmh.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        public bool SendMessageCalendarLamViec(CalendarWork gmh, int idUser, string action)
        {
            User busnd = new User();
            User user = busnd.LayTheoID(idUser);
            int idWork = gmh.ID;
            List<UserInObject> ndincv = (new UserInObject()).LayTheoDoiTuong("Calendar", gmh.ID);
            List<Message> notis = new List<Message>();

            User nguoitao = busnd.LayThongTin(gmh.CreateBy);
            foreach (UserInObject temp in ndincv)
            {
                if (temp.UserID != idUser) // Neu khong phai la nguoi dung hien tai
                {
                    Message not = new Message();
                    not.ObjectID = idWork;
                    not.ModuleID = "Calendar";
                    not.UserID = temp.UserID;
                    not.Link = Link.CalendarDetail(idWork);

                    if (action == "Add")
                        not.Description = user.Fullname + " đã chia sẻ lịch làm việc này với bạn !";
                    if (action == "Edit")
                        not.Description = user.Fullname + " đã cập nhật lịch làm việc !";
                    if (action == "Del")
                        not.Description = user.Fullname + " đã xóa lịch làm việc này !";
                    not.Level = 0; // Muc do 0 la cong viec binh thuong
                    not.Name = "<i class=\"fa fa-calendar-check-o\" aria-hidden=\"true\"></i> " + gmh.Name;
                    not.Status = false;
                    not.CreateBy = user.Username;
                    not.CreateDate = DateTime.Now;
                    notis.Add(not);
                }
            }

            if (notis.Count > 0)
                return (new Message()).ThemNhieu(notis);
            return true;
        }
        #endregion

        public string LayNameUser(string username)
        {
            User user = (new User()).LayThongTin(username);
            if (user != null)
                return user.Fullname;
            else return username;
        }
    }
}
