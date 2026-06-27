using System;
using System.Collections.Generic;
using System.Web;
using System.Net;
using System.Net.Mail;

/// <summary>
/// Summary description for SendMail
/// </summary>
public class SendMail
{
	public static bool SendMail1(string title,string content,string mailto)
    {
        MailMessage mail = new MailMessage();
        mail.From = new MailAddress("no-reply@nongnghiepso.com", "Bạn có (1) thông báo mới | My Office - Văn phòng Online của bạn!");
        mail.To.Add(mailto);
        //mail.Bcc.Add(new MailAddress("tran.sang.ntg@gmail.com"));
        mail.Subject = title;
        mail.IsBodyHtml = true;
        mail.Body = content;

        SmtpClient smtp = new SmtpClient();
        try
        {            
            smtp.Host = "zmhn062301.onemail.vn";
            smtp.Port = 25;
            smtp.EnableSsl = false;
            smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential("no-reply@nongnghiepso.com", "Nongnghiepso@2016");
            //smtp.Send(mail);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}