using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Notification
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Notification notice = context.Notifications.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Notifications.DeleteOnSubmit(notice);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Notification thongbao)
        {
            Notification notice = context.Notifications.FirstOrDefault(b => b.ID == thongbao.ID);
            if (notice != null)
            {
                notice.Name = thongbao.Name;
                notice.LeaderID = thongbao.LeaderID;
                notice.CategoryID = thongbao.CategoryID;
                notice.Number = thongbao.Number;
                notice.SignDate = thongbao.SignDate;
                notice.UnitSent = thongbao.UnitSent;
                notice.Content = thongbao.Content;
                notice.IsInstant = thongbao.IsInstant;
                notice.Attachments = thongbao.Attachments;
                notice.Status = thongbao.Status;
                notice.Views = thongbao.Views;
                notice.CreateBy = thongbao.CreateBy;
                notice.CreateDate = thongbao.CreateDate;
                notice.ModifyBy = thongbao.ModifyBy;
                notice.ModifyDate = thongbao.ModifyDate;
                notice.PublishBy = thongbao.PublishBy;
                notice.PublishDate = thongbao.PublishDate;
                notice.EvictionBy = thongbao.EvictionBy;
                notice.EvictionDate = thongbao.EvictionDate;          
                context.SubmitChanges();
                return true;
            }
            return false;
        }

        public bool SuaTrangThai(int id, int status)
        {
            Notification notice = context.Notifications.FirstOrDefault(b => b.ID == id);
            if (notice != null)
            {
                notice.Status = status;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool PhatHanhNotification(int id, string username, DateTime time)
        {
            Notification notice = context.Notifications.FirstOrDefault(b => b.ID == id);
            if (notice != null)
            {
                notice.Status = 1;
                notice.PublishBy = username;
                notice.PublishDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }

        public bool SuaLuotXem(int id, int views)
        {
            Notification notice = context.Notifications.FirstOrDefault(b => b.ID == id);
            if (notice != null)
            {
                notice.Views = views;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(Notification notice)
        {
            context.Notifications.InsertOnSubmit(notice);
            context.SubmitChanges();
            return notice.ID;
        }
        public bool SuaThuHoi(int id, string username, DateTime time)
        {
            Notification notice = context.Notifications.FirstOrDefault(b => b.ID == id);
            if (notice != null)
            {
                notice.EvictionBy = username;
                notice.EvictionDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public Notification LayTheoID(int id)
        {
            Notification notice = context.Notifications.FirstOrDefault(b => b.ID == id);

            return notice;
        }

        public List<Notification> LayTatCa()
        {
            var result = (from b in context.Notifications orderby b.ID descending select b).ToList();
            
            return result;
        }

        public int DemTheoTheLoai(int idTheLoai)
        {
            int result = (from b in context.Notifications
                          where b.CategoryID == idTheLoai
                          select b).Count();
            return result;
        }

        public List<Notification> PhanTrang(int pageCurrent, int pageSize, out int CountRecord)
        {
            var a = (from b in context.Notifications orderby b.ID descending select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }

        public List<Notification> PhanTrangTheoNguoiTao(int pageCurrent, int pageSize, out int CountRecord, string nguoitao)
        {
            var a = (from b in context.Notifications
                     where b.CreateBy == nguoitao
                     orderby b.ID descending
                     select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }

        public List<Notification> PhanTrangTheoTrangThai(int pageCurrent, int pageSize, out int CountRecord, int status)
        {
            var a = (from b in context.Notifications
                     where b.Status != null && b.Status == status
                     orderby b.ID descending
                     select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }

        public List<Notification> PhanTrangTheoTrangThaiVaNguoiTao(int pageCurrent, int pageSize, out int CountRecord, int status, string nguoitao)
        {
            var a = (from b in context.Notifications
                     where b.CreateBy == nguoitao && b.Status != null && b.Status == status
                     orderby b.ID descending
                     select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }

        public List<Notification> LayTheoTrangThai(int status, int top)
        {
            var a = (from b in context.Notifications
                     where b.Status == status
                     orderby b.ID descending
                     select b).Take(top).ToList();
            
            return a;
        }

        public List<Notification> LayTheoNguoiTao(string username, int top)
        {
            var a = (from b in context.Notifications
                     where b.CreateBy == username
                     orderby b.ID descending
                     select b).Take(top).ToList();
            
            return a;
        }
        #endregion
    }
}
