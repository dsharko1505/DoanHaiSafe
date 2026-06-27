using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.ClassDB;

namespace SystemControl.Class
{
    public class Permission
    {
        DataClassesDataContext context = new DataClassesDataContext();
        public String ID { get; set; }
        public String Ten { get; set; }
        public String IDModule { get; set; }
        public String MoTa { get; set; }

        public string LayTenModule(string id)
        {
            switch (id)
            {
                case "Notification":
                    return "Thông báo";
                case "Text":
                    return "Sổ tay an toàn";
                case "ReceiptPayment":
                    return "Phiếu thu chi";
                case "Meeting":
                    return "Giấy mời họp";
                case "Internal":
                    return "Cổng thông tin";
                case "Work":
                    return "Công việc";
                case "Service":
                    return "Dịch vụ";
                case "VacationTime":
                    return "Đơn nghỉ phép";
                case "WorkSchedule":
                    return "Lịch làm việc";
                case "Estate":
                    return "Quản lý tài sản";
                case "User":
                    return "Người dùng";
                case "System":
                    return "Hệ thống";
            }
            return "";
        }
        public Permission GetEditProject()
        {
            Permission EditProject = new Permission();
            EditProject.ID = "EditProject";
            EditProject.Ten = "Quản lý dự án";
            EditProject.IDModule = "Work";
            EditProject.MoTa = "Cho phép thêm, xóa, sửa dự án. Và có quyền thêm, xóa, sửa tất cả công việc trong hệ thống!";
            return EditProject;
        }
        public Permission GetEditFullWork()
        {
            Permission EditWork = new Permission();
            EditWork.ID = "EditFullWork";
            EditWork.Ten = "Quản lý tất cả công việc";
            EditWork.IDModule = "Work";
            EditWork.MoTa = "Cho phép thêm, xóa, sửa công việc đã tạo. Giao việc cho tất cả thành viên thay mặt ban giám đốc.";
            return EditWork;
        }
        public Permission GetEditWork()
        {
            Permission EditWork = new Permission();
            EditWork.ID = "EditWork";
            EditWork.Ten = "Quản lý công việc trong nhóm";
            EditWork.IDModule = "Work";
            EditWork.MoTa = "Cho phép thêm, xóa, sửa công việc đã tạo. Giao việc cho nhân sự trong nhóm của mình.";
            return EditWork;
        }
        
        public Permission GetEditUser()
        {
            Permission EditUser = new Permission();
            EditUser.ID = "EditUser";
            EditUser.Ten = "Quản lý người dùng";
            EditUser.IDModule = "User";
            EditUser.MoTa = "Cho phép thêm, xóa, sửa người dùng.";
            return EditUser;
        }
        public Permission GetEditUserGroup()
        {
            Permission EditUserGroup = new Permission();
            EditUserGroup.ID = "EditUserGroup";
            EditUserGroup.Ten = "Quản lý nhóm người dùng";
            EditUserGroup.IDModule = "User";
            EditUserGroup.MoTa = "Cho phép thêm, xóa, sửa nhóm người dùng của hệ thống.";
            return EditUserGroup;
        }
        public Permission GetEditUserPermission()
        {
            Permission EditUserPermission = new Permission();
            EditUserPermission.ID = "EditUserPermission";
            EditUserPermission.IDModule = "User";
            EditUserPermission.Ten = "Phân quyền người dùng";
            EditUserPermission.MoTa = "Cho phép phân quyền người dùng.";            
            return EditUserPermission;
        }
        public Permission GetEditInternal()
        {
            #region Quyen Noi Bo            
            Permission EditFolInternal = new Permission();
            EditFolInternal.ID = "EditInternal";
            EditFolInternal.Ten = "Quản lý cổng thông tin";
            EditFolInternal.IDModule = "Internal";
            EditFolInternal.MoTa = "Cho phép thêm, xóa, sửa cổng thông tin.";
            return EditFolInternal;
            #endregion
        }
        public Permission GetEditFolInternal()
        {
            #region Quyen Noi Bo           
            Permission EditFolInternal = new Permission();
            EditFolInternal.ID = "EditFolInternal";
            EditFolInternal.Ten = "Quản lý thư mục cổng thông tin";
            EditFolInternal.IDModule = "Internal";
            EditFolInternal.MoTa = "Cho phép thêm, xóa, sửa thư mục cổng thông tin.";
            return EditFolInternal;
            #endregion
        }
        public Permission GetEditService()
        {
            Permission EditWork = new Permission();
            EditWork.ID = "EditService";
            EditWork.Ten = "Quản lý DV cho thuê/được thuê";
            EditWork.IDModule = "Service";
            EditWork.MoTa = "Cho phép thêm, xóa, sửa dịch vụ/khách hàng.";
            return EditWork;
        }
        
