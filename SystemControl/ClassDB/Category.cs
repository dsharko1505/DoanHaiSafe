using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Category
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Category cat = context.Categories.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Categories.DeleteOnSubmit(cat);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Category theloai)
        {
            Category cat = context.Categories.FirstOrDefault(b => b.ID == theloai.ID);
            if (cat != null)
            {
                cat.Name = theloai.Name;
                cat.CountdownDates = theloai.CountdownDates;
                cat.Description = theloai.Description;
                cat.Order = theloai.Order;
                cat.ModuleID = theloai.ModuleID;
                cat.TypeID = theloai.TypeID;
                cat.CreateBy = theloai.CreateBy;
                cat.CreateDate = theloai.CreateDate;
                cat.ModifyDate = theloai.ModifyDate;
                cat.ModifyBy = theloai.ModifyBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(Category cat)
        {
            
            context.Categories.InsertOnSubmit(cat);
            context.SubmitChanges();
            return cat.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public Category LayTheoID(int id)
        {
            Category cat = context.Categories.FirstOrDefault(b => b.ID == id);
            if (cat == null)
                return new Category();
            return cat;
        }
        public List<Category> LayTheoLoai(int type)
        {
            var a = (from b in context.Categories
                     where b.TypeID != null && b.TypeID == type
                     orderby b.ID select b).ToList();

            return a;
        }
        public List<Category> LayTatCa()
        {
            var a = (from b in context.Categories orderby b.ID descending select b).ToList();            
            return a;
        }
        public List<Category> LayTatCa(string idModule)
        {
            var a = (from b in context.Categories
                     where b.ModuleID == idModule
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<Category> LayTatCa(string idModule, string nguoitao)
        {
            var a = (from b in context.Categories
                     where b.ModuleID == idModule && b.CreateBy == nguoitao
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public int Dem(string idModule)
        {
            return (from b in context.Categories
                    where b.ModuleID == idModule
                    orderby b.ID descending
                    select b).Count();
        }
        #endregion
    }
}
