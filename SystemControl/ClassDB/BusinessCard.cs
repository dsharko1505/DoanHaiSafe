using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class BusinessCard
    {
        DataClassesDataContext context = new DataClassesDataContext();
        
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            BusinessCard card = context.BusinessCards.FirstOrDefault(b => b.ID == id);
            if (card != null)
            {
                context.BusinessCards.DeleteOnSubmit(card);
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public bool Sua(BusinessCard danhthiep)
        {
            BusinessCard card = context.BusinessCards.FirstOrDefault(b => b.ID == danhthiep.ID);
            if (card != null)
            {
                card.CategoryID = danhthiep.CategoryID;
                //card.StatusID = danhthiep.StatusID;
                //card.DateInOut = danhthiep.DateInOut;
                //card.DateEffect = danhthiep.DateEffect;
                card.ProductID = danhthiep.ProductID;
                card.LabelID = danhthiep.LabelID;
                card.ThonXom = danhthiep.ThonXom;
                card.IDPhuongXa = danhthiep.IDPhuongXa;
                card.IDQuanHuyen = danhthiep.IDQuanHuyen;
                //card.IDTinhThanh = danhthiep.IDTinhThanh;
                card.FullName = danhthiep.FullName;
                card.Phone = danhthiep.Phone;
                card.Email = danhthiep.Email;
                card.Address = danhthiep.Address;
                card.Note = danhthiep.Note;
                //card.Attachments = danhthiep.Attachments;
                //card.ResponsibleID = danhthiep.ResponsibleID;
                //card.UserGroupID = danhthiep.UserGroupID;
                //card.AllowedEdit = danhthiep.AllowedEdit;
                card.CreateBy = danhthiep.CreateBy;
                card.CreateDate = danhthiep.CreateDate;
                card.ModifyDate = danhthiep.ModifyDate;
                card.ModifyBy = danhthiep.ModifyBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        
        public int Them(BusinessCard danhthiep)
        {
            context.BusinessCards.InsertOnSubmit(danhthiep);
            context.SubmitChanges();
            return danhthiep.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public bool CheckPhoneExist(string phone, int id = 0)
        {
            BusinessCard card = context.BusinessCards.FirstOrDefault(b => b.Phone == phone);
            if (card == null)
                return false;
            BusinessCard card2 = context.BusinessCards.FirstOrDefault(b => b.Phone == phone && b.ID != id);
            if (card2 == null)
                return false;
            return true;
        }
        public BusinessCard LayTheoID(int id)
        {
            BusinessCard card = context.BusinessCards.FirstOrDefault(b => b.ID == id);

            return card;
        }
        public List<BusinessCard> LayTatCa()
        {           
            var a = (from b in context.BusinessCards orderby b.ID descending select b).ToList();
            
            return a;
        }

        public List<BusinessCard> LayTatCa(string nguoitao)
        {            
            var a = (from b in context.BusinessCards
                     where b.CreateBy == nguoitao
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        //public List<BusinessCard> LayTheoResponsible(int iduser)
        //{
        //    var a = (from b in context.BusinessCards
        //             where b.ResponsibleID == iduser
        //             orderby b.ID descending
        //             select b).ToList();

        //    return a;
        //}
        public List<BusinessCard> LayTheoThuMuc(int id)
        {
            var a = (from b in context.BusinessCards
                     where b.CategoryID == id
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<BusinessCard> LayTheoThuMuc(int id, string nguoitao)
        {            
            var a = (from b in context.BusinessCards
                     where b.CategoryID == id && b.CreateBy == nguoitao
                     orderby b.ID descending
                     select b).ToList();
            
            return a;
        }
        public List<BusinessCard> TimKiem(string time = "", string categorys ="", string products = "", string lables = "")
        {
            var danhsach = (from b in context.BusinessCards                     
                     orderby b.ID descending
                     select b).ToList();
            var ketqua = new List<BusinessCard>();
            categorys = "," + categorys + ",";
            products = "," + products + ",";
            lables = "," + lables + ",";
            string empty = ",,";
            foreach (var item in danhsach)
                if ((categorys == empty || categorys.Contains("," + item.CategoryID + ",")) &&
                        (products == empty || products.Contains("," + item.ProductID + ",")) &&
                        (lables == empty || lables.Contains("," + item.LabelID + ",")))
                {
                    if (time != "")
                    {
                        //if (item.DateInOut != null && item.DateInOut != "")
                        //{
                        //    string dateIn = item.DateInOut.Split('-')[0];
                        //    DateTime ngaytiepnhan = Convert.ToDateTime(dateIn.Trim().Split('/')[1] + "/" + dateIn.Trim().Split('/')[0] + "/" + dateIn.Trim().Split('/')[2]);
                        //    string[] dates = time.Split('-');
                        //    DateTime startTime = Convert.ToDateTime(dates[0].Trim().Split('/')[1] + "/" + dates[0].Trim().Split('/')[0] + "/" + dates[0].Trim().Split('/')[2]);
                        //    DateTime endTime = Convert.ToDateTime(dates[1].Trim().Split('/')[1] + "/" + dates[1].Trim().Split('/')[0] + "/" + dates[1].Trim().Split('/')[2]);
                        //    if (ngaytiepnhan >= startTime && ngaytiepnhan <= endTime)
                        //        ketqua.Add(item);
                        //}
                    }
                    else 
                        ketqua.Add(item);
                }

            return ketqua;
        }
        #endregion
    }
}
