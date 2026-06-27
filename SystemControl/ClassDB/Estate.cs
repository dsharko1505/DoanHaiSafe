using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Connect;

namespace SystemControl.ClassDB
{
    partial class Estate
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Estate cat = context.Estates.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Estates.DeleteOnSubmit(cat);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Estate theloai)
        {
            Estate cat = context.Estates.FirstOrDefault(b => b.ID == theloai.ID);
            if (cat != null)
            {
                cat.Name = theloai.Name;
                cat.CategoryID = theloai.CategoryID;
                cat.Manufacturer = theloai.Manufacturer;
                cat.Quantity = theloai.Quantity;
                cat.InstallationDate = theloai.InstallationDate;
                cat.WarrantyDays = theloai.WarrantyDays;
                cat.Status = theloai.Status;
                cat.ManagerIDs = theloai.ManagerIDs;

                cat.CreateBy = theloai.CreateBy;
                cat.CreateDate = theloai.CreateDate;
                cat.ModifyDate = theloai.ModifyDate;
                cat.ModifyBy = theloai.ModifyBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(Estate cat)
        {
            
            context.Estates.InsertOnSubmit(cat);
            context.SubmitChanges();
            return cat.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public Estate LayTheoID(int id)
        {
            Estate cat = context.Estates.FirstOrDefault(b => b.ID == id);
            if (cat == null)
                return new Estate();
            return cat;
        }

        public List<Estate> LayTatCa(int type_id = 0)
        {
            List<Category> lTL = new List<Category>();
            if (type_id == 0)
                lTL = (from a in context.Categories where a.ModuleID == "Estate"
                 select a).ToList();
            else
                lTL = (from a in context.Categories
                 where a.ModuleID == "Estate" && a.TypeID == type_id
                 select a).ToList();
            List<Estate> result = new List<Estate>();
            // Status = 0 : Nháp
            // Status = 1 : Đang hoạt động
            // Status = -1 : Đang sửa chữa/bảo trì
            foreach (Category tl in lTL)
                result.AddRange((from a in context.Estates
                                where a.CategoryID == tl.ID
                                select a).ToList());

            result = result.OrderByDescending(a => a.ID).ToList();
            return result;
        }
        public List<Estate> LayTheoIDTheLoai(int cat)
        {            
            List<Estate> result = (from a in context.Estates
                                   where a.CategoryID == cat
                                   select a).ToList();
            
            result = result.OrderByDescending(a => a.ID).ToList();
            return result;
        }
        public List<Estate> TimKiem(string tukhoa , int type_id)
        {
            string keyword = Helper.RejectMarks(tukhoa);
            var a = LayTatCa(type_id).Where(b => Helper.RejectMarks(b.Name).Contains(keyword) || 
            Helper.RejectMarks(b.Manufacturer).Contains(keyword)).ToList();
            return a;
        }
        #endregion
    }
}
