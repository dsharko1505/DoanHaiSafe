using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class MultiMedia
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            MultiMedia media = context.MultiMedias.FirstOrDefault(b => b.ID == id);
            if (media != null)
            {
                context.MultiMedias.DeleteOnSubmit(media);
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool Sua(MultiMedia daphuongtien)
        {
            MultiMedia media = context.MultiMedias.FirstOrDefault(b => b.ID == daphuongtien.ID);
            if (media != null)
            {
                media.Name = daphuongtien.Name;
                media.CategoryID = daphuongtien.CategoryID;
                media.ModuleID = daphuongtien.ModuleID;
                media.Attachments = daphuongtien.Attachments;
                media.Note = daphuongtien.Note;
                media.Views = daphuongtien.Views;
                media.Status = daphuongtien.Status;
                media.CreateBy = daphuongtien.CreateBy;
                media.CreateDate = daphuongtien.CreateDate;
                media.ModifyDate = daphuongtien.ModifyDate;
                media.ModifyBy = daphuongtien.ModifyBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(MultiMedia daphuongtien)
        {
            context.MultiMedias.InsertOnSubmit(daphuongtien);
            context.SubmitChanges();
            return daphuongtien.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public MultiMedia LayTheoID(int id)
        {
            MultiMedia media = context.MultiMedias.FirstOrDefault(b => b.ID == id);

            return media;
        }
        public List<MultiMedia> LayTatCa()
        {            
            var a = (from b in context.MultiMedias orderby b.ID descending select b).ToList();
           
            return a;
        }
        public List<MultiMedia> LayTatCa(string idModule)
        {            
            var a = (from b in context.MultiMedias
                     where b.ModuleID == idModule
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<MultiMedia> LayTatCa(string idModule, string nguoitao)
        {            
            var a = (from b in context.MultiMedias
                     where b.ModuleID == idModule && b.CreateBy == nguoitao
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<MultiMedia> LayTheoThuMuc(int id, string idModule)
        {            
            var a = (from b in context.MultiMedias
                     where b.CategoryID == id && b.ModuleID == idModule
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<MultiMedia> LayTheoThuMuc(int id, string idModule, string nguoitao)
        {            
            var a = (from b in context.MultiMedias
                     where b.CategoryID == id && b.ModuleID == idModule && b.CreateBy == nguoitao
                     orderby b.ID descending
                     select b).ToList();
           
            return a;
        }
        #endregion
    }
}
