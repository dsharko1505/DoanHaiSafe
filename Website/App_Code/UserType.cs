using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class UserType
    {
        public String ID { get; set; }
        public String Name { get; set; }
        public String Description { get; set; }
        public int Order { get; set; }

        public List<UserType> LayTatCa()
        {
            List<UserType> result = new List<UserType>()
            {
                //new UserType() { ID="Admin",Ten="Administrator", MoTa="Quản trị hệ thống" },
                new UserType() { ID="GD",Name="Quản trị viên", Order = 1 },
                //new UserType() { ID="PGD",Name="Phó Giám đốc", Order = 2  },
                //new UserType() { ID="TP",Name="Trưởng phòng", Order = 3  },
                //new UserType() { ID="PP",Name="Phó phòng", Order = 4  },
                //new UserType() { ID="TB",Name="Trưởng ban", Order = 5  },
                //new UserType() { ID="PB",Name="Phó ban", Order = 6 },
                new UserType() { ID="CB",Name="Cán bộ/Nhân viên", Order = 7 },
            };

            return result;
        }
        public UserType LayTheoID(string id)
        {
            UserType item = LayTatCa().FirstOrDefault(b => b.ID == id);            
            return item;            
        }
        public string LayTenTheoID(string id)
        {
            UserType item = LayTatCa().FirstOrDefault(b => b.ID == id);
            if (item != null)
                return item.Name;
            else return "";
        }
    }
