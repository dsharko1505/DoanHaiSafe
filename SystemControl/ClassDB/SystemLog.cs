using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class SystemLog
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc Update du lieu
        public long Them(SystemLog nhatky)
        {
            context.SystemLogs.InsertOnSubmit(nhatky);
            context.SubmitChanges();
            return nhatky.ID;
        }
        public bool XoaNeuQuaLon(int limit)
        {
            try
            {
                context.SystemLog_DeleteIfLagre(limit);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CapNhatHanhDong(long id, string messge)
        {
            SystemLog log = context.SystemLogs.FirstOrDefault(b => b.ID == id);
            if (log != null)
            {
                log.Action += "<br /> " + DateTime.Now.ToString("HH:mm:ss") + " --> " + messge;
                context.SubmitChanges();
                return true;
            }
            return false;
        }

        public long ThemVaXoaNeuQuaLon(SystemLog nhatky, int limit)
        {
            try
            {
                long result = Them(nhatky);
                XoaNeuQuaLon(limit);
                return result;
            }
            catch
            {
                return -1;
            }
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public List<SystemLog> LayTatCa()
        {
            List<SystemLog> log = (from b in context.SystemLogs
                                   orderby b.ID descending
                                   select b).ToList();

            return log;
        }

        public List<SystemLog> LayTheoNguoiDung(string username)
        {
            List<SystemLog> log = (from b in context.SystemLogs
                                   where b.Username == username
                                   orderby b.ID descending
                                   select b).ToList();

            return log;
        }
        #endregion
    }
}