        public Permission GetSystem ()
        {
            Permission System = new Permission();
            System.ID = "System";
            System.Ten = "Quyền hệ thống";
            System.IDModule = "System";
            System.MoTa = "Cho phép xem nhật ký và cài đặt hệ thống.";
            return System;
        }
        public List<Permission> LayTatCa()
        {
            List<Permission> result = new List<Permission>();
            #region Quyen cong viec
            result.Add(GetEditProject());
            result.Add(GetEditWork());
            result.Add(GetEditFullWork());
            #endregion
            #region Quyen Thong Bao
            /*
            
            Permission EditCatNotification = new Permission();
            EditCatNotification.ID = "EditCatNotification";
            EditCatNotification.Ten = "Quản lý thể loại thông báo";
            EditCatNotification.IDModule = "Notification";
            EditCatNotification.MoTa = "Cho phép thêm, xóa, sửa thể loại thông báo.";
            result.Add(EditCatNotification);
            Permission EditNotification = new Permission();
            EditNotification.ID = "EditNotification";
            EditNotification.Ten = "Quản lý thông báo";
            EditNotification.IDModule = "Notification";
            EditNotification.MoTa = "Cho phép thêm, xóa, sửa thông báo của hệ thống.";
            result.Add(EditNotification);
            #endregion
            #region Quyen GiayMoiHop
            Permission EditCatMeeting = new Permission();
            EditCatMeeting.ID = "EditCatMeeting";
            EditCatMeeting.Ten = "Quản lý thể loại giấy mời họp";
            EditCatMeeting.IDModule = "Meeting";
            EditCatMeeting.MoTa = "Cho phép thêm, xóa, sửa thể loại giấy mời họp.";
            result.Add(EditCatMeeting);
            Permission EditLeader = new Permission();
            EditLeader.ID = "EditLeader";
            EditLeader.Ten = "Quản lý lãnh đạo";
            EditLeader.IDModule = "Meeting";
            EditLeader.MoTa = "Cho phép thêm, xóa, sửa lãnh đạo ký giấy mời họp.";
            result.Add(EditLeader);
            Permission EditMeeting = new Permission();
            EditMeeting.ID = "EditMeeting";
            EditMeeting.Ten = "Quản lý giấy mời họp";
            EditMeeting.IDModule = "Meeting";
            EditMeeting.MoTa = "Cho phép thêm, xóa, sửa giấy mời họp của hệ thống.";
            result.Add(EditMeeting);
            #endregion
            

            #region Phieu thu chi
            Permission SignerPayment = new Permission();
            SignerPayment.ID = "SignerPayment";
            SignerPayment.Ten = "Ký (xác nhận) phiếu chi";
            SignerPayment.IDModule = "ReceiptPayment";
            SignerPayment.MoTa = "Được quyền ký chi. Không có quyền duyệt (kết thúc) phiếu chi.";
            result.Add(SignerPayment);
            Permission ApprovedPayment = new Permission();
            ApprovedPayment.ID = "ApprovedPayment";
            ApprovedPayment.Ten = "Duyệt (kết thúc) phiếu chi";
            ApprovedPayment.IDModule = "ReceiptPayment";
            ApprovedPayment.MoTa = "Được quyền ký và duyệt (kết thúc) phiếu chi. Không có quyền chỉnh sửa phiếu chi.";
            result.Add(ApprovedPayment);
            Permission EditReceipt = new Permission();
            EditReceipt.ID = "EditReceipt";
            EditReceipt.Ten = "Lập và quản lý phiếu thu";
            EditReceipt.IDModule = "ReceiptPayment";
            EditReceipt.MoTa = "Cho phép thêm, xóa, sửa phiếu thu.";
            result.Add(EditReceipt);
            */
            #endregion
            #region Van Ban
            Permission EditText = new Permission();
            EditText.ID = "EditText";
            EditText.Ten = "Nhập Sổ tay an toàn";
            EditText.IDModule = "Text";
            EditText.MoTa = "Cho phép thêm, xóa, sửa các Sổ tay an toàn mà họ đã nhập.";
            result.Add(EditText);
            Permission EditTextFull = new Permission();
            EditTextFull.ID = "EditTextFull";
            EditTextFull.Ten = "Quản lý Sổ tay an toàn";
            EditTextFull.IDModule = "Text";
            EditTextFull.MoTa = "Cho phép thêm, xóa, sửa Sổ tay an toàn của hệ thống.";
            result.Add(EditTextFull);
            Permission EditCatText = new Permission();
            EditCatText.ID = "EditCatText";
            EditCatText.Ten = "Nhập thể loại tài liệu";
            EditCatText.IDModule = "Text";
            EditCatText.MoTa = "Cho phép thêm, xóa, sửa thể loại tài liệu của hệ thống.";
            result.Add(EditCatText);
            Permission EditFolderText = new Permission();
            EditFolderText.ID = "EditGroupText";
            EditFolderText.Ten = "Nhập nhóm tài liệu";
            EditFolderText.IDModule = "Text";
            EditFolderText.MoTa = "Cho phép thêm, xóa, sửa nhóm tài liệu của hệ thống.";
            result.Add(EditFolderText);
            Permission EditSourceText = new Permission();
            EditSourceText.ID = "EditSourceText";
            EditSourceText.Ten = "Nhập nguồn Sổ tay an toàn";
            EditSourceText.IDModule = "Text";
            EditSourceText.MoTa = "Cho phép thêm, xóa, sửa nguồn Sổ tay an toàn của hệ thống.";
            result.Add(EditSourceText);
            #endregion            
            Permission EstateManager = new Permission();
            EstateManager.ID = "EstateManager";
            EstateManager.Ten = "Quản lý tài sản trong đơn vị";
            EstateManager.IDModule = "Estate";
            EstateManager.MoTa = "Cho phép thêm, xóa, sửa các tài sản trong đơn vị.";
            result.Add(EstateManager);
            result.Add(GetEditInternal());
            result.Add(GetEditFolInternal());            
            #region Quyen nguoi dung            
            result.Add(GetEditUserGroup());
            result.Add(GetEditUser());
            result.Add(GetEditUserPermission());
            result.Add(GetSystem());
            #endregion
            result.Add(GetEditService());
            Permission SendVacation = new Permission();
            SendVacation.ID = "SendVacation";
            SendVacation.Ten = "Phòng nhân sự";
            SendVacation.IDModule = "VacationTime";
            SendVacation.MoTa = "Nhận đơn xin nghỉ phép và gởi Ban giám đốc";
            result.Add(SendVacation);
            Permission ConfirmVacation = new Permission();
            ConfirmVacation.ID = "ConfirmVacation";
            ConfirmVacation.Ten = "Giám đốc nhân sự";
            ConfirmVacation.IDModule = "VacationTime";
            ConfirmVacation.MoTa = "Tiếp nhận và phê duyệt đơn xin nghỉ phép";      
            result.Add(ConfirmVacation);
            Permission SendWorkSchedule = new Permission();
            SendWorkSchedule.ID = "SendWorkSchedule";
            SendWorkSchedule.Ten = "Phòng nhân sự";
            SendWorkSchedule.IDModule = "WorkSchedule";
            SendWorkSchedule.MoTa = "Duyệt lịch làm việc cấp phòng nhân sự";
            result.Add(SendWorkSchedule);
            Permission ConfirmWorkSchedule = new Permission();
            ConfirmWorkSchedule.ID = "ConfirmWorkSchedule";
            ConfirmWorkSchedule.Ten = "Ban giám đốc";
            ConfirmWorkSchedule.IDModule = "WorkSchedule";
            ConfirmWorkSchedule.MoTa = "Duyệt lịch làm việc cấp ban giám đốc";
            result.Add(ConfirmWorkSchedule);
            Permission AddCustomerCard = new Permission();
            AddCustomerCard.ID = "AddCustomerCard";
            AddCustomerCard.Ten = "Tạo hồ sơ khách hàng";
            AddCustomerCard.IDModule = "WorkSchedule";
            AddCustomerCard.MoTa = "Cho phép tạo hồ sơ khách hàng. Không có quyền xóa, chỉnh sửa hồ sơ."; 
            // Chỉ có giám đốc, phòng nhân sự và người phụ trách mới được sửa, xóa.
            result.Add(AddCustomerCard);
            return result;
        }
        public string LayTenQuyen(string idquyen)
        {
            List<Permission> listquyen = LayTatCa();
            foreach (Permission quyen in listquyen)
            {
                if (quyen.ID == idquyen)
                    return quyen.Ten;
            }
            return "";
        }
        public int DemTheoNguoiDung(int idNguoiDung)
        {
            User tk = new User().LayTheoID(idNguoiDung);
            if (tk.TypeID == "GD" || tk.TypeID == "PGD")
                return LayTatCa().Count - 1;
            int a = LayTheoNguoiDung(idNguoiDung).Count();
            return a;
        }
        
