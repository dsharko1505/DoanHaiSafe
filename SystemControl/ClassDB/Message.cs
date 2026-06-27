using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Message
    {
        
        DataClassesDataContext context = new DataClassesDataContext();

        #region Cac phuong thuc update du lieu
        public bool Xoa(long id)
        {
            Message noti = context.Messages.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Messages.DeleteOnSubmit(noti);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool XoaTheoModule(string module)
        {
            List<Message> thongbaos = (from b in context.Messages
                                       where b.ModuleID == module
                                       select b).ToList();            
            try
            {
                context.Messages.DeleteAllOnSubmit(thongbaos);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool XoaNhieu(List<Message> ds)
        {            
            try
            {
                context.Messages.DeleteAllOnSubmit(ds);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Message thongbao)
        {
            Message not = context.Messages.FirstOrDefault(b => b.ID == thongbao.ID);
            if (not != null)
            {
                not.ObjectID = thongbao.ObjectID;
                not.ModuleID = thongbao.ModuleID;
                not.UserID = thongbao.UserID;
                not.Name = thongbao.Name;
                not.Description = thongbao.Description;
                not.Link = thongbao.Link;
                not.Status = thongbao.Status;
                not.Level = thongbao.Level;                
                not.CreateDate = thongbao.CreateDate;
                not.CreateBy = thongbao.CreateBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        
        public bool SuaTrangThai(long id, bool status)
        {
            Message noti = context.Messages.FirstOrDefault(b => b.ID == id);
            if (noti != null)
            {
                noti.Status = status;
                context.SubmitChanges();
                return true;
            }
            return false;
        }

        public bool SuaTrangThai(int iduser, string idModule, int idObject, bool status)
        {
            List<Message> listnoti = (from b in context.Messages
                                      where b.UserID == iduser && b.ModuleID == idModule && b.ObjectID == idObject
                                      select b).ToList();

            foreach (Message noti in listnoti)
            {
                noti.Status = status;
                context.SubmitChanges();
            }
            return true;
        }

        public bool SuaTrangThai(int iduser, string idModule, bool status)
        {
            List<Message> listnoti = (from b in context.Messages
                                      where b.UserID == iduser && b.ModuleID == idModule
                                      select b).ToList();

            foreach (Message noti in listnoti)
            {
                noti.Status = status;
                context.SubmitChanges();
            }
            return true;
        }

        public long Them(Message thongbao)
        {
            context.Messages.InsertOnSubmit(thongbao);
            context.SubmitChanges();
            return thongbao.ID;
        }
        public bool ThemNhieu(List<Message> thongbaos)
        {
            try
            {
                context.Messages.InsertAllOnSubmit(thongbaos);
                context.SubmitChanges();
                
                return true;
            }
            catch { return false; }
            
        }
        public bool XoaBotThongBao(int day)
        {
            List<Message> thongbaos=(from b in context.Messages where (DateTime.Now - Convert.ToDateTime(b.CreateDate)).TotalDays >= 30
             select b).ToList();
            context.Messages.DeleteAllOnSubmit(thongbaos);
            context.SubmitChanges();
            return true;
        }    
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public Message LayTheoID(long id)
        {
            Message noti = context.Messages.FirstOrDefault(b => b.ID == id);
            return noti;
        }

        public List<Message> LayTatCa(int iduser)
        {
            var a = (from b in context.Messages
                     where b.UserID == iduser
                     orderby b.ID descending
                     select b).ToList();

            return a;
        }
        public List<Message> LayTheoDoiTuong(string module, int id)
        {
            var a = (from b in context.Messages
                     where b.ModuleID == module && b.ObjectID == id
                     orderby b.ID descending
                     select b).ToList();

            return a;
        }
        public List<Message> LayTheoDoiTuong(string module, int id, int userid)
        {
            var a = (from b in context.Messages
                     where b.ModuleID == module && b.ObjectID == id && b.UserID == userid
                     orderby b.ID descending
                     select b).ToList();

            return a;
        }
        public List<Message> LayTheoTrangThai(int iduser,bool status)
        {
            var a = (from b in context.Messages
                     where b.UserID == iduser && b.Status !=null && b.Status == status
                     orderby b.ID descending
                     select b).ToList();

            return a;
        }
        public List<Message> PhanTrang(int pageCurrent, int pageSize, out int CountRecord, int iduser)
        {            
            var a = (from b in context.Messages
                     where b.UserID == iduser
                     orderby b.ID descending
                     select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }
        public List<Message> LayChuaGoiMail()
        {
            var a = (from b in context.Messages
                     where b.Status == null
                     orderby b.ID descending
                     select b).ToList();

            return a;
        }

        public List<Message> LayTheoNguoiDung(int id)
        {
            var a = (from b in context.Messages
                     where b.UserID == id
                     orderby b.ID descending
                     select b).ToList();
           
            return a;
        }

        public List<Message> LayTheoNguoiDung(int id, int top)
        {            
            var a = (from b in context.Messages
                     where b.UserID == id
                     orderby b.ID descending
                     select b).Take(top).ToList();
            
            return a;
        }

        public List<Message> LayTheoNguoiDung(int id, bool status)
        {            
            var a = (from b in context.Messages
                     where b.Status == status && b.UserID == id
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }

        public List<Message> LayTheoNguoiDung(int id, bool status, int top)
        {
            var a = (from b in context.Messages
                     where b.Status == status && b.UserID == id
                     orderby b.ID descending
                     select b).Take(top).ToList();
            
            return a;
        }

        public int DemTheoNguoiDung(int id, bool status)
        {
            int result = (from b in context.Messages
                          where b.Status == status && b.UserID == id
                          //orderby b.ID descending
                          select b).Count();

            return result;
        }
        public List<Message> LayTheoNguoiTao(string username)
        {
            var a = (from b in context.Messages
                     where b.CreateBy == username
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        #endregion
    }
}
