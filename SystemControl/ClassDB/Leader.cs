using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.ClassDB
{
    partial class Leader
    {
        DataClassesDataContext context = new DataClassesDataContext();
        #region Cac phuong thuc update du lieu
        public bool Xoa(int id)
        {
            Leader leader = context.Leaders.FirstOrDefault(b => b.ID == id);
            try
            {
                context.Leaders.DeleteOnSubmit(leader);
                context.SubmitChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Sua(Leader lanhdao)
        {
            Leader leader = context.Leaders.FirstOrDefault(b => b.ID == lanhdao.ID);
            if (leader != null)
            {

                leader.FullName = lanhdao.FullName;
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
        public int Them(Leader leader)
        {            
            context.Leaders.InsertOnSubmit(leader);
            context.SubmitChanges();
            return leader.ID;
        }
        #endregion

        #region Cac phuong thuc truy xuat du lieu
        public Leader LayTheoID(int id)
        {
            Leader leader = context.Leaders.FirstOrDefault(b => b.ID == id);

            return leader;
        }
        public List<Leader> LayTatCa()
        {
            var result = (from b in context.Leaders orderby b.ID descending select b).ToList();
           
            return result;
        }

        #endregion
    }
}