        public List<Permission> LayTheoNguoiDung(int idUser)
        {
            User user = new User().LayTheoID(idUser);
            List<Permission> result = new List<Permission>();
            
            if (user.TypeID == null || user.TypeID == "Admin")
            {
                result.Add(GetEditUser());
                result.Add(GetEditUserGroup());
                result.Add(GetEditUserPermission());
                result.Add(GetSystem());
            }   
            //else if(user.TypeID == "GD" || user.TypeID == "PGD")
            //    result.AddRange(LayTatCa().Where(b => b.ID != "EditFullWork"));
            else
            {
                List<User_Permission> dsQuyen = new User_Permission().LayTheoNguoiDung(idUser);
                foreach(var item in dsQuyen)                
                    result.AddRange(new Permission().LayTatCa().Where(b => b.ID == item.PermissionID).ToList()) ;                               
            }
            return result;
        }

        public bool KiemTraQuyenHan(int idNguoiDung, string idQuyenHan)
        {
            int count = LayTheoNguoiDung(idNguoiDung).Where(b => b.ID == idQuyenHan).Count();

            if (count > 0)
                return true;
            return false;
        }
        public bool KiemTraNhieuQuyen(int idNguoiDung, string listQuyenHan)
        {
            User user = new User().LayTheoID(idNguoiDung);
            //if (user.TypeID == "GD" || user.TypeID == "PGD")
            //    return true;
            if (listQuyenHan != "")
            {
                string[] quyenhan = listQuyenHan.Split(',');
                if (quyenhan.Count() > 0)
                    for (int i = 0; i < quyenhan.Count(); i++)
                    {
                        if (quyenhan[i].Trim() != "" && KiemTraQuyenHan(idNguoiDung, quyenhan[i]))
                            return true;
                    }
                else
                    return KiemTraQuyenHan(idNguoiDung, listQuyenHan);
                return false;
            }
            else return false;
        }
    }


}
