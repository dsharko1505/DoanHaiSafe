using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SystemControl.ClassDB
{
    partial class UserChat
    {
        DataClassesDataContext context = new DataClassesDataContext();
        public bool Them(UserChat danhthiep)
        {
            context.UserChats.InsertOnSubmit(danhthiep);
            context.SubmitChanges();
            return true;
        }
        public bool Xoa(DateTime sendtime)
        {
            UserChat card = context.UserChats.FirstOrDefault(b => b.SendTime == sendtime);
            if (card != null)
            {
                context.UserChats.DeleteOnSubmit(card);
                context.SubmitChanges();
                return true;
            }
            return false;
        }
        public List<UserChat> LayTatCa()
        {
            var a = (from b in context.UserChats select b).ToList();
            return a;
        }
        public bool SuaTimeViewByUserID(int fromID, int sendID)
        {
            var a = (from b in context.UserChats
                     where b.FromUserID == fromID && b.ToUserID == sendID && b.TimeView == null                     
                     select b).ToList();
            foreach (UserChat chat in a)
                chat.TimeView = DateTime.Now;
            context.SubmitChanges();
            return true;
        }

        public List<UserChat> LayTatCa(int fromID)
        {
            var a = (from b in context.UserChats
                     where b.FromUserID == fromID                     
                     select b).ToList();
            return a;
        }

        public List<UserChat> LayChuaXem(int userID)
        {
            var a = (from b in context.UserChats
                     where b.ToUserID == userID && b.TimeView == null                           
                     select b).ToList();
            List<UserChat> result = new List<UserChat>();
            foreach(UserChat chat in a)
            {
                bool kiemtra = true;
                foreach(UserChat item in result)
                    if(item.FromUserID == chat.FromUserID)
                    {
                        kiemtra = false;
                        break;
                    }
                if (kiemtra)
                    result.Add(chat);
            }
            return result;
        }

        public List<UserChat> LayTatCa(int fromID,int sendID)
        {
            var a = (from b in context.UserChats
                     where ( b.FromUserID == fromID && b.ToUserID == sendID ) ||
                     (b.FromUserID == sendID && b.ToUserID == fromID) && b.GroupChatID == null                     
                     select b).ToList();
            return a;
        }

        public List<UserChat> LayTheoIDChatVaTop(int fromID, int sendID,int top)
        {
            var a = (from b in context.UserChats
                     where (b.FromUserID == fromID && b.ToUserID == sendID) ||
                     (b.FromUserID == sendID && b.ToUserID == fromID) && b.GroupChatID == null                     
                     select b).ToList();
            if (a.Count > top)
            {
                a = a.OrderByDescending(b => b.SendTime).ToList();
                List<UserChat> result = new List<UserChat>();
                for (int i = 0; i < top; i++)
                {
                    result.Add(a[i]);
                }
                return result;
            }
            return a;
        }
    }
}