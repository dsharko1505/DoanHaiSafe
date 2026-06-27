using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Work
    {
       
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Works.DeleteOnSubmit(work);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Work congviec)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == congviec.ID);
            if (work != null)
            {
                work.Name = congviec.Name;
                work.ParentID = congviec.ParentID;
                work.ProjectID = congviec.ProjectID;
                work.TextID = congviec.TextID;
                work.OriginID = congviec.OriginID;
                work.MainResponsibleID = congviec.MainResponsibleID;
                work.Content = congviec.Content;
                work.Report = congviec.Report;
                work.ReportFile = congviec.ReportFile;
                work.IsInstant = congviec.IsInstant;                
                work.IsImportant = congviec.IsImportant;
                work.IsUnexpected = congviec.IsUnexpected;
                work.StartDate = congviec.StartDate;
                work.FinishedDate = congviec.FinishedDate;
                work.Status = congviec.Status;
                work.Views = congviec.Views;
                work.Evaluate = congviec.Evaluate;
                work.CreateBy = congviec.CreateBy;
                work.CreateDate = congviec.CreateDate;
                work.ModifyBy = congviec.ModifyBy;
                work.ModifyDate = congviec.ModifyDate;
                work.PublishBy = congviec.PublishBy;
                work.PublishDate = congviec.PublishDate;
                work.EvictionBy = congviec.EvictionBy;
                work.EvictionDate = congviec.EvictionDate;
                work.EndBy = congviec.EndBy;
                work.EndDate = congviec.EndDate;
                work.ReportBy = congviec.ReportBy;
                work.ReportDate = congviec.ReportDate;
                work.EvaluateBy = congviec.EvaluateBy;
                work.EvaluateDate = congviec.EvaluateDate;

                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool SuaNguoiChiuTrachNhiem(int id, int iduser)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            if (work != null)
            {
                work.MainResponsibleID = iduser;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool SuaTrangThai(int id, int status)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            if (work != null)
            {
                work.Status = status;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool PhatHanhWork(int id, string username, DateTime time)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            if (work != null)
            {
                work.Status = 1;
                work.PublishBy = username;
                work.PublishDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool DeXuatKetThucWork(int id, string username, DateTime time)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            if (work != null)
            {                
                work.Status = 2;                
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool KetThucWork(int id, string username, DateTime time)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            if (work != null)
            {
                work.Status = 3;
                work.EndBy = username;
                work.EndDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool DanhGiaWork(int id, int evaluate, string username, DateTime time)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            if (work != null)
            {
                work.Evaluate = evaluate;
                work.EvaluateBy = username;
                work.EvaluateDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool SuaLuotXem(int id, int views)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            if (work != null)
            {
                work.Views = views;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(Work congviec)
        {
            context.Works.InsertOnSubmit(congviec);
            context.SubmitChanges();
            return congviec.ID;
        }
        public bool SuaThuHoi(int id, string username, DateTime time)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);
            if (work != null)
            {
                work.EvictionBy = username;
                work.EvictionDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public Work LayTheoVanBan(int id)
        {
            Work work = context.Works.FirstOrDefault(b => b.TextID == id);
            return work;
        }
        public bool SuaBaoCao(Work congviec)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == congviec.ID);
            if (work != null)
            {
                work.Report = congviec.Report;
                work.ReportFile = congviec.ReportFile;
                work.ReportBy = congviec.ReportBy;
                work.ReportDate = congviec.ReportDate;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public Work LayTheoID(int id)
        {
            Work work = context.Works.FirstOrDefault(b => b.ID == id);            
            return work;
        }
        public List<Work> LayTatCa(int top)
        {      
            var a = (from b in context.Works orderby b.ID descending select b).Take(top).ToList();
            return a;
        }
        public List<Work> LayTatCa()
        {
            var a = (from b in context.Works orderby b.ID descending select b).ToList();            
            return a;
        }

        public List<Work> LayTheoTrangThai(int status, int top)
        {           
            var a = (from b in context.Works
                     where b.Status == status
                     orderby b.ID descending
                     select b).Take(top).ToList();

            return a;
        }
        public List<Work> LayTheoTrangThai(int status)
        {
            if (status != 1)
            {
                return (from b in context.Works
                         where b.Status == status
                         orderby b.ID descending
                         select b).ToList();                
            }
            var a = (from b in context.Works
                     where b.Status == 1 || b.Status == 2
                     orderby b.ID descending
                     select b).ToList();
            return a;
        }

        public List<Work> LayTheoTrangThaiVaNguoiTao(int status, string username)
        {     
            if(status != 1)
            {
                return (from b in context.Works
                         where b.Status == status && b.CreateBy == username
                         orderby b.ID descending
                         select b).ToList();
            }
            var a = (from b in context.Works
                     where ( b.Status == 1 || b.Status == 2) && b.CreateBy == username
                     orderby b.ID descending
                     select b).ToList();
            return a;
        }

        public List<Work> LayTheoDuAn(int idDuAn, int top)
        {            
            var a = (from b in context.Works
                     where b.ProjectID == idDuAn
                     orderby b.ID descending
                     select b).Take(top).ToList();
            
            return a;
        }

        public List<Work> LayTheoParent(int idParent, int top)
        {
            var a = (from b in context.Works
                     where b.ParentID != null && b.ParentID == idParent
                     orderby b.ID descending
                     select b).Take(top).ToList();

            return a;
        }
        public List<Work> LayTheoDuAn(int idDuAn)
        {
            var a = (from b in context.Works
                     where b.ProjectID == idDuAn
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<Work> LayTheoParent(int idParent)
        {
            var a = (from b in context.Works
                     where b.ParentID != null && b.ParentID == idParent
                     orderby b.ID descending
                     select b).ToList();

            return a;
        }
        public List<Work> LayTheoDuAnVaTrangThai(int idDuAn, int status)
        {            
            if(status != 1)
            {
                return (from b in context.Works
                         where b.ProjectID == idDuAn && b.Status == status
                         orderby b.ID descending
                         select b).ToList();
            }
            var a = (from b in context.Works
                     where b.ProjectID == idDuAn && ( b.Status == 1 || b.Status == 2)
                     orderby b.ID descending
                     select b).ToList();
            return a;
        }
        public List<Work> LayTheoNguoiTao(string username)
        {         
            var a = (from b in context.Works
                     where b.CreateBy == username
                     orderby b.ID descending
                     select b).ToList();           
            return a;
        }
        public List<Work> LayTheoNguoiTao(string username, int top)
        {            
            var a = (from b in context.Works
                     where b.CreateBy == username
                     orderby b.ID descending
                     select b).Take(top).ToList();            
            return a;
        }
        #endregion
    }
}
