using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Class;
using SystemControl.Connect;

namespace SystemControl.ClassDB
{
    partial class User
    {
        DataClassesDataContext context = new DataClassesDataContext();
        
        #region Cac phuong thuc update du lieu
        public bool CapNhatThongTin(User nguoidung)
        {
            User user = context.Users.FirstOrDefault(b => b.ID == nguoidung.ID);
            if (user != null)
            {
                user.Username = nguoidung.Username;
                user.Password = nguoidung.Password;
                user.TypeID = nguoidung.TypeID;
                user.Status = nguoidung.Status;
                user.Fullname = nguoidung.Fullname;
                user.Address = nguoidung.Address;
                user.Phone = nguoidung.Phone;
                user.Email = nguoidung.Email;
                user.Position = nguoidung.Position;
                user.Gender = nguoidung.Gender;
                user.Birthday = nguoidung.Birthday;
                user.Avatar = nguoidung.Avatar;
                user.GroupID = nguoidung.GroupID;
                user.Description = nguoidung.Description;
                user.ModifyDate = nguoidung.ModifyDate;
                user.CreateDate = nguoidung.CreateDate;
                user.ModifyBy = nguoidung.ModifyBy;
                user.CreateBy = nguoidung.CreateBy;
                user.Updated = nguoidung.Updated;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool SuaTrangThai(int id, int status)
        {
            User user = context.Users.FirstOrDefault(b => b.ID == id);
            if (user != null)
            {
                user.Status = status;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool SuaMatKhau(int id, string password)
        {
            User user = context.Users.FirstOrDefault(b => b.ID == id);
            if (user != null)
            {
                user.Password = Encode.GetMd5Hash(password);
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool SuaMatKhau(string username, string password)
        {
            User user = context.Users.FirstOrDefault(b => b.Username.ToLower() == username.ToLower());
            if (user != null)
            {
                user.Password = Encode.GetMd5Hash(password);
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        
        public bool SuaCheckOnline(int id, DateTime time)
        {
            User user = context.Users.FirstOrDefault(b => b.ID == id);
            if (user != null)
            {
                user.CheckOnline = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }

        public bool CapNhatAvatar(int id, string avatar)
        {
            User user = context.Users.FirstOrDefault(b => b.ID == id);
            if (user != null)
            {
                user.Avatar = avatar;
                context.SubmitChanges();
                return true;
            }
            return false;
        }

        public bool Xoa(int id)
        {
            User user = context.Users.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Users.DeleteOnSubmit(user);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public int Them(User nguoidung)
        {            
            nguoidung.Password = Encode.GetMd5Hash(nguoidung.Password);            
            context.Users.InsertOnSubmit(nguoidung);
            context.SubmitChanges();
            if (nguoidung.ID > 0)
                return nguoidung.ID;
            
            return 0;
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public bool KiemTraDangNhap(string username, string password)
        {
            if (username != "" && password != "")
            {
                string hashPassword = Encode.GetMd5Hash(password);
                User user = context.Users.FirstOrDefault(b => b.Username.ToLower() == username.ToLower() && b.Password == password);
                if (user != null)
                    return true;
            }
            return false;
        }
        public User LayThongTin(string username)
        {            
            User user = context.Users.FirstOrDefault(b => b.Username == username);            
            return user;
        }
        
        public User LayTheoID(int id)
        {            
            User user = context.Users.FirstOrDefault(b => b.ID == id);            
            return user;
        }
        public List<User> LayTatCa()
        {
            List<User> result = new List<User>();
            var a = (from b in context.Users orderby b.ID descending select b).ToList();
            foreach (User user in a)
            {
                User item = LayTheoID(user.ID);
                result.Add(item);
            }
            return result;
        }
        public List<User> LayTheoQuyenHan(string idQuyenHan)
        {
            List<User_Permission> a = (from b in context.User_Permissions
                                      where b.PermissionID == idQuyenHan
                                      select b).ToList();

            List<User> result = new List<User>();
            foreach(User_Permission item in a)            
                result.Add((new User()).LayTheoID(item.UserID));
            
            return result;
        }
        public int Dem()
        {
            int result = (from b in context.Users orderby b.ID descending select b).Count();
            return result;
        }
        public List<User> LayThanhVien()
        {            
            var a = (from b in context.Users
                     where b.Status != 0 
                     && (b.TypeID != null && b.TypeID != "Admin")
                     orderby b.ID descending
                     select b).ToList();
            //foreach (User user in a)
            //{
            //    User item = LayTheoID(user.ID);
            //    result.Add(item);
            //}
            return a;
        }
        public List<User> LayDsPhanViec(int idCurrent)
        {
            List<User> result = new List<User>();
            var a = LayThanhVien();
            //return a;
            User current = new User().LayTheoID(idCurrent);
            if (new Permission().KiemTraQuyenHan(idCurrent, "EditFullWork"))
                current.TypeID = "GD";

            switch (current.TypeID)
            {
                case "GD": // GD Được quyền phân việc cho toàn bộ mọi người trong hệ thống trừ GD, CB
                    result = a.Where(item => item.TypeID != "CB").ToList();
                    result = a;
                    break;
                case "PGD": // PGD Được quyền phân việc cho toàn bộ mọi người trong hệ thống trừ GD, PGD, CB                                      
                    result = a.Where(item => item.TypeID != "GD" && item.TypeID != "CB").ToList(); //
                    break;
                case "TP": // TP Được quyền phân việc cho PP và CB trong phòng ban                                  
                    //result = a.Where(item => item.GroupID == current.GroupID &&
                    //    (item.TypeID == "PP" || item.TypeID == "TB" || item.TypeID == "PB" || item.TypeID == "CB")).ToList();
                    result.AddRange(new User().LayTheoNhom(Convert.ToInt32(current.GroupID)));
                        //.Where(b => b.ID != current.ID));
                    break;
                case "PP": // PP Được quyền phân việc cho CB trong phòng ban                                  
                    //result = a.Where(item => item.GroupID == current.GroupID &&
                    //    (item.TypeID == "TB" || item.TypeID == "PB" || item.TypeID == "CB")).ToList();
                    result.AddRange(new User().LayTheoNhom(Convert.ToInt32(current.GroupID)).Where(b => b.TypeID != "TP"));
                        //&& b.ID != current.ID));
                    break;
                case "TB": // PP Được quyền phân việc cho CB trong phòng ban                                  
                    result.AddRange(new User().LayTheoNhom(Convert.ToInt32(current.GroupID)));
                        //.Where(b => b.ID != current.ID));
                    break;
                case "PB": // PP Được quyền phân việc cho CB trong phòng ban                                  
                    result.AddRange(new User().LayTheoNhom(Convert.ToInt32(current.GroupID)).Where(b => b.TypeID != "TB"));
                        //&& b.ID != current.ID));
                    break;
                case "CB": // PP Được quyền phân việc cho CB trong phòng ban                                  
                    result.Add(new User().LayTheoID(idCurrent));
                    //&& b.ID != current.ID));
                    break;
                default: break;
            }                
            return result;
        }
        public List<User> LayTheoNhom(int id)
        {
            List<UserGroup> Ltl = (new UserGroup()).LayTheoParent(id);
            Ltl.Add((new UserGroup()).LayTheoID(id));
            List<User> result = new List<User>();
            List<User> dsThanhVien = LayThanhVien();
            foreach (UserGroup tl in Ltl)
            {
                List<User> userInGroup = (from a in context.Users where a.GroupID == tl.ID select a).ToList();
                foreach (User user in userInGroup)
                    if (dsThanhVien.Where(b => b.ID == user.ID).Count() > 0)
                        result.Add(user);
            }
                
            return result;
        }
        public List<User> LayTheoTrangThai(int id)
        {
            List<User> result = new List<User>();
            var a = (from b in context.Users
                     where b.Status == id
                     orderby b.ID descending
                     select b).ToList();
            foreach (User user in a)
            {
                User item = LayTheoID(user.ID);
                result.Add(item);
            }
            return result;
        }

        public bool KiemTraTenDangNhap(string username)
        {
            int count = (from a in context.Users where a.Username.ToLower() == username.ToLower() select a).Count();
            if (count > 0)
                return true;

            return false;
        }
        #endregion        
    }
}
