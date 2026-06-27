using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.Class
{
    public class Module
    {
        public String ID { get; set; }
        public String Ten { get; set; }
        public String MoTa { get; set; }

        public List<Module> LayTatCa()
        {
            List<Module> result = new List<Module>();

            Module work = new Module();
            work.ID = "Work";
            work.Ten = "Module công việc";
            work.MoTa = "Module quản lý công việc.";

            return result;
        }
    }
}
