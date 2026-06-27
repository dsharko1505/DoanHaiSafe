using System;
using System.Collections.Generic;
using System.Web;
using System.Linq;
using System.Text.RegularExpressions;

namespace SystemControl.Connect
{
    public static class Helper
    {
        public static string GooglePreview(string url)
        {
            var req = HttpContext.Current.Request;
            string scheme = req.IsSecureConnection ? "https" : "http";
            string host = req.Url.Host + (req.Url.IsDefaultPort ? "" : ":" + req.Url.Port);
            string fileUrl = scheme + "://" + host + url;
            return "https://docs.google.com/gview?url=" + Uri.EscapeDataString(fileUrl) + "&embedded=true";
        }

        private static readonly HashSet<string> _previewableExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
            ".odt", ".ods", ".odp", ".txt", ".rtf"
        };

        public static bool IsGooglePreviewable(string url)
        {
            string ext = System.IO.Path.GetExtension(url.Split('?')[0]);
            return _previewableExts.Contains(ext);
        }
        public static string GetNumber(object number, object category)
        {
            string result = "";
            if (number != null)
                result = Convert.ToString(number);
            if (category != null && category.ToString() != "")
                result += "/" + category.ToString() ;
            return result;
        }

        public static int DateSubtract(DateTime ngaylon, DateTime ngaynho)
        {
            ngaylon = Convert.ToDateTime(ngaylon.ToShortDateString());
            ngaynho = Convert.ToDateTime(ngaynho.ToShortDateString());
            return (int) (ngaylon - ngaynho).TotalDays;
        }

        public static bool CheckEmail(string email)
        {
            Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
            Match match = regex.Match(email);            
            return match.Success;            
        }

        public static bool CheckInt32(string text)
        {
            try {
                Convert.ToInt32(text);
                return true;
            }
            catch { return false; }
        }
        public static string SpitCharacter(string text, int length)
        {
            if (text.Length < length)
                return text;
            return text.Substring(0, length)+"...";
        }
        public static string SpitText(string text, int length)
        {
            text = text.Replace("\n"," ");
            string[] listtemp = text.Split(' ');
            string result = "";
            for (int i = 0; i < listtemp.Count(); i++)
            {
                if (i == length)
                {
                    result += "...";
                    break;
                }
                result += listtemp[i] + " ";                
            }                        
            return result;
        }

        public static string SpitNToP(string text)
        {
            string[] nDesc = text.Split('\n');
            if (nDesc.Count() == 0)
                return text;
            string result = "";
            for (int i = 0; i < nDesc.Count(); i++)
            {
                result += "<p>" + nDesc[i] + "</p>";
            }
            return result;
        }

        public static string RejectMarks(string valus)
        {
            try
            {
                if (valus != "")
                {
                    string text = valus.ToLower();
                    string[] pattern = new string[7];
                    pattern[0] = "a|(á|ả|à|ạ|ã|ă|ắ|ẳ|ằ|ặ|ẵ|â|ấ|ẩ|ầ|ậ|ẫ)";
                    pattern[1] = "o|(ó|ỏ|ò|ọ|õ|ô|ố|ổ|ồ|ộ|ỗ|ơ|ớ|ở|ờ|ợ|ỡ)";
                    pattern[2] = "e|(é|è|ẻ|ẹ|ẽ|ê|ế|ề|ể|ệ|ễ)";
                    pattern[3] = "u|(ú|ù|ủ|ụ|ũ|ư|ứ|ừ|ử|ự|ữ)";
                    pattern[4] = "i|(í|ì|ỉ|ị|ĩ)";
                    pattern[5] = "y|(ý|ỳ|ỷ|ỵ|ỹ)";
                    pattern[6] = "d|đ";
                    for (int i = 0; i < pattern.Length; i++)
                    {
                        // kí tự sẽ thay thế
                        char replaceChar = pattern[i][0];
                        MatchCollection matchs = Regex.Matches(text, pattern[i]);
                        foreach (Match m in matchs)
                        {
                            text = text.Replace(m.Value[0], replaceChar);
                        }
                    } 
                    return text;
                }
                else return "";
            }
            catch (Exception)
            {
                return valus;
            }
        }        

        public static string RestoreWhite(string value)
        {
            return value.Replace('-',' ');
        }

        public static string RemoveWhite(string value)
        {
            string s = value.Trim().ToLower();
            
            s = s.Replace("!", "");                
            s = s.Replace("@", "");  
            s = s.Replace("#", "");  
            s = s.Replace("$", "");  
            s = s.Replace("%", "");  
            s = s.Replace("^", "");  
            s = s.Replace("&", "");   
            s = s.Replace("*", "");  
            s = s.Replace("(", "");
            s = s.Replace(")", "");            
            s = s.Replace("_", "");
            s = s.Replace("+", "");
            s = s.Replace("=", "");
            s = s.Replace("|", "");
            s = s.Replace("\\", "");
            s = s.Replace("{", "");
            s = s.Replace("}", "");
            s = s.Replace(":", "");
            s = s.Replace(";", "");
            s = s.Replace("\"", "");
            s = s.Replace("'", "");
            s = s.Replace("]", "");
            s = s.Replace("[", "");
            s = s.Replace("<", "");
            s = s.Replace(">", "");
            s = s.Replace(".", "");
            s = s.Replace(",", "");
            s = s.Replace("/", "");
            s = s.Replace("?", "");
            s = s.Replace("~", "");
            s = s.Replace(" ", "-");   // Cuoi cung thay the khoang trang bang dau - 
            return s;
        }

