using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Customer
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Customer leader = context.Customers.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Customers.DeleteOnSubmit(leader);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Customer lanhdao)
        {
            Customer leader = context.Customers.FirstOrDefault(b => b.ID == lanhdao.ID);
            if (leader != null)
            {

                leader.Fullname = lanhdao.Fullname;
                leader.Address = lanhdao.Address;
                leader.Phone = lanhdao.Phone;
                leader.Email = lanhdao.Email;
                leader.Company = lanhdao.Company;
                leader.Gender = lanhdao.Gender;
                leader.Birthday = lanhdao.Birthday;
                leader.IsPartner = lanhdao.IsPartner;
                leader.Description = lanhdao.Description;
                leader.CreateBy = lanhdao.CreateBy;
                leader.CreateDate = lanhdao.CreateDate;
                leader.ModifyDate = lanhdao.ModifyDate;
                leader.ModifyBy = lanhdao.ModifyBy;
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public int Them(Customer leader)
        {            
            context.Customers.InsertOnSubmit(leader);
            context.SubmitChanges();
            return leader.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public Customer LayTheoID(int id)
        {
            Customer leader = context.Customers.FirstOrDefault(b => b.ID == id);

            return leader;
        }
        public List<Customer> LayTatCa()
        {
            var result = (from b in context.Customers orderby b.ID descending select b).ToList();           
            return result;
        }

        #endregion
    }
}
