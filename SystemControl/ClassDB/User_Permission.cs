using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Class;

namespace SystemControl.ClassDB
{
    partial class User_Permission
    {        
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool ThemNhieu(string listIDQuyen, int idUser)
        {
            List<User_Permission> list = new List<User_Permission>();
            string[] listId = listIDQuyen.Split(',');

            foreach (string idQuyen in listId)
                if (idQuyen != "")
                {
                    User_Permission item = new User_Permission();
                    item.UserID = idUser;
                    item.PermissionID = idQuyen;

                    list.Add(item);
                }

            context.User_Permissions.InsertAllOnSubmit(list);
            context.SubmitChanges();
            return true;
        }
        public bool SuaNhieu(string listPhanQuyen, int idUser)
        {
            try
            {
                // Cac phan quyen cua user da co
                var a = (from b in context.User_Permissions
                         where b.UserID == idUser
                         select b).ToList();

                // Danh sach cac quyen chua them
                string listThem = listPhanQuyen;

                if (a.Count > 0)
                {
                    List<User_Permission> dsXoa = new List<User_Permission>();
                    // Duyet qua cac phan quyen da co                
                    foreach (User_Permission quyen in a)
                    {
                        // Neu nhu quyen nay da duoc them thi se xoa khoi danh sach them
                        if (listPhanQuyen.Contains(quyen.PermissionID))
                            listThem = listThem.Replace(quyen.PermissionID, "");
                        // Neu nhu quyen nay khong co trong danh sach thi se them vao danh sach xoa
                        else
                            dsXoa.Add(quyen);
                    }
                    context.User_Permissions.DeleteAllOnSubmit(dsXoa);
                    context.SubmitChanges();
                }
                // Them cac phan quyen can them
                ThemNhieu(listThem, idUser);
                return true;
            }
            catch { return false; }
        }
        public bool XoaNhieu(int idUser)
        {
            // Cac phan quyen cua user da co
            try
            {
                var a = (from b in context.User_Permissions
                         where b.UserID == idUser
                         select b).ToList();
                context.User_Permissions.DeleteAllOnSubmit(a);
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
        public int DemQuyenHan(int idNguoiDung)
        {
            int count = (from b in context.User_Permissions
                         where b.UserID == Convert.ToInt32(idNguoiDung)
                         select b).Count();
            return count;
        }

        public List<User_Permission> LayTheoNguoiDung(int idNguoiDung)
        {
            var a = (from b in context.User_Permissions
                     where b.UserID == idNguoiDung
                     select b).ToList();
            
            return a;
        }

        public int DemTheoNguoiDung(int idNguoiDung)
        {
            int a = (from b in context.User_Permissions
                     where b.UserID == idNguoiDung
                     select b).Count();

            return a;
        }

        public List<User_Permission> LayTatCa()
        {
            var a = (from b in context.User_Permissions
                     select b).ToList();
            
            return a;
        }
        //public List<User> LayNguoiDungTheoQuyen(string quyenhan)
        //{
        //    List<User> all = new User().LayTatCa() ;
        //    List<User> result = new List<User>();
        //    foreach (User item in all)
        //    {
        //        if (KiemTraQuyenHan(item.ID, quyenhan))
        //            result.Add(item);
        //    }
        //    return result;
        //}
        public User LayNguoiDungTheoQuyen(string quyenhan)
        {            
            List<User_Permission> tatcaquen = (from b in context.User_Permissions where b.PermissionID == quyenhan
                                               select b).ToList();
            if (tatcaquen.Count > 0)
                return new User().LayTheoID(tatcaquen[0].UserID);
            
            return null;
        }
        public string LayTenQuyen(string idquyen)
        {
            List<Permission> listquyen = (new Permission()).LayTatCa();
            foreach (Permission quyen in listquyen)
            {
                if (quyen.ID == idquyen)
                    return quyen.Ten;
            }
            return "";
        }

        public bool KiemTraQuyenHan(int userID, string quyenhan)
        {
            return new Permission().KiemTraQuyenHan(userID,quyenhan);
        }
        public bool KiemTraNhieuQuyen(int userID, string quyenhan)
        {
            return new Permission().KiemTraNhieuQuyen(userID, quyenhan);
        }
        #endregion
    }
}
