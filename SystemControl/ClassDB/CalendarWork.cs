using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class CalendarWork
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            CalendarWork calendar = context.CalendarWorks.FirstOrDefault(b => b.ID == id);
            if (calendar != null)
            {
                context.CalendarWorks.DeleteOnSubmit(calendar);
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool Sua(CalendarWork lich)
        {
            CalendarWork calendar = context.CalendarWorks.FirstOrDefault(b => b.ID == lich.ID);
            if (calendar != null)
            {
                calendar.StartTime = lich.StartTime;
                calendar.EndTime = lich.EndTime;
                calendar.Name = lich.Name;
                calendar.Attachments = lich.Attachments;
                calendar.Content = lich.Content;
                calendar.Place = lich.Place;
                calendar.Views = lich.Views;
                calendar.Status = lich.Status;
                calendar.CreateBy = lich.CreateBy;
                calendar.CreateDate = lich.CreateDate;
                calendar.ModifyDate = lich.ModifyDate;
                calendar.ModifyBy = lich.ModifyBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(CalendarWork calendar)
        {
            context.CalendarWorks.InsertOnSubmit(calendar);
            context.SubmitChanges();
            return calendar.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public CalendarWork LayTheoID(int id)
        {
            CalendarWork calendar = context.CalendarWorks.FirstOrDefault(b => b.ID == id);

            return calendar;
        }
        public List<CalendarWork> LayTatCa()
        {
            var a = (from b in context.CalendarWorks orderby b.ID descending select b).ToList();

            return a;
        }

        public List<CalendarWork> LayTatCa(string nguoitao)
        {
            List<CalendarWork> result = new List<CalendarWork>();
            var a = (from b in context.CalendarWorks
                     where b.CreateBy == nguoitao
                     orderby b.ID descending
                     select b).ToList();

            return a;
        }

        #endregion
    }
}
