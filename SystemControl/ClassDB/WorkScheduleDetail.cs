using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemControl.Connect;

namespace SystemControl.ClassDB
{
    partial class WorkScheduleDetail
    {
        public String FullName { get; set; }
        public String Phone { get; set; }
        public String Email { get; set; }
        public String Address { get; set; }
        public String ThonXom { get; set; }
        public String IDPhuongXa { get; set; }
        public String IDQuanHuyen { get; set; }
        public String IDTinhThanh { get; set; }
        public int? CategoryID { get; set; }
        public int? ProductID { get; set; }
        public int? LabelID { get; set; }
        public WorkScheduleDetail SetAttributeOther(WorkScheduleDetail article)
        {
            if (article.CardID != null)
            {
                BusinessCard card = new BusinessCard().LayTheoID(Convert.ToInt32(article.CardID));
                article.FullName = card.FullName;
                article.Phone = card.Phone;
                article.Email = card.Email;
                article.Address = card.Address;
                article.ThonXom = card.ThonXom;
                article.IDQuanHuyen = card.IDQuanHuyen;
                article.IDPhuongXa = card.IDPhuongXa;
                //article.IDTinhThanh = card.IDTinhThanh;
                article.CategoryID = card.CategoryID;
                article.ProductID = card.ProductID;
                article.LabelID = card.LabelID;
            }

            return article;
        }        
    public List<WorkScheduleDetail> SetAttributeOther(List<WorkScheduleDetail> danhsach)
    {
        foreach (WorkScheduleDetail item in danhsach)
            SetAttributeOther(item);
        return danhsach;
    }
    DataClassesDataContext context = new DataClassesDataContext();
    #region Cac phuong thuc update du lieu
    public bool Xoa(int id)
    {
        WorkScheduleDetail card = context.WorkScheduleDetails.FirstOrDefault(b => b.ID == id);
        if (card != null)
        {
            context.WorkScheduleDetails.DeleteOnSubmit(card);
            context.SubmitChanges();
            return true;
        }
        return false;
    }
    public bool XoaDuLieuNhap(int userID)
    {
        var cards = (from b in context.WorkScheduleDetails
                     where b.MainResponsibleID == userID &&
                     b.ScheduleID == null &&
                     b.CreateDate <= DateTime.Today
                     select b);

        if (cards.Count() != 0)
        {
            context.WorkScheduleDetails.DeleteAllOnSubmit(cards);
            context.SubmitChanges();
            return true;
        }
        return false;
    }
    public bool Sua(WorkScheduleDetail danhthiep)
    {
        WorkScheduleDetail card = context.WorkScheduleDetails.FirstOrDefault(b => b.ID == danhthiep.ID);
        if (card != null)
        {
            card.ScheduleID = danhthiep.ScheduleID;
            card.CardID = danhthiep.CardID;
            card.MainResponsibleID = danhthiep.MainResponsibleID;
            card.EffectiveDate = danhthiep.EffectiveDate;

            card.Content = danhthiep.Content;
            card.ContentTP = danhthiep.ContentTP;
            card.ContentGD = danhthiep.ContentGD;
            card.Files = danhthiep.Files;
            card.FilesTP = danhthiep.FilesTP;
            card.FilesGD = danhthiep.FilesGD;
            card.Report = danhthiep.Report;
            card.ReportFile = danhthiep.ReportFile;
            card.Status = danhthiep.Status;
            card.StatusTP = danhthiep.StatusTP;
            card.StatusGD = danhthiep.StatusGD;
            card.Evaluate = danhthiep.Evaluate;
            card.EvaluateText = danhthiep.EvaluateText;
            card.EvaluateBy = danhthiep.EvaluateBy;
            card.EvaluateDate = danhthiep.EvaluateDate;

            card.CreateBy = danhthiep.CreateBy;
            card.CreateDate = danhthiep.CreateDate;
            card.ModifyDate = danhthiep.ModifyDate;
            card.ModifyBy = danhthiep.ModifyBy;
            context.SubmitChanges();
            return true;
        }
        return false;
    }
    public int Them(WorkScheduleDetail danhthiep)
    {
        context.WorkScheduleDetails.InsertOnSubmit(danhthiep);
        context.SubmitChanges();
        return danhthiep.ID;
    }
    public bool DanhGiaWork(int id, int evaluate, string content,string username, DateTime time)
    {
        WorkScheduleDetail work = context.WorkScheduleDetails.FirstOrDefault(b => b.ID == id);
        if (work != null)
        {
            work.Status = evaluate; // Sửa trạng thái công việc theo đánh giá
            work.EvaluateText = content;
            work.Evaluate = evaluate;
            work.EvaluateBy = username;
            work.EvaluateDate = time;
            context.SubmitChanges();
            return true;
        }
        return false;
    }
    #endregion

