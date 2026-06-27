using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SystemControl.Class
{
    public class WorkOrigin
    {
        public int ID { get; set; }
        public String Name { get; set; }
        public String Description { get; set; }

        public List<WorkOrigin> LayTatCa()
        {
            List<WorkOrigin> result = new List<WorkOrigin>()
            {
                //new WorkSource() { ID="Admin",Ten="Administrator", MoTa="Quản trị hệ thống" },
                new WorkOrigin() { ID=1,Name="Nội bộ" },
                new WorkOrigin() { ID=2,Name="Bên ngoài" },
                
             
            };

            return result;
        }

        public string LayTenTheoID(int id)
        {
            WorkOrigin item = LayTatCa().FirstOrDefault(b => b.ID == id);
            if (item != null)
                return item.Name;
            else return "";
        }
    }
}