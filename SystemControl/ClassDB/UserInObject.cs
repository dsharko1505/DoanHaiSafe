using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class UserInObject
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Sua(UserInObject nguoidung)
        {
            UserInObject user = context.UserInObjects.FirstOrDefault(b => b.ObjectID == nguoidung.ObjectID && b.UserID == nguoidung.UserID && b.ModuleID == nguoidung.ModuleID);
            if (user != null)
            {                
                user.Role = nguoidung.Role;
                user.Views = nguoidung.Views;
                user.CreateBy = nguoidung.CreateBy;
                user.CreateDate = nguoidung.CreateDate;
                context.SubmitChanges();
                return true;
            }
            else
                return false;
        }
        public bool CongLuotXem(int iduser, string idModule, int idwork)
        {
            UserInObject user = context.UserInObjects.FirstOrDefault(b => b.ModuleID == idModule && b.ObjectID == idwork && b.UserID == iduser);
            if (user != null)
            {
                if (user.Views == null)
                    user.Views = 1;
                else
                    user.Views++;
            }
            else
            {
                user = new UserInObject
                {
                    UserID = iduser,
                    ModuleID = idModule,
                    ObjectID = idwork,
                    Views = 1,
                    Role = 0,
                    //CreateBy = iduser,
                    CreateDate = DateTime.Now
                };
                context.UserInObjects.InsertOnSubmit(user);
            }
            try
            {
                context.SubmitChanges();
                return true;
            }
            catch { return false; }
        }
        public bool RefreshLuotXem(string idModule, int idwork)
        {
            var users = (from b in context.UserInObjects
                         where b.ModuleID == idModule && b.ObjectID == idwork
                         select b).ToList();
            foreach (UserInObject user in users)
                user.Views = 0;

            context.SubmitChanges();
            return true;
        }
        public bool SuaVaiTro(int iduser, string idModule, int idwork, int vaitro)
        {
            UserInObject user = context.UserInObjects.FirstOrDefault(b => b.ModuleID == idModule && b.ObjectID == idwork && b.UserID == iduser);
            if (user != null)
            {
                user.Role = vaitro;
                context.SubmitChanges();
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool Them(UserInObject user)
        {
            try
            {                
                context.UserInObjects.InsertOnSubmit(user);
                context.SubmitChanges();
                return true;
            }
            catch { return false; }
        }
        public bool ThemNhieu(List<UserInObject> list)
        {
            try
            {                
                context.UserInObjects.InsertAllOnSubmit(list);
                context.SubmitChanges();
                return true;
            }
            catch { return false; }
        }
        public bool Xoa(int idUser, string idModule, int idWork)
        {
            // Cac phan quyen cua user da co
            try
            {
                var a = (from b in context.UserInObjects
                         where b.ModuleID == idModule && b.ObjectID == idWork && b.UserID == idUser
                         select b).ToList();
                context.UserInObjects.DeleteAllOnSubmit(a);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Xoa(UserInObject user)
        {
            // Cac phan quyen cua user da co
            try
            {
                var a = (from b in context.UserInObjects
                         where b.ModuleID == user.ModuleID && b.ObjectID == user.ObjectID && b.UserID == user.UserID
                         select b).ToList();
                context.UserInObjects.DeleteAllOnSubmit(a);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool XoaTheoDoiTuong(string idModule, int idWork)
        {
            // Cac phan quyen cua user da co
            try
            {
                var a = (from b in context.UserInObjects
                         where b.ModuleID == idModule && b.ObjectID == idWork
                         select b).ToList();
                context.UserInObjects.DeleteAllOnSubmit(a);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool XoaTheoDoiTuong(string idModule, int idWork, int vaitro)
        {
            // Cac phan quyen cua user da co
            try
            {
                var a = (from b in context.UserInObjects
                         where b.ModuleID == idModule && b.ObjectID == idWork && b.Role == vaitro
                         select b).ToList();
                context.UserInObjects.DeleteAllOnSubmit(a);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public UserInObject LayTheoID(string idModule, int idWork, int userID)
        {
            var a = context.UserInObjects.FirstOrDefault(b => b.ObjectID == idWork 
                            && b.ModuleID == idModule && b.UserID == userID);            
            return a;
        }
        public List<UserInObject> LayTheoDoiTuong(string idModule, int idWork)
        {
            var a = (from b in context.UserInObjects
                     where b.ObjectID == idWork && b.ModuleID == idModule
                     orderby b.ObjectID descending
                     select b).ToList();
            
            return a;
        }
        public List<UserInObject> LayTheoDoiTuongVaVaiTro(string idModule, int idWork, int role)
        {
            var a = (from b in context.UserInObjects
                     where b.ObjectID == idWork && b.ModuleID == idModule && b.Role == role
                     orderby b.ObjectID descending
                     select b).ToList();
            
            return a;
        }
        public int DemTheoID(int iduser, string idModule, int idwork)
        {
            try
            {
                int a = (from b in context.UserInObjects
                         where b.ObjectID == idwork && b.ModuleID == idModule && b.UserID == iduser
                         select b).Count();
                return a;
            }
            catch { return 0; }
        }
        public List<UserInObject> LayTheoNguoiDungVaVaiTro(string idModule, int iduser, int vaitro)
        {
            var a = (from b in context.UserInObjects
                     where b.ModuleID == idModule && b.UserID == iduser && b.Role == vaitro
                     orderby b.ObjectID descending
                     select b).ToList();
            
            return a;
        }
        public bool KiemTraNguoiDungVaQuyenHan(string idModule, int idWork,int iduser, int vaitro)
        {
            int a = (from b in context.UserInObjects
                     where b.ModuleID == idModule && b.UserID == iduser && b.Role == vaitro && b.ObjectID == idWork
                     orderby b.ObjectID descending
                     select b).Count();
            if (a > 0)
                return true;
            return false;
        }
        public List<UserInObject> LayTheoNguoiDung(string idModule, int iduser)
        {
            List<UserInObject> result = new List<UserInObject>();
            var a = (from b in context.UserInObjects
                     where b.ModuleID == idModule && b.UserID == iduser
                     orderby b.ObjectID descending
                     select b).ToList();
            
            return a;
        }
        #endregion
    }
}
