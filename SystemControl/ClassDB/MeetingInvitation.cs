using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class MeetingInvitation
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            MeetingInvitation meeting = context.MeetingInvitations.FirstOrDefault(b => b.ID == id);
            try
            {
                context.MeetingInvitations.DeleteOnSubmit(meeting);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(MeetingInvitation giaymoi)
        {
            MeetingInvitation meeting = context.MeetingInvitations.FirstOrDefault(b => b.ID == giaymoi.ID);
            if (meeting != null)
            {
                meeting.Name = giaymoi.Name;
                meeting.LeaderID = giaymoi.LeaderID;
                meeting.CategoryID = giaymoi.CategoryID;
                meeting.Number = giaymoi.Number;
                meeting.UnitSent = giaymoi.UnitSent;
                meeting.SignDate = giaymoi.SignDate;
                meeting.MeetingDate = giaymoi.MeetingDate;
                meeting.Place = giaymoi.Place;
                meeting.Time = giaymoi.Time;
                meeting.Content = giaymoi.Content;
                meeting.IsInstant = giaymoi.IsInstant;
                meeting.Attachments = giaymoi.Attachments;
                meeting.Status = giaymoi.Status;
                meeting.Views = giaymoi.Views;
                meeting.CreateBy = giaymoi.CreateBy;
                meeting.CreateDate = giaymoi.CreateDate;
                meeting.ModifyBy = giaymoi.ModifyBy;
                meeting.ModifyDate = giaymoi.ModifyDate;
                meeting.PublishBy = giaymoi.PublishBy;
                meeting.PublishDate = giaymoi.PublishDate;
                meeting.EvictionBy = giaymoi.EvictionBy;
                meeting.EvictionDate = giaymoi.EvictionDate;  
                context.SubmitChanges();
                return true;
            }
            return false;
        }

        public bool SuaTrangThai(int id, int status)
        {
            MeetingInvitation meeting = context.MeetingInvitations.FirstOrDefault(b => b.ID == id);
            if (meeting != null)
            {
                meeting.Status = status;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool PhatHanhMeetingInvitation(int id, string username, DateTime time)
        {
            MeetingInvitation meeting = context.MeetingInvitations.FirstOrDefault(b => b.ID == id);
            if (meeting != null)
            {
                meeting.Status = 1;
                meeting.PublishBy = username;
                meeting.PublishDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }

        public bool SuaLuotXem(int id, int views)
        {
            MeetingInvitation meeting = context.MeetingInvitations.FirstOrDefault(b => b.ID == id);
            if (meeting != null)
            {
                meeting.Views = views;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(MeetingInvitation meeting)
        {            
            context.MeetingInvitations.InsertOnSubmit(meeting);
            context.SubmitChanges();
            return meeting.ID;
        }
        public bool SuaThuHoi(int id, string username, DateTime time)
        {
            MeetingInvitation meeting = context.MeetingInvitations.FirstOrDefault(b => b.ID == id);
            if (meeting != null)
            {
                meeting.EvictionBy = username;
                meeting.EvictionDate = time;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        #endregion
        #region Cac phuong thuc truy xuat du lieu
        public MeetingInvitation LayTheoID(int id)
        {
            MeetingInvitation meeting = context.MeetingInvitations.FirstOrDefault(b => b.ID == id);

            return meeting;
        }

        public List<MeetingInvitation> LayTatCa()
        {            
            var result = (from b in context.MeetingInvitations orderby b.ID descending select b).ToList();
            
            return result;
        }

        public int DemTheoTheLoai(int idTheLoai)
        {
            int result = (from b in context.MeetingInvitations
                          where b.CategoryID == idTheLoai
                          select b).Count();
            return result;
        }

        public List<MeetingInvitation> PhanTrang(int pageCurrent, int pageSize, out int CountRecord)
        {            
            var a = (from b in context.MeetingInvitations orderby b.ID descending select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }

        public List<MeetingInvitation> PhanTrangTheoNguoiTao(int pageCurrent, int pageSize, out int CountRecord, string nguoitao)
        {
            var a = (from b in context.MeetingInvitations
                     where b.CreateBy == nguoitao
                     orderby b.ID descending
                     select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }

        public List<MeetingInvitation> PhanTrangTheoTrangThai(int pageCurrent, int pageSize, out int CountRecord, int status)
        {
            var a = (from b in context.MeetingInvitations
                     where b.Status != null && b.Status == status
                     orderby b.ID descending
                     select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }

        public List<MeetingInvitation> PhanTrangTheoTrangThaiVaNguoiTao(int pageCurrent, int pageSize, out int CountRecord, int status, string nguoitao)
        {
            var a = (from b in context.MeetingInvitations
                     where b.CreateBy == nguoitao && b.Status != null && b.Status == status
                     orderby b.ID descending
                     select b).ToList();
            CountRecord = a.Count;
            a = a.Skip((Convert.ToInt32(pageCurrent) - 1) * pageSize).Take(pageSize).ToList();
            
            return a;
        }

        public List<MeetingInvitation> LayTheoTrangThai(int status, int top)
        {
            var a = (from b in context.MeetingInvitations
                     where b.Status == status
                     orderby b.ID descending
                     select b).Take(top).ToList();
            
            return a;
        }

        public List<MeetingInvitation> LayTheoNguoiTao(string username, int top)
        {
            var a = (from b in context.MeetingInvitations
                     where b.CreateBy == username
                     orderby b.ID descending
                     select b).Take(top).ToList();
            
            return a;
        }
        #endregion
    }
}
