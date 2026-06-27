using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Class;
using SystemControl.Connect;

namespace SystemControl.ClassDB
{
    partial class UserGroup
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            UserGroup group = context.UserGroups.FirstOrDefault(b => b.ID == id);
            try
            {
                context.UserGroups.DeleteOnSubmit(group);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(UserGroup nhom)
        {
            UserGroup group = context.UserGroups.FirstOrDefault(b => b.ID == nhom.ID);
            if (group != null)
            {
                group.Name = nhom.Name;
                group.Description = nhom.Description;
                group.Order = nhom.Order;
                group.ParentID = nhom.ParentID;
                group.CreateBy = nhom.CreateBy;
                group.CreateDate = nhom.CreateDate;
                group.ModifyDate = nhom.ModifyDate;
                group.ModifyBy = nhom.ModifyBy; 
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(UserGroup group)
        {
            
            context.UserGroups.InsertOnSubmit(group);
            context.SubmitChanges();
            return group.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public UserGroup LayTheoID(int id)
        {
            UserGroup group = context.UserGroups.FirstOrDefault(b => b.ID == id);

            return group;
        }
        public List<UserGroup> LayTatCa()
        {
            var result = (from b in context.UserGroups where b.ParentID == null
                          orderby b.Order select b).ToList();
            
            return result;
        }
        public List<UserGroup> LayTheoParent(int idparent)
        {
            var result = (from b in context.UserGroups where b.ParentID == idparent
                          orderby b.ID descending select b).ToList();

            return result;
        }
        public List<UserGroup> LayDsPhanViec(int idCurrent)
        {
            List<UserGroup> result = new List<UserGroup>();
            var a = LayTatCa();
            User current = new User().LayTheoID(idCurrent);
            if (new Permission().KiemTraQuyenHan(idCurrent, "EditFullWork"))
                current.TypeID = "GD";
            if (current.TypeID == "GD" || current.TypeID == "PGD")            
                return a; // GD và PGD Được quyền xem tất cả các nhóm khi phân việc
                          // TP và PP chỉ được xem phòng ban của mình
            if (current.TypeID == "TP" || current.TypeID == "PP")
                foreach (UserGroup item in a)                
                    if (item.ID == current.GroupID)
                    {
                        result.Add(item);                        
                        break;
                    }
            if (current.TypeID == "TB" || current.TypeID == "PB")
                result.Add(new UserGroup().LayTheoID(Convert.ToInt32(current.GroupID )));
            return result;
        }
        public List<UserGroup> TimKiem(string tukhoa)
        {
            string keyword = Helper.RejectMarks(tukhoa);
            var b = (from a in context.UserGroups
                     orderby a.ID
                     select a).ToList();

            List<UserGroup> result = new List<UserGroup>();
            foreach (UserGroup bv in b)
            {
                if (Helper.RejectMarks(bv.Name).Contains(keyword))
                    result.Add(bv);
            }

            return result;
        }

        #endregion
    }
}
