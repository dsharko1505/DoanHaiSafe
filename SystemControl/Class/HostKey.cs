using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SystemControl.Class
{
    public class HostKey
    {
        public string ID {get; set;}
        public string Name { get; set; }
        public List<String> Module { get; set; }
        public string Folder { get; set; }
        public int LimitUser { get; set; }

        public List<HostKey> LayTatCa()
        {
            List<HostKey> result = new List<HostKey>();
            HostKey localhost = new HostKey();
            localhost.ID = "localhost";
            localhost.Module = new List<string>();
            //localhost.Module.Add("Work");
            //localhost.Module.Add("Notification");
            localhost.Module.Add("Text");
            localhost.Module.Add("Internal");          
            localhost.LimitUser = 1000;
            result.Add(localhost);

            HostKey thanhsangmos = new HostKey();
            thanhsangmos.ID = "doanai.thanhsangmos.com";
            thanhsangmos.Module = new List<string>();
            //thanhsangmos.Module.Add("Work");
            //thanhsangmos.Module.Add("Notification");
            thanhsangmos.Module.Add("Text");
            thanhsangmos.Module.Add("Internal");
            thanhsangmos.LimitUser = 1000;
            result.Add(thanhsangmos);

            return result;
        }
        public string GetName(string key)
        {
            List<HostKey> Keys = (new HostKey()).LayTatCa();
            if (Keys.Where(b => b.ID == key.Trim()).Count() > 0)
                return Keys.Where(b => b.ID == key.Trim()).ToList()[0].Name ?? "";
            return "";
        }
        public string GetFolder(string key)
        {
            List<HostKey> Keys = (new HostKey()).LayTatCa();
            if (Keys.Where(b => b.ID == key.Trim()).Count() > 0)
                return Keys.Where(b => b.ID == key.Trim()).ToList()[0].Folder ?? "";
            return "";
        }
        public bool CheckKey(string key)
        {
            List<HostKey> Keys = (new HostKey()).LayTatCa();
            if (Keys.Where(b => b.ID == key.Trim()).Count() > 0)
                return true;
            return false;
        }

        public HostKey GetKey(string key)
        {
            List<HostKey> Keys = (new HostKey()).LayTatCa();
            if (Keys.Where(b => b.ID == key.Trim()).Count() > 0)
                return Keys.Where(b => b.ID == key.Trim()).ToList()[0];
            return null;
        }

        public bool CheckModule(string key, string ModuleID)
        {
            List<HostKey> Keys = (new HostKey()).LayTatCa();
            if (Keys.Where(b => b.ID == key.Trim()).Count() > 0)
            {
                HostKey data = Keys.Where(b => b.ID == key.Trim()).ToList()[0];
                if(data.Module != null)
                    foreach(String module in data.Module)
                    {
                        if (module == ModuleID)
                            return true;
                    }
            }
            return false;
        }

        public int GetLimitUser(string key)
        {
            List<HostKey> Keys = (new HostKey()).LayTatCa();
            if (Keys.Where(b => b.ID == key.Trim()).Count() > 0)
            {
                HostKey data = Keys.Where(b => b.ID == key.Trim()).ToList()[0];
                return data.LimitUser;
            }
            return 0;
        }
    }
}