    #region Cac phuong thuc truy xuat du lieu        
    public WorkScheduleDetail LayTheoID(int id)
    {
        WorkScheduleDetail card = context.WorkScheduleDetails.FirstOrDefault(b => b.ID == id);

        return card;
    }
    public List<WorkScheduleDetail> LayTatCa()
    {
        var a = (from b in context.WorkScheduleDetails orderby b.ID descending select b).ToList();

        return a;
    }

    public List<WorkScheduleDetail> LayTatCa(int nguoitao)
    {
        var a = (from b in context.WorkScheduleDetails
                 where b.MainResponsibleID == nguoitao
                 orderby b.ID descending
                 select b).ToList();

        return a;
    }
    public List<WorkScheduleDetail> LayTheoSchedule(int id)
    {
        var a = (from b in context.WorkScheduleDetails
                 where b.ScheduleID != null && b.ScheduleID == id
                 orderby b.ID descending
                 select b).ToList();

        return a;
    }
    public List<WorkScheduleDetail> LayTheoCustomer(int id, bool report = false)
    {
        if(report)
            return (from b in context.WorkScheduleDetails
                 where b.CardID != null && b.CardID == id
                 && b.Report != null && b.Report != ""
                 orderby b.ID descending
                 select b).ToList();

        return (from b in context.WorkScheduleDetails
                where b.CardID != null && b.CardID == id               
                orderby b.ID descending
                select b).ToList();
        }
    
    public string ShowStatus(bool end, int status)
    {
        string html = "<small class='{0}' style='padding:2px 5px;border-radius:3px;color:#fff;display:inline-block'> {1} </small>";
        switch (status)
        {
            case -1:
                return string.Format(html, "bg-danger", "Không duyệt");
            case 0:
                return string.Format(html, "bg-muted", "Chưa duyệt");
            //break;
            case 1:
                if (end)
                    return string.Format(html, "bg-warning", "Không Hoàn thành");
                return string.Format(html, "bg-primary", "Đã duyệt");
            case 2:
                    return string.Format(html, "bg-success", "Hoàn thành");
                //case 3:
                //    return string.Format(html, "bg-warning", "Tạm ngưng");
                //case 4:
                //    return string.Format(html, "bg-danger", "Hủy hợp đồng");
                //case 5:
                //    return string.Format(html, "bg-primary", "Đăng tin quảng cáo");
                //case 6:
                //    return string.Format(html, "bg-primary", "Chăm sóc khách hàng");
                //case 7:
                //    return string.Format(html, "bg-primary", "Cấp độ 1 (20%)");
                //case 8:
                //    return string.Format(html, "bg-primary", "Cấp độ 2 (40%)");
                //case 9:
                //    return string.Format(html, "bg-primary", "Cấp độ 3 (60%)");
                //case 10:
                //    return string.Format(html, "bg-primary", "Cấp độ 4 (80%)");
                //case 11:
                //    return string.Format(html, "bg-primary", "Cấp độ 5 (100%)");
                //break;
                default: // null
                return string.Format(html, "bg-muted", "Chưa có dữ liệu");
                //break;
        }

    }
    //public string[,] GetAllStatus()
    //{
    //    string[,] status = new string[11, 2] {
    //            //{"-1","Không duyệt"},
    //            //{"0","Chưa duyệt"},
    //            {"1","Không hoàn thành"},
    //            {"2","Hoàn thành"},
    //            {"3","Tạm ngưng"},
    //            {"4","Hủy hợp đồng"},
    //            {"5","Đăng tin quảng cáo"},
    //            {"6","Chăm sóc khách hàng"},
    //            {"7","Cấp độ 1 (10%)"},
    //            {"8","Cấp độ 2 (40%)"},
    //            {"9","Cấp độ 3 (60%)"},
    //            {"10","Cấp độ 4 (80%)"},
    //            {"11","Cấp độ 5 (100%)"}
    //        };
    //    return status;

    //}
    #endregion
}
}
