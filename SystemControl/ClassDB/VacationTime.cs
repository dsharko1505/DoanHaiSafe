using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using SystemControl.Connect;

namespace SystemControl.ClassDB
{
    public class Vacation
    {        
        public DateTime CreDate;
        public DateTime DayOff;
        public int Total;
        public float Maximum;

        DataClassesDataContext context = new DataClassesDataContext();
        public Vacation() {  }
        public Vacation (DateTime createDate, DateTime dayOff)
        {
            DayOff = dayOff;
            CreDate = createDate;
            Total = 0;
            Maximum = 0;
            // Nếu nhân sự làm dưới 1 năm. Thì không được nghỉ quá 1 ngày 1 lần.                 
            int songaylv = Helper.DateSubtract(dayOff, createDate);
            // Nhân sự làm trên 3 năm thì được nghỉ tối đa 12 ngày 1 lần.
            if (songaylv > 365 * 3 && dayOff.Year >= (createDate.Year + 3))
            {
                Maximum = 12;
                if (dayOff.Year <= (createDate.Year + 5)) //  Số ngày phép là 13 ngày/năm. Nếu như từ 3-5 năm.
                    Total = 13;
                if (dayOff.Year >= (createDate.Year + 6) && dayOff.Year <= (createDate.Year + 8)) //  Số ngày phép là 13 ngày/năm. Nếu như từ 6-8 năm.
                    Total = 14;
                if (dayOff.Year >= (createDate.Year + 9) && dayOff.Year <= (createDate.Year + 11))//  Số ngày phép là 14 ngày/năm. Nếu như từ 9-11 năm.
                    Total = 14;
                if (dayOff.Year > (createDate.Year + 12)) //  Số ngày phép là 14 ngày/năm. Nếu như lớn hơn 12 năm.
                    Total = 15;
            }
            // Nhân sự làm trên 1 năm thì được nghỉ tối đa 5 ngày 1 lần.
            else if (songaylv > 365 && dayOff.Year >= (createDate.Year + 1))
            {
                Maximum = 12;
                Total = 12; // Có số ngày phép là 12 ngày/năm
            }
            else
            {
                Maximum = 1;
                Total = (int)(dayOff - createDate).TotalDays/30; // Có số ngày phép = số tháng làm việc
            }            
        }
    }
    
    partial class VacationTime
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            VacationTime project = context.VacationTimes.FirstOrDefault(b => b.ID == id);
            try
            {
                context.VacationTimes.DeleteOnSubmit(project);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(VacationTime duan)
        {
            VacationTime project = context.VacationTimes.FirstOrDefault(b => b.ID == duan.ID);
            if (project != null)
            {
                project.UserID = duan.UserID;                             
                project.Status = duan.Status;
                project.Reason = duan.Reason;
                project.DayOff = duan.DayOff;
                project.Number = duan.Number;
                project.BackDate = duan.BackDate;
                project.ASession = duan.ASession;
                project.ReviewID = duan.ReviewID;
                project.ReviewTime = duan.ReviewTime;
                project.CreateBy = duan.CreateBy;
                project.CreateDate = duan.CreateDate;
                project.ModifyBy = duan.ModifyBy;
                project.ModifyDate = duan.ModifyDate;
                context.SubmitChanges();
                return true;
            }
            return false;
        }


        public int Them(VacationTime duan)
        {
            context.VacationTimes.InsertOnSubmit(duan);
            context.SubmitChanges();
            return duan.ID;
        }
        public bool SuaTrangThai(int id, int status)
        {
            VacationTime service = context.VacationTimes.FirstOrDefault(b => b.ID == id);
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
        public VacationTime LayTheoID(int id)
        {
            VacationTime project = context.VacationTimes.FirstOrDefault(b => b.ID == id);

            return project;
        }
        public List<VacationTime> LayTatCa(int year = 0)
        {
            if (year == 0)
            return (from b in context.VacationTimes orderby b.DayOff descending select b).ToList();
            return (from b in context.VacationTimes where Convert.ToDateTime(b.DayOff).Year == year
                    orderby b.DayOff descending select b).ToList();
        }
        
        public List<VacationTime> LayTheoTaiKhoan(int id)
        {
            var a = (from b in context.VacationTimes
                     where b.UserID == id
                     orderby b.DayOff descending
                     select b).ToList();

            return a;
        }

        public float DemTheoTaiKhoan(int id, int year)
        {
            var a = (from b in context.VacationTimes
                     where b.UserID == id && Convert.ToDateTime(b.DayOff).Year == year && b.Status == 3
                     orderby b.DayOff descending
                     select b).ToList();
            float danghi = 0;
            foreach (var item in a)
                danghi += (float) item.Number;
            return danghi;
        }
        public string ShowColor(int status)
        {                        
            switch (status)
            {
                case -2: // Không xóa được
                    return "danger";
                case -1: // Được xóa
                    return "muted";
                case 0: // Được xóa
                    return "muted";
                case 1: // Không xóa được
                    return "warning";
                case 2: // Không xóa được
                    return "primary";
                case 3: // Không xóa được
                    return "success";
            }
            return "default";
            
        }
        public string ShowStatus(int status)
        {
            string result = "";
            switch (status)
            {
                case -2: // Có thể xóa
                    result = "<small class=\"btn bg-{0}\" style='color:#fff;'> Không được duyệt";
                    break;
                case -1: // Được sửa, xóa
                    result = "<small class=\"bg-{0}\" style='padding:2px 5px;border-radius:3px;color:#fff;'> Chờ cập nhật";                    
                    break;
                case 0: // Được sửa, xóa
                    result = "<small class=\"bg-{0}\" style='padding:2px 5px;border-radius:3px;color:#fff;'> Bản nháp";                                       
                    break;
                case 1: // Không sửa được
                    result = "<small class=\"bg-{0}\" style='padding:2px 5px;border-radius:3px;'> Đã gởi PNS";                    
                    break;
                case 2: // Không sửa được
                    result = "<small class=\"bg-{0}\" style='padding:2px 5px;border-radius:3px;'> Chờ BGĐ duyệt";                   
                    break;
                case 3: // Không sửa được
                    result = "<small class=\"bg-{0}\" style='padding:2px 5px;border-radius:3px;color:#fff;'> Đã được duyệt";
                    break;
            }
            return String.Format(result, ShowColor(status)) + "</small>";
        }
        #endregion
    }
}