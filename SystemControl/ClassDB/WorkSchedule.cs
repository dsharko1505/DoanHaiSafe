using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class WorkSchedule
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            WorkSchedule card = context.WorkSchedules.FirstOrDefault(b => b.ID == id);
            if (card != null)
            {
                context.WorkSchedules.DeleteOnSubmit(card);
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool Sua(WorkSchedule danhthiep)
        {
            WorkSchedule card = context.WorkSchedules.FirstOrDefault(b => b.ID == danhthiep.ID);
            if (card != null)
            {               
                card.MainResponsibleID = danhthiep.MainResponsibleID;
                card.Name = danhthiep.Name;
                card.Content = danhthiep.Content;
                card.EffectiveDate = danhthiep.EffectiveDate;                
                card.Report = danhthiep.Report;
                card.Status = danhthiep.Status;
                 
                card.CreateBy = danhthiep.CreateBy;
                card.CreateDate = danhthiep.CreateDate;
                card.ModifyDate = danhthiep.ModifyDate;
                card.ModifyBy = danhthiep.ModifyBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(WorkSchedule danhthiep)
        {
            context.WorkSchedules.InsertOnSubmit(danhthiep);
            context.SubmitChanges();
            return danhthiep.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public List<WorkSchedule> LayTheoNgayLamViec(DateTime date, int userID = 0)
        {
            if(userID != 0)
                return (from b in context.WorkSchedules where b.EffectiveDate == date 
                     && b.MainResponsibleID == userID orderby b.ID descending select b).ToList();

            return (from b in context.WorkSchedules
                    where b.EffectiveDate == date                     
                    orderby b.ID descending
                    select b).ToList();
        }
        public WorkSchedule LayTheoID(int id)
        {
            WorkSchedule card = context.WorkSchedules.FirstOrDefault(b => b.ID == id);

            return card;
        }
        public List<WorkSchedule> LayTatCa()
        {           
            var a = (from b in context.WorkSchedules orderby b.ID descending select b).ToList();
            
            return a;
        }

        public List<WorkSchedule> LayTatCa(int nguoitao)
        {            
            var a = (from b in context.WorkSchedules
                     where b.MainResponsibleID == nguoitao
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        
        #endregion
    }
}
