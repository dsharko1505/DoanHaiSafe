using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Comment
    {
        
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Comment comment = context.Comments.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Comments.DeleteOnSubmit(comment);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public long Them(Comment Comment)
        {
            context.Comments.InsertOnSubmit(Comment);
            context.SubmitChanges();
            return Comment.ID;
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public Comment LayTheoID(int id)
        {
            Comment comment = context.Comments.FirstOrDefault(b => b.ID == id);
            return comment;
        }

        public List<Comment> LayTheoDoiTuong(string idModule, int id)
        {            
            var a = (from b in context.Comments
                     where b.IDModule == idModule && b.IDObject == id
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }

        #endregion
    }
}