        static public string GetFileName(string url)
        {
            string _value = url;
            if (_value.Length >= 0)
            {
                string[] valuearray = _value.Split('/');
                string valuereturn = valuearray[valuearray.Count() - 1];
                return HttpContext.Current.Server.UrlDecode(valuereturn);
            }
            else
            {
                return HttpContext.Current.Server.UrlDecode(_value);
            }
        }

        static public string ShowDate(DateTime date)
        {
            if (DateTime.Now.ToShortDateString() == date.ToShortDateString())
                return "Hôm nay (" + date.ToString("dd/MM") + ")";
            if (DateTime.Now.AddDays(-1).ToShortDateString() == date.ToShortDateString())
                return "Hôm qua (" + date.ToString("dd/MM") + ")";
            if (DateTime.Now.AddDays(1).ToShortDateString() == date.ToShortDateString())
                return "Ngày mai (" + date.ToString("dd/MM") + ")";
            else return date.ToString("dd/MM/yyyy");
        }

        static public string ShowTime(DateTime date)
        {
            return date.ToString("HH:mm");
        }
        
        static public string ShowDateTime(DateTime date)
        {
            return ShowTime(date) + ", " + ShowDate(date);
        }

        static public string GetText(string htmlcode)
        {
            string content = Regex.Replace(htmlcode, "<[^>]*(>|$)", String.Empty);
            return content;
        }

        static public string GetSummary(string htmlContent, int maxLength = 300)
        {
            if (string.IsNullOrWhiteSpace(htmlContent))
                return "";
            string text = Regex.Replace(htmlContent, "<[^>]*(>|$)", " ");
            text = HttpUtility.HtmlDecode(text);
            text = Regex.Replace(text, @"\s+", " ").Trim();
            if (text.Length <= maxLength)
                return text;
            return text.Substring(0, maxLength) + "...";
        }


        static public string ReadMoney(decimal money)
        {
            string text = "";
            if (money / 1000000 - 1 >= 0)
            {
                text += ReadNumber((int)Math.Floor(money / 1000000)) + " tỷ ";
                money = money % 1000000;
                if (money / 1000 - 1 >= 0)
                    text += ReadNumber((int)Math.Floor(money / 1000)) + " triệu ";
                money = money % 1000;
                if (money > 0)
                    text += ReadNumber((int)money) + " nghìn";
            }
            else if (money / 1000 - 1 >= 0)
            {
                text = ReadNumber((int)Math.Floor(money / 1000)) + " triệu ";
                money = money % 1000;
                if (money > 0)
                    text += ReadNumber((int)money) + " nghìn";
            }
            else if (money >= 0)
                text = ReadNumber((int)money) + " nghìn";
            text += " đồng";
            return text.Substring(0, 1).ToUpper() + text.Substring(1, text.Length - 1);
        }
        static public string ReadNumber(int number)
        {
            string read = "";
            string doctram = "";
            int sotram = number / 100;
            switch (sotram)
            {
                case 1: doctram = "một"; break;
                case 2: doctram = "hai"; break;
                case 3: doctram = "ba"; break;
                case 4: doctram = "bốn"; break;
                case 5: doctram = "năm"; break;
                case 6: doctram = "sáu"; break;
                case 7: doctram = "bảy"; break;
                case 8: doctram = "tám"; break;
                case 9: doctram = "chín"; break;
            }
            if (sotram > 0)
            {
                read += doctram + " trăm ";
                number = number % 100;
                if (number / 10 == 0 && number % 10 != 0)
                    read += " lẻ ";
            }

            string docchuc = "";
            int sochuc = number / 10;
            switch (sochuc)
            {
                case 1: docchuc = "mười"; break;
                case 2: docchuc = "hai mươi"; break;
                case 3: docchuc = "ba mươi"; break;
                case 4: docchuc = "bốn mươi"; break;
                case 5: docchuc = "năm mươi"; break;
                case 6: docchuc = "sáu mươi"; break;
                case 7: docchuc = "bảy mươi"; break;
                case 8: docchuc = "tám mươi"; break;
                case 9: docchuc = "chín mươi"; break;
            }
            if (sochuc > 0)
            {
                read += docchuc;
                number = number % 10;
            }

            int sodv = number;
            string docdv = "";
            switch (sodv)
            {
                case 1:
                    if (number > 20)
                        docdv = " mốt";
                    else docdv = " một"; break;
                case 2: docdv = " hai"; break;
                case 3: docdv = " ba"; break;
                case 4: docdv = " bốn"; break;
                case 5: docdv = " năm"; break;
                case 6: docdv = " sáu"; break;
                case 7: docdv = " bảy"; break;
                case 8: docdv = " tám"; break;
                case 9: docdv = " chín"; break;
            }
            if (sodv > 0)
                read += docdv;
            return read;
        }
    }
}
