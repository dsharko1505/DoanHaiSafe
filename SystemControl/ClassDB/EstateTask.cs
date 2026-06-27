using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Connect;

namespace SystemControl.ClassDB
{
    partial class EstateTask
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            EstateTask cat = context.EstateTasks.FirstOrDefault(b => b.ID == id);
            try
            {
                context.EstateTasks.DeleteOnSubmit(cat);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(EstateTask theloai)
        {
            EstateTask cat = context.EstateTasks.FirstOrDefault(b => b.ID == theloai.ID);
            if (cat != null)
            {
                cat.Name = theloai.Name;
                cat.TypeID = theloai.TypeID;
                cat.Name = theloai.Name;
                cat.EstateID = theloai.EstateID;
                cat.Content = theloai.Content;
                cat.Attachments = theloai.Attachments;
                cat.DateOfExecution = theloai.DateOfExecution;
                cat.ChangeStatus = theloai.ChangeStatus;                
                cat.Status = theloai.Status;
                cat.ManagerID = theloai.ManagerID;

                cat.CreateBy = theloai.CreateBy;
                cat.CreateDate = theloai.CreateDate;
                cat.ModifyDate = theloai.ModifyDate;
                cat.ModifyBy = theloai.ModifyBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(EstateTask cat)
        {            
            context.EstateTasks.InsertOnSubmit(cat);
            context.SubmitChanges();
            return cat.ID;
        }

        public EstateTask SuaTrangThai(EstateTask cat)
        {         
            if(cat != null)
            {
                if (cat.Status == null && cat.DateOfExecution != null)
                    cat.Status = 0;
                if (cat.Status == 0 && Helper.DateSubtract(DateTime.Now, Convert.ToDateTime(cat.DateOfExecution)) >= 0)
                {
                    cat.Status = 1;
                    Estate data = context.Estates.FirstOrDefault(b => b.ID == Convert.ToInt32(cat.EstateID));
                    if (cat.ChangeStatus != null)
                        data.Status = cat.ChangeStatus;
                    //if(cat.ManagerID != null)
                    //{
                    //    if (cat.ManagerID == 0)
                    //        data.ManagerID = null;
                    //    else data.ManagerID = cat.ManagerID;
                    //}    
                }
                if (cat.Status == 1 && Helper.DateSubtract(DateTime.Now, Convert.ToDateTime(cat.DateOfExecution)) < 0)
                    cat.Status = 0;
                context.SubmitChanges();
                return cat;
            }    
            return null;
        }

        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public EstateTask LayTheoID(int id)
        {
            EstateTask cat = context.EstateTasks.FirstOrDefault(b => b.ID == id);
            if (cat == null)
                return new EstateTask();
            return cat;
        }

        public List<EstateTask> LayTatCa(int estate_id = 0)
        {
            List<EstateTask> lTL = new List<EstateTask>();
            if (estate_id == 0)
                lTL = (from a in context.EstateTasks
                       select a).ToList();
            else
                lTL = (from a in context.EstateTasks
                       where a.EstateID == estate_id
                       select a).ToList();
            
            lTL = lTL.OrderByDescending(a => a.ID).ToList();
            return lTL;
        }

        public List<EstateTask> TimKiem(string tukhoa , int type_id)
        {
            string keyword = Helper.RejectMarks(tukhoa);
            var a = LayTatCa(type_id).Where(b => Helper.RejectMarks(b.Name).Contains(keyword)).ToList();
            return a;
        }
        #endregion
    }
}
