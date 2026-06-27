using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Connect;

namespace SystemControl.ClassDB
{
    partial class Service
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Service project = context.Services.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Services.DeleteOnSubmit(project);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Service duan)
        {
            Service project = context.Services.FirstOrDefault(b => b.ID == duan.ID);
            if (project != null)
            {
                project.Name = duan.Name;
                project.TypeID = duan.TypeID;
                project.IsRent = duan.IsRent;
                project.Status = duan.Status;
                project.Content = duan.Content;
                project.StartDate = duan.StartDate;
                project.EndDate = duan.EndDate;
                project.Number = duan.Number;
                project.Attachments = duan.Attachments;
                project.TotalPrice = duan.TotalPrice;

                project.CustomerID = duan.CustomerID;                
                project.CreateBy = duan.CreateBy;
                project.CreateDate = duan.CreateDate;
                project.ModifyBy = duan.ModifyBy;
                project.ModifyDate = duan.ModifyDate;                
                context.SubmitChanges();
                return true;
            }
            return false;
        }
       
        
        public int Them(Service duan)
        {
            context.Services.InsertOnSubmit(duan);
            context.SubmitChanges();
            return duan.ID;
        }
        public bool SuaTrangThai(int id, bool status)
        {
            Service service = context.Services.FirstOrDefault(b => b.ID == id);
            if (service != null)
            {
                service.Status = status;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public Service LayTheoID(int id)
        {
            Service project = context.Services.FirstOrDefault(b => b.ID == id);

            return project;
        }
        public List<Service> LayTatCa()
        {            
            var a = (from b in context.Services orderby b.ID descending select b).ToList();            
            return a;
        }
        public int LayTrangThai(Service item)
        {
            if (item.Status != null && item.Status == false)
                return -2; // Tạm ngưng
            if (item.StartDate == null && item.EndDate == null)
                return -1; // Khởi tạo
            if (item.EndDate != null)
            {
                int date = Helper.DateSubtract(Convert.ToDateTime(item.EndDate), DateTime.Now);
                if (date <= 0)
                    return 0; // Hết hạn
            }    
            return 1; // Đang hoạt động
        }
       
        public List<Service> LayTheoKhachHang(int id)
        {            
            var a = (from b in context.Services
                     where b.CustomerID == id
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }

        #endregion
    }
}
