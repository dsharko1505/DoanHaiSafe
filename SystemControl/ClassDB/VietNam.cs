using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SystemControl.ClassDB
{
    partial class VietNam
    {
        DataClassesDataContext context = new DataClassesDataContext();
        public List<VietNam> LayTatCa()
        {
            var b = (from a in context.VietNams
                     orderby a.Ten
                     select a).ToList();

            return b;
        }


        public List<VietNam> LayTheoIDParent(string id)
        {
            var b = (from a in context.VietNams
                     where a.IDParent == id
                     orderby a.Ten
                     select a).ToList();

            return b;
        }

        public List<VietNam> LayTheoIDParentIsNull()
        {
            var b = (from a in context.VietNams
                     where a.IDParent == null
                     orderby a.Ten
                     select a).ToList();

            return b;
        }

        public List<VietNam> LayTheoIDParentIsNotNull()
        {
            var b = (from a in context.VietNams
                     where a.IDParent != null
                     orderby a.Ten
                     select a).ToList();

            return b;
        }

        public VietNam LayTheoID(string id)
        {
            return context.VietNams.FirstOrDefault(b => b.ID == id);
        }
    }
}