using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Discussion
    {        
        
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Discussion discussion = context.Discussions.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Discussions.DeleteOnSubmit(discussion);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public int Them(Discussion discussion)
        {            
            context.Discussions.InsertOnSubmit(discussion);
            context.SubmitChanges();
            return discussion.ID;
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public Discussion LayTheoID(int id)
        {
            Discussion discussion = context.Discussions.FirstOrDefault(b => b.ID == id);
            
            return discussion;
        }

        public List<Discussion> LayTheoNguoiTao(string username)
        {
            var result = (from b in context.Discussions
                     where b.CreateBy == username
                     orderby b.ID descending
                     select b).ToList();
            
            return result;
        }

        #endregion
    }
}
