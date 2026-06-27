using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Project
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Project project = context.Projects.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Projects.DeleteOnSubmit(project);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Project duan)
        {
            Project project = context.Projects.FirstOrDefault(b => b.ID == duan.ID);
            if (project != null)
            {
                project.Name = duan.Name;
                project.Content = duan.Content;
                project.Report = duan.Report;
                project.ReportFile = duan.ReportFile;
                project.Attachments = duan.Attachments;
                project.StartDate = duan.StartDate;
                project.FinishedDate = duan.FinishedDate;
                project.Status = duan.Status;
                project.CreateBy = duan.CreateBy;
                project.CreateDate = duan.CreateDate;
                project.ModifyBy = duan.ModifyBy;
                project.ModifyDate = duan.ModifyDate;
                project.EndBy = duan.EndBy;
                project.EndDate = duan.EndDate;
                project.ReportBy = duan.ReportBy;
                project.ReportDate = duan.ReportDate;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool SuaBaoCao(Project duan)
        {
            Project project = context.Projects.FirstOrDefault(b => b.ID == duan.ID);
            if (project != null)
            {
                project.Report = duan.Report;
                project.ReportFile = duan.ReportFile;
                project.ReportBy = duan.ReportBy;
                project.ReportDate = duan.ReportDate;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool SuaTrangThai(int id, int status)
        {
            Project project = context.Projects.FirstOrDefault(b => b.ID == id);
            if (project != null)
            {
                project.Status = status;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool KetThucProject(int id, string username, DateTime time)
        {
            Project project = context.Projects.FirstOrDefault(b => b.ID == id);
            if (project != null)
            {
                project.Status = 2;
                project.EndBy = username;
                project.EndDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(Project duan)
        {
            context.Projects.InsertOnSubmit(duan);
            context.SubmitChanges();
            return duan.ID;
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public Project LayTheoID(int id)
        {
            Project project = context.Projects.FirstOrDefault(b => b.ID == id);

            return project;
        }
        public List<Project> LayTatCa()
        {            
            var a = (from b in context.Projects orderby b.ID descending select b).ToList();
            
            return a;
        }

        public List<Project> LayTheoTrangThai(int status)
        {            
            var a = (from b in context.Projects
                     where b.Status == status
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<Project> LayTheoNguoiTao(string username)
        {            
            var a = (from b in context.Projects
                     where b.CreateBy == username
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        #endregion
    }
}
