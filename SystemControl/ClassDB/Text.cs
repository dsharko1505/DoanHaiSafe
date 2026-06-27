using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Text
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Text group = context.Texts.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Texts.DeleteOnSubmit(group);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Text vanban)
        {
            Text text = context.Texts.FirstOrDefault(b => b.ID == vanban.ID);
            if (text != null)
            {
                text.GroupID = vanban.GroupID;
                text.Order = vanban.Order;
                text.HardCopyID = vanban.HardCopyID;
                text.ReceivePlaceID = vanban.ReceivePlaceID;
                text.SendPlace = vanban.SendPlace;
                text.ReceivePlace = vanban.ReceivePlace;
                text.SendDate = vanban.SendDate;
                text.Number = vanban.Number;
                text.CategoryID = vanban.CategoryID;
                text.FolderID = vanban.FolderID;
                text.WritingPlaceID = vanban.WritingPlaceID;
                text.PluslishPlaceID = vanban.PluslishPlaceID;
                text.PlublishPlace = vanban.PlublishPlace;
                text.InDate = vanban.InDate;
                text.SignPerson = vanban.SignPerson;
                text.SignDate = vanban.SignDate;
                text.TextSourceID = vanban.TextSourceID;
                text.Deadline = vanban.Deadline;
                text.Description = vanban.Description;
                text.Attachments = vanban.Attachments;
                text.IDUserCreateWork = vanban.IDUserCreateWork;
                text.Views = vanban.Views;
                text.CreateBy = vanban.CreateBy;
                text.CreateDate = vanban.CreateDate;
                text.ModifyBy = vanban.ModifyBy;
                text.ModifyDate = vanban.ModifyDate;
                text.InternalNote = vanban.InternalNote;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(Text group)
        {
            context.Texts.InsertOnSubmit(group);
            context.SubmitChanges();
            return group.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public int LaySoThuTu(int idNhom)
        {
            var b = (from a in context.Texts
                     where a.GroupID == idNhom
                     orderby a.Order
                     select a).ToList();

            if (b.Count == 0)
                return 1;
            else return Convert.ToInt32(b[b.Count - 1].Order) + 1;
        }
        public Text LayTheoID(int id)
        {
            Text group = context.Texts.FirstOrDefault(b => b.ID == id);

            return group;
        }
        public List<Text> LayTheoThuMuc(int id)
        {
            var result = (from b in context.Texts
                     where b.FolderID == id
                     orderby b.ID descending
                     select b).ToList();
            
            return result;
        }
        public List<Text> LayTatCa(int idNhom)
        {
            var a = (from b in context.Texts
                     where b.GroupID == idNhom
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<Text> LayTatCa()
        {
            var a = (from b in context.Texts
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<Text> LayTheoNguoiTao(string username)
        {
            var a = (from b in context.Texts
                     where b.CreateBy == username
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        #endregion
    }
}
