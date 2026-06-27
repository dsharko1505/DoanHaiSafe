using System;
using System.Collections.Generic;
using System.Web;
using System.Linq;
using System.Text;

namespace SystemControl.Connect
{
    public static class Link
    {
        #region personal
        public static string Home()
        {
            return String.Format("/");
        }
        public static string PDocuments(string page)
        {
            return String.Format("/Personal/Documents.html?Page={0}", page);
        }
        public static string PDocuments()
        {
            return String.Format("/Personal/Documents.html");
        }
        public static string PDocuments_Search(string key)
        {
            return String.Format("/Personal/Documents.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string PDocuments_Search(string key, string page)
        {
            return String.Format("/Personal/Documents.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string BusinessCards(string page)
        {
            return String.Format("/Personal/BusinessCards.html?Page={0}", page);
        }
        public static string BusinessCards()
        {
            return String.Format("/Personal/BusinessCards.html");
        }
        public static string BusinessCards_Search(string key)
        {
            return String.Format("/Personal/BusinessCards.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string BusinessCards_Search(string key, string page)
        {
            return String.Format("/Personal/BusinessCards.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddBusinessCard()
        {
            return String.Format("/Personal/EditBusinessCard.html");
        }
        public static string EditBusinessCard(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/EditBusinessCard.html?ID={0}", hashID);
        }
        public static string BusinessCardDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/BusinessCardDetail.html?ID={0}", hashID);
        }
        public static string Calendars(string page)
        {
            return String.Format("/Personal/Calendars.html?Page={0}", page);
        }
        public static string Calendars()
        {
            return String.Format("/Personal/Calendars.html");
        }
        public static string AddCalendar()
        {
            return String.Format("/Personal/EditCalendar.html");
        }
        public static string EditCalendar(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/EditCalendar.html?ID={0}", hashID);
        }
        public static string CalendarDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/CalendarDetail.html?ID={0}", hashID);
        }
        #region Lịch làm việc
        /*
        public static string BusinessCards(string page)
        {
            return String.Format("/Personal/BusinessCards.html?Page={0}", page);
        }
        public static string BusinessCards()
        {
            return String.Format("/Personal/BusinessCards.html");
        }
        public static string BusinessCards_Search(string key)
        {
            return String.Format("/Personal/BusinessCards.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string BusinessCards_Search(string key, string page)
        {
            return String.Format("/Personal/BusinessCards.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddBusinessCard()
        {
            return String.Format("/Personal/EditBusinessCard.html");
        }
        public static string EditBusinessCard(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/EditBusinessCard.html?ID={0}", hashID);
        }
        public static string BusinessCardDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/BusinessCardDetail.html?ID={0}", hashID);
        }
        public static string Calendars(string page)
        {
            return String.Format("/Personal/Calendars.html?Page={0}", page);
        }
        public static string Calendars()
        {
            return String.Format("/Personal/Calendars.html");
        }
        public static string AddCalendar()
        {
            return String.Format("/Personal/EditCalendar.html");
        }
        public static string EditCalendar(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/EditCalendar.html?ID={0}", hashID);
        }
        public static string CalendarDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/CalendarDetail.html?ID={0}", hashID);
        }
        */
        #endregion Lịch làm việc
        public static string SDocuments(string page)
        {
            return String.Format("/Personal/SDocuments.html?Page={0}", page);
        }
        public static string SDocuments()
        {
            return String.Format("/Personal/SDocuments.html");
        }
        public static string SDocuments_Search(string key)
        {
            return String.Format("/Personal/SDocuments.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string SDocuments_Search(string key, string page)
        {
            return String.Format("/Personal/SDocuments.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddPDocument()
        {
            return String.Format("/Personal/EditDocument.html");
        }
        public static string EditPDocument(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/EditDocument.html?ID={0}", hashID);
        }
        public static string PDocumentDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Personal/DocumentDetail.html?ID={0}", hashID);
        }
        public static string Message()
        {
            return String.Format("/Personal/Message.html");
        }
        public static string Message(string page)
        {
            return String.Format("/Personal/Message.html?Page={0}", page);
        }
        public static string NoPermission()
        {
            return String.Format("/NoPermission.html");
        }
        public static string Notfound()
        {
            return String.Format("/Notfound.html");
        }
        public static string Login()
        {
            return String.Format("/Login.html");
        }
        public static string Logout()
        {
            return String.Format("/Logout.html");
        }
        public static string Profile()
        {
            return String.Format("/Personal/Profile.html");
        }
        public static string ChangePassword()
        {
            return String.Format("/Personal/ChangePassword.html");
        }
        public static string Profile(bool edit)
        {
            if (edit)
                return String.Format("/Personal/Profile.html?Edit=1");
            else return Profile();
        }
        public static string EditAvatar()
        {
            return String.Format("/Personal/EditAvatar.html");
        }
        #endregion
        #region Internal         
        public static string Notices()
        {
            return String.Format("/Internal/Notices.html");
        }
        public static string Notices(string page)
        {
            return String.Format("/Internal/Notices.html?Page={0}", page);
        }
        public static string Notices_Search(string key)
        {
            return String.Format("/Internal/Notices.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Notices_Search(string key, string page)
        {
            return String.Format("/Internal/Notices.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddNotice()
        {
            return String.Format("/Internal/EditNotice.html");
        }
        public static string EditNotice(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Internal/EditNotice.html?ID={0}", hashID);
        }

        public static string AddDocument()
        {
            return String.Format("/Internal/EditDocument.html");
        }
        public static string EditDocument(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Internal/EditDocument.html?ID={0}", hashID);
        }
        public static string Documents()
        {
            return String.Format("/Internal/Documents.html");
        }
        public static string Documents(string page)
        {
            return String.Format("/Internal/Documents.html?Page={0}", page);
        }
        public static string DocumentDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Internal/DocumentDetail.html?ID={0}", hashID);
        }
        public static string Documents_Search(string key)
        {
            return String.Format("/Internal/Documents.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Documents_Search(string key, string page)
        {
            return String.Format("/Internal/Documents.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }

        public static string AddPhoto()
        {
            return String.Format("/Internal/EditPhoto.html");
        }
        public static string EditPhoto(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Internal/EditPhoto.html?ID={0}", hashID);
        }
        public static string Photos()
        {
            return String.Format("/Internal/Photos.html");
        }
        public static string Photos(string page)
        {
            return String.Format("/Internal/Photos.html?Page={0}", page);
        }
        public static string Photos_Search(string key)
        {
            return String.Format("/Internal/Photos.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Photos_Search(string key, string page)
        {
            return String.Format("/Internal/Photos.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string PhotoDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Internal/PhotoDetail.html?ID={0}", hashID);
        }
        public static string AddVideo()
        {
            return String.Format("/Internal/EditVideo.html");
        }
        public static string EditVideo(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Internal/EditVideo.html?ID={0}", hashID);
        }
        public static string Videos()
        {
            return String.Format("/Internal/Videos.html");
        }
        public static string VideoDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Internal/VideoDetail.html?ID={0}", hashID);
        }
        public static string Videos(string page)
        {
            return String.Format("/Internal/Videos.html?Page={0}", page);
        }
        public static string Videos_Search(string key)
        {
            return String.Format("/Internal/Videos.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Videos_Search(string key, string page)
        {
            return String.Format("/Internal/Videos.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        #endregion
        #region Object
        public static string ChangeUserSelected(string idModule, int idobject)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(idobject.ToString()));
            return String.Format("/Object/ChangeUserSelected.html?Module={0}&Object={1}", idModule, hashID);
        }
        public static string Categorys(string idModule)
        {
            return String.Format("/Object/Categorys.html?Module={0}", idModule);
        }
        public static string CategoryServices(string idModule)
        {
            return String.Format("/Service/CategoryServices.html?Module={0}", idModule);
        }
        public static string Folders(string idModule)
        {
            return String.Format("/Object/Folders.html?Module={0}", idModule);
        }
        public static string PFolders(string idModule)
        {
            return String.Format("/Personal/Folders.html?Module={0}", idModule);
        }
        public static string Sources(string idModule)
        {
            return String.Format("/Object/Sources.html?Module={0}", idModule);
        }
        #endregion
    
        #region Texts
        public static string TextIns()
        {
            return String.Format("/Text/TextIns.html");
        }
        public static string TextIns(string page)
        {
            return String.Format("/Text/TextIns.html?Page={0}", page);
        }
        public static string TextIns_Search(string key)
        {
            return String.Format("/Text/TextIns.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string TextIns_Search(string key, string page)
        {
            return String.Format("/Text/TextIns.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddTextIn()
        {
            return String.Format("/Text/EditTextIn.html");
        }
        public static string TextInDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Text/TextInDetail.html?ID={0}", hashID);
        }
        public static string EditTextIn(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Text/EditTextIn.html?ID={0}", hashID);
        }
        public static string TextOuts()
        {
            return String.Format("/Text/TextOuts.html");
        }
        public static string TextOuts(string page)
        {
            return String.Format("/Text/TextOuts.html?Page={0}", page);
        }
        public static string TextOuts_Search(string key)
        {
            return String.Format("/Text/TextOuts.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string TextOuts_Search(string key, string page)
        {
            return String.Format("/Text/TextOuts.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddTextOut()
        {
            return String.Format("/Text/EditTextOut.html");
        }
        public static string EditTextOut(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Text/EditTextOut.html?ID={0}", hashID);
        }
        public static string TextOutDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Text/TextOutDetail.html?ID={0}", hashID);
        }
        public static string TextInternals()
        {
            return String.Format("/Text/TextInternals.html");
        }
        public static string TextInternals(string page)
        {
            return String.Format("/Text/TextInternals.html?Page={0}", page);
        }
        public static string TextInternals_Search(string key)
        {
            return String.Format("/Text/TextInternals.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string TextInternals_Search(string key, string page)
        {
            return String.Format("/Text/TextInternals.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddTextInternal()
        {
            return String.Format("/Text/EditTextInternal.html");
        }
        public static string EditTextInternal(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Text/EditTextInternal.html?ID={0}", hashID);
        }
        public static string TextInternalDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Text/TextInternalDetail.html?ID={0}", hashID);
        }
        public static string Text_ChangeUserSelected(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Text/ChangeUserSelected.html?&Object={0}", hashID);
        }
        #endregion
        #region Notifications
        public static string NotificationDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Notification/NotificationDetail.html?ID={0}", hashID);
        }
        public static string Notifications()
        {
            return String.Format("/Notification/Notifications.html");
        }
        public static string Notifications(string Page)
        {
            return String.Format("/Notification/Notifications.html?Page={0}", Page);
        }
        public static string Notifications_Status(int status)
        {
            //string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Notification/Notifications.html?Status={0}", status);
        }
        public static string Notifications_Status(int status, string page)
        {
            //string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Notification/Notifications.html?Status={0}&Page={1}", status, page);
        }
        public static string Notifications_Search(string key)
        {
            return String.Format("/Notification/Notifications.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Notifications_Search(string key, string page)
        {
            return String.Format("/Notification/Notifications.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddNotification()
        {
            return String.Format("/Notification/EditNotification.html");
        }
        public static string EditNotification(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Notification/EditNotification.html?ID={0}", hashID);
        }

        #endregion
        #region Services               
        public static string AddService()
        {
            return String.Format("/Service/EditService.html");
        }
        public static string EditService(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Service/EditService.html?ID={0}", hashID);
        }
        public static string ServiceDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Service/ServiceDetail.html?ID={0}", hashID);
        }
        public static string Services()
        {
            return String.Format("/Service/Services.html");
        }
        public static string Services_Search(string rent, string key)
        {
            return String.Format("/Service/Services.html?Rent={0}&Key={1}", rent, Helper.RemoveWhite(key));
        }
        public static string Services_Search(string rent, string key, string page)
        {
            return String.Format("/Service/Services.html?Rent={0}&Key={1}&Page={2}", rent, Helper.RemoveWhite(key), page);
        }
        public static string Services(string Page)
        {
            return String.Format("/Service/Services.html?Page={0}", Page);
        }
        public static string Services_Status(int status)
        {
            return String.Format("/Service/Services.html?Status={0}", status);
        }
        public static string Services_Status(int status, string page)
        {
            return String.Format("/Service/Services.html?Status={0}&Page={1}", status, page);
        }
        public static string Services_Alert()
        {
            return String.Format("/Service/Services.html?Alert=true");
        }
        public static string Services_Alert(string page)
        {
            return String.Format("/Service/Services.html?Alert=true&Page={1}", page);
        }
        public static string Services_Customer(int id)
        {
            return String.Format("/Service/Services.html?Customer={0}", id);
        }
        public static string Services_Customer(int id, string page)
        {
            return String.Format("/Service/Services.html?Customer={0}&Page={1}", id, page);
        }

        public static string AddCustomer()
        {
            return String.Format("/Service/EditCustomer.html");
        }
        public static string EditCustomer(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Service/EditCustomer.html?ID={0}", hashID);
        }
        public static string Customers_Search(string partner, string key)
        {
            return String.Format("/Service/Customers.html?Partner={0}&Key={1}", partner, Helper.RemoveWhite(key));
        }
        public static string Customers_Search(string partner, string key, string page)
        {
            return String.Format("/Service/Customers.html?Partner={0}&Key={1}&Page={2}", partner, Helper.RemoveWhite(key), page);
        }
        public static string CustomerDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Service/CustomerDetail.html?ID={0}", hashID);
        }
        public static string Customers()
        {
            return String.Format("/Service/Customers.html");
        }
        public static string Customers(string Page)
        {
            return String.Format("/Service/Customers.html?Page={0}", Page);
        }
        #endregion
        #region Work Schedule
        public static string CategoryWorkSchedule()
        {
            return String.Format("/WorkSchedule/CategoryWorkSchedule.html");
        }
        public static string AddCustomerCard()
        {
            return String.Format("/WorkSchedule/EditCustomerCard.html");
        }
        public static string EditCustomerCard(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/WorkSchedule/EditCustomerCard.html?ID={0}", hashID);
        }      
        public static string CustomerCardDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/WorkSchedule/CustomerCardDetail.html?ID={0}", hashID);
        }
        public static string CustomerCards()
        {
            return String.Format("/WorkSchedule/CustomerCards.html");
        }
        public static string CustomerCards(string Page)
        {
            return String.Format("/Service/CustomerCards.html?Page={0}", Page);
        }
        public static string CustomerWorkDetails(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/WorkSchedule/CustomerWorkDetails.html?ID={0}", hashID);
        }
        public static string AddWorkSchedule()
        {
            return String.Format("/WorkSchedule/EditWorkSchedule.html");
        }
        public static string EditWorkSchedule(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/WorkSchedule/EditWorkSchedule.html?ID={0}", hashID);
        }
        public static string AddWorkScheduleDetail(int idcustomer)
        {
            return String.Format("/WorkSchedule/EditWorkScheduleDetail.html?Customer="+ idcustomer);
        }
        public static string EditWorkScheduleDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/WorkSchedule/EditWorkScheduleDetail.html?ID=" + hashID);
        }
        public static string WorkScheduleDetails(int idschedule)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(idschedule.ToString()));
            return String.Format("/WorkSchedule/WorkScheduleDetails.html?ID=" + hashID);
        }
        public static string WorkSchedule(string tab = "Tomorrow")
        {
            return String.Format("/WorkSchedule/WorkSchedule.html?tab="+tab);
        }
        public static string WorkSchedule(string tab,string Page)
        {
            return String.Format("/Service/WorkSchedule.html?tab=" + tab + "&Page={0}", Page);
        }
        public static string WorkSchedule_Search(string query)
        {
            return String.Format("/WorkSchedule/WorkSchedule.html?"+ query);
        }
        
        public static string WorkSchedule_Search(string query, string Page)
        {
            return String.Format("/Service/WorkSchedule.html?" + query + "&Page={0}", Page);
        }
        
        public static string WorkScheduleStatistics()
        {
            return String.Format("/WorkSchedule/WorkScheduleStatistics.html");
        }

        public static string WorkScheduleStatistics(string criteria)
        {
            return String.Format("/WorkSchedule/WorkScheduleStatistics.html?Criteria="+ criteria);
        }
        #endregion
        #region Estate
        public static string AddEstate()
        {
            return String.Format("/Estate/EditEstate.html");
        }
        public static string EditEstate(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/EditEstate.html?ID={0}", hashID);
        }
        public static string EstateDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/EstateDetail.html?ID={0}", hashID);
        }
        public static string Estates()
        {
            return String.Format("/Estate/Estates.html");
        }
        public static string CategoryEstates()
        {
            return String.Format("/Estate/CategoryEstates.html");
        }

        public static string Estates(string page)
        {
            return String.Format("/Estate/Estates.html?Page={0}", page);
        }
        public static string Statistics_Estate()
        {
            return String.Format("/Estate/StatisticsEstate.html");
        }
        public static string Estates_Search(string material, string key)
        {
            return String.Format("/Estate/Estates.html?Material={0}&Key={1}", material, Helper.RemoveWhite(key));
        }
        public static string Estates_Search(string material, string key, string page)
        {
            return String.Format("/Estate/Estates.html?Material={0}&Key={1}&Page={2}", material, Helper.RemoveWhite(key), page);
        }
        public static string AddEstateTask()
        {
            return String.Format("/Estate/EditEstateTask.html");
        }
        public static string EditEstateTask(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/EditEstateTask.html?ID={0}", hashID);
        }
        public static string EstateTaskDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/EstateTaskDetail.html?ID={0}", hashID);
        }
        public static string EstateTasks()
        {
            return String.Format("/Estate/EstateTasks.html");
        }
        public static string EditMember(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/EditMember.html?ID={0}", hashID);
        }
        public static string AddMember()
        {
            return String.Format("/Estate/EditMember.html");
        }
        public static string MemberDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/MemberDetail.html?ID={0}", hashID);
        }
        public static string Members()
        {
            return String.Format("/Estate/Members.html");
        }
        public static string Members(string Page)
        {
            return String.Format("/Estate/Members.html?Page={0}", Page);
        }
        public static string Members_InGroup(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/Members.html?IDGroup={0}", hashID);
        }
        public static string Members_InGroup(int id, string Page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/Members.html?IDGroup={0}&Page={1}", hashID, Page);
        }
        public static string Members_Search(string key)
        {
            return String.Format("/Estate/Members.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Members_Search(string key, string page)
        {
            return String.Format("/Estate/Members.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string MemberGroups()
        {
            return String.Format("/Estate/MemberGroups.html");
        }
        public static string MemberGroups(string Page)
        {
            return String.Format("/Estate/MemberGroups.html?Page={0}", Page);
        }
        public static string MemberGroups_Search(string key)
        {
            return String.Format("/Estate/MemberGroups.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string MemberGroups_Search(string key, string page)
        {
            return String.Format("/Estate/MemberGroups.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddMemberGroup()
        {
            return String.Format("/Estate/EditMemberGroup.html");
        }
        public static string AddMemberGroup(int idparent)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(idparent.ToString()));
            return String.Format("/Estate/EditMemberGroup.html?Parent={0}", hashID);
        }
        public static string EditMemberGroup(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Estate/EditMemberGroup.html?ID={0}", hashID);
        }
        #endregion
        #region VacationTime
        public static string AddVacation()
        {
            return String.Format("/VacationTime/EditVacation.html");
        }
        public static string EditVacation(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/VacationTime/EditVacation.html?ID={0}", hashID);
        }
        public static string VacationDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/VacationTime/VacationDetail.html?ID={0}", hashID);
        }
        public static string Vacation()
        {    
            return String.Format("/VacationTime/Vacation.html");
        }
        public static string Vacation(string page)
        {
            return String.Format("/VacationTime/Vacation.html?Page={0}", page);
        }
        public static string Vacation_Search(string rent, string key)
        {
            return String.Format("/VacationTime/Vacation.html?Rent={0}&Key={1}", rent, Helper.RemoveWhite(key));
        }
        public static string Vacation_Search(string rent, string key, string page)
        {
            return String.Format("/VacationTime/Vacation.html?Rent={0}&Key={1}&Page={2}", rent, Helper.RemoveWhite(key), page);
        }
        public static string Vacations()
        {       
            return String.Format("/VacationTime/Vacations.html");
        }
        public static string Vacations(string page)
        {
            return String.Format("/VacationTime/Vacations.html?Page={0}", page);
        }
        public static string Vacations_Search(string rent, string key)
        {
            return String.Format("/VacationTime/Vacations.html?Rent={0}&Key={1}", rent, Helper.RemoveWhite(key));
        }
        public static string Vacations_Search(string rent, string key, string page)
        {
            return String.Format("/VacationTime/Vacations.html?Rent={0}&Key={1}&Page={2}", rent, Helper.RemoveWhite(key), page);
        }
        
        #endregion
        #region Meeting Invations
        public static string Leaders()
        {
            return String.Format("/Meeting/Leaders.html");
        }
        public static string MeetingDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Meeting/MeetingDetail.html?ID={0}", hashID);
        }

        public static string Meetings()
        {
            return String.Format("/Meeting/Meetings.html");
        }
        public static string Meetings(string Page)
        {
            return String.Format("/Meeting/Meetings.html?Page={0}", Page);
        }
        public static string Meetings_Status(int status)
        {
            //string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Meeting/Meetings.html?Status={0}", status);
        }
        public static string Meetings_Status(int status, string page)
        {
            //string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Meeting/Meetings.html?Status={0}&Page={1}", status, page);
        }
        public static string Meetings_Search(string key)
        {
            return String.Format("/Meeting/Meetings.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Meetings_Search(string key, string page)
        {
            return String.Format("/Meeting/Meetings.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddMeeting()
        {
            return String.Format("/Meeting/EditMeeting.html");
        }
        public static string EditMeeting(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Meeting/EditMeeting.html?ID={0}", hashID);
        }
        
        #endregion
        #region Work
        public static string Statistics()
        {
            return String.Format("/Work/Statistics.html");
        }
        public static string WorkDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/WorkDetail.html?ID={0}", hashID);
        }
        public static string Work_ChangeUserSelected(int idwork)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(idwork.ToString()));
            return String.Format("/Work/ChangeUserSelected.html?&ID={0}", hashID);
        }
        public static string Works()
        {
            return String.Format("/Work/Works.html");
        }
        public static string Works(string Page)
        {
            return String.Format("/Work/Works.html?Page={0}", Page);
        }
        public static string Works_Search(string key)
        {
            return String.Format("/Work/Works.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Works_Search(string key,string Page)
        {
            return String.Format("/Work/Works.html?Key={0}&Page={0}",Helper.RemoveWhite(key), Page);
        }
        public static string Works_User(string username)
        {
            return String.Format("/Work/Works.html?User={0}", username);
        }
        public static string Works_User(string username, string page)
        {
            return String.Format("/Work/Works.html?User={0}&Page={1}", username, page);
        }
        public static string Works_UserExecute(int idUser)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(idUser.ToString()));
            return String.Format("/Work/Works.html?UserExecute={0}", hashID);
        }
        public static string Works_UserExecute(int idUser, string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(idUser.ToString()));
            return String.Format("/Work/Works.html?UserExecute={0}&Page={1}", hashID, page);
        }
        public static string Works_Parent(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Parent={0}", hashID);
        }
        public static string Works_Project(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Project={0}", hashID);
        }
        public static string Works_Project(int id, string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Project={0}&Page={1}", hashID, page);
        }
        public static string Works_Parent(int id, string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Parent={0}&Page={1}", hashID, page);
        }
        public static string Works_Project_Status(int id, int status)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Project={0}&Status={1}", hashID, status);
        }
        public static string Works_Parent_Status(int id, int status)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Parent={0}&Status={1}", hashID, status);
        }
        public static string Works_Project_Status(int id, int status,string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Project={0}&Status={1}&Page={2}", hashID, status, page);
        }
        public static string Works_Parent_Status(int id, int status,bool late)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Parent={0}&Status={1}&Late=1", hashID, status);
        }
        public static string Works_Project_Status(int id, int status, bool late)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Project={0}&Status={1}&Late=1", hashID, status);
        }
        public static string Works_Parent_Status(int id, int status, bool late, string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Parent={0}&Status={1}&Late=1&Page={2}", hashID, status, page);
        }
        public static string Works_Project_Status(int id, int status, bool late,string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Project={0}&Status={1}&Late=1&Page={2}", hashID, status, page);
        }
        public static string Works_Status(int status)
        {
            //string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Status={0}", status);
        }
        public static string Works_Status(int status, string page)
        {
            //string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Status={0}&Page={1}", status, page);
        }
        public static string WorksExecute()
        {
            return String.Format("/Work/Works.html?Filter=Execute");
        }
        public static string WorksExecute(string page)
        {
            return String.Format("/Work/Works.html?Filter=Execute&Page={0}", page);
        }
        public static string WorksExecute_Status(int status)
        {
            return String.Format("/Work/Works.html?Filter=Execute&Status={0}", status);
        }
        public static string WorksExecute_Status(int status, string page)
        {
            return String.Format("/Work/Works.html?Filter=Execute&Status={0}&Page={1}", status, page);
        }
        
        public static string WorksExecute_Project(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Filter=Execute&Project={0}", hashID);
        }
        public static string WorksExecute_Project(int id, string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Filter=Execute&Project={0}&Page={1}", hashID, page);
        }
        public static string WorksAssign()
        {
            return String.Format("/Work/Works.html?Filter=Assign");
        }
        public static string WorksAssign(string page)
        {
            return String.Format("/Work/Works.html?Filter=Assign&Page={0}", page);
        }
        public static string WorksAssign_Status(int status)
        {
            return String.Format("/Work/Works.html?Filter=Assign&Status={0}", status);
        }
        public static string WorksAssign_Status(int status, string page)
        {
            return String.Format("/Work/Works.html?Filter=Assign&Status={0}&Page={1}", status, page);
        }

        public static string WorksAssign_Project(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Filter=Assign&Project={0}", hashID);
        }
        public static string WorksAssign_Project(int id, string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Filter=Assign&Project={0}&Page={1}", hashID, page);
        }
        public static string WorksSystem()
        {
            return String.Format("/Work/Works.html?Filter=System");
        }
        public static string WorksSystem(string page)
        {
            return String.Format("/Work/Works.html?Filter=System&Page={0}", page);
        }
        public static string WorksView()
        {
            return String.Format("/Work/Works.html?Filter=View");
        }
        public static string WorksView(string page)
        {
            return String.Format("/Work/Works.html?Filter=View&Page={0}", page);
        }
        public static string WorksView_Status(int status)
        {
            return String.Format("/Work/Works.html?Filter=View&Status={0}", status);
        }
        public static string WorksView_Status(int status, string page)
        {
            return String.Format("/Work/Works.html?Filter=View&Status={0}&Page={1}", status, page);
        }

        public static string WorksView_Project(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Filter=View&Project={0}&Page={1}", hashID);
        }
        public static string WorksView_Project(int id, string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/Works.html?Filter=View&Project={0}&Page={1}", hashID, page);
        }
        public static string AddWork()
        {
            return String.Format("/Work/EditWork.html");
        }
        public static string AddWorkSub(int idparent)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(idparent.ToString()));
            return String.Format("/Work/EditWork.html?Parent={0}", hashID);
        }
        public static string AddWorkSub(string parent)
        {
            return String.Format("/Work/EditWork.html?Parent={0}",parent);
        }
        public static string AddWork(string hashIDproject)
        {            
            return String.Format("/Work/EditWork.html?Project={0}", hashIDproject);
        }
        public static string AddWork_Text(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/EditWork.html?Text={0}", hashID);
        }
        public static string EditWork(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Work/EditWork.html?ID={0}", hashID);
        }
        #endregion
        #region Project
        public static string ProjectDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Project/ProjectDetail.html?ID={0}", hashID);
        }

        public static string Projects()
        {
            return String.Format("/Project/Projects.html");
        }
        public static string Projects(string Page)
        {
            return String.Format("/Project/Projects.html?Page={0}", Page);
        }
        public static string Projects_Search(string key)
        {
            return String.Format("/Project/Projects.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Projects_Search(string key, string page)
        {
            return String.Format("/Project/Projects.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddProject()
        {
            return String.Format("/Project/EditProject.html");
        }
        public static string EditProject(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Project/EditProject.html?ID={0}", hashID);
        }
        
        #endregion
        #region Discussion
        public static string DiscussionDetail(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/Discussion/DiscussionDetail.html?ID={0}", hashID);
        }
        public static string AddDiscussion()
        {
            return String.Format("/Discussion/AddDiscussion.html");
        }
        public static string Discussions()
        {
            return String.Format("/Discussion/Discussions.html");
        }
        public static string Discussions(string Page)
        {
            return String.Format("/Discussion/Discussions.html?Page={0}", Page);
        }
        #endregion
        #region User
        public static string AddressBook()
        {
            return String.Format("/Internal/AddressBook.html");
        }
        public static string AddressBook(string page)
        {
            return String.Format("/Internal/AddressBook.html?Page={0}", page);
        }
        public static string AddressBook_Search(string key)
        {
            return String.Format("/Internal/AddressBook.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string AddressBook_Search(string key, string page)
        {
            return String.Format("/Internal/AddressBook.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string EditUser(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/User/EditUser.html?ID={0}", hashID);
        }
        public static string AddUser()
        {
            return String.Format("/User/EditUser.html");
        }
        public static string Users()
        {
            return String.Format("/User/Users.html");
        }
        public static string Users(string Page)
        {
            return String.Format("/User/Users.html?Page={0}", Page);
        }
        public static string Users_InGroup(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/User/Users.html?IDGroup={0}", hashID);
        }
        public static string Users_InGroup(int id, string Page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/User/Users.html?IDGroup={0}&Page={1}", hashID, Page);
        }
        public static string Users_Search(string key)
        {
            return String.Format("/User/Users.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string Users_Search(string key, string page)
        {
            return String.Format("/User/Users.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string Users_Status(int status)
        {
            return String.Format("/User/Users.html?Status={0}", status);
        }
        public static string Users_Status(int status, string page)
        {
            return String.Format("/User/Users.html?Status={0}&Page={1}", status, page);
        }
        public static string UserGroups()
        {
            return String.Format("/User/UserGroups.html");
        }
        public static string UserGroups(string Page)
        {
            return String.Format("/User/UserGroups.html?Page={0}", Page);
        }
        public static string UserGroups_Search(string key)
        {
            return String.Format("/User/UserGroups.html?Key={0}", Helper.RemoveWhite(key));
        }
        public static string UserGroups_Search(string key,string page)
        {
            return String.Format("/User/UserGroups.html?Key={0}&Page={1}", Helper.RemoveWhite(key), page);
        }
        public static string AddUserGroup()
        {
            return String.Format("/User/EditUserGroup.html");
        }
        public static string AddUserGroup(int idparent)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(idparent.ToString()));
            return String.Format("/User/EditUserGroup.html?Parent={0}", hashID);
        }
        public static string EditUserGroup(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/User/EditUserGroup.html?ID={0}", hashID);
        }
        public static string SystemSetting()
        {
            return String.Format("/User/SystemSetting.html");
        }
        public static string SystemLogs()
        {
            return String.Format("/User/SystemLogs.html");
        }
        public static string SystemLogs(string page)
        {
            return String.Format("/User/SystemLogs.html?Page={0}", page);
        }
        public static string SystemLogs_OfUser(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/User/SystemLogs.html?ID={0}", hashID);
        }
        public static string SystemLogs_OfUser(int id,string page)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/User/SystemLogs.html?ID={0}&Page={1}", hashID, page);
        }
        public static string UserPermission(int id)
        {
            string hashID = HttpContext.Current.Server.UrlEncode(Encode.Encrypt(id.ToString()));
            return String.Format("/User/UserPermission.html?ID={0}", hashID);            
        }
        #endregion
    }
}
