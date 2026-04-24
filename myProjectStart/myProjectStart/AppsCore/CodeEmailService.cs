using myProjectStart.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace AppsCore
{
    class CodeEmailService
    {
        public static string SendEmail(string email_From, string email_To,
                                     string email_Cc, string email_Bcc, string subject, string body)
        {
            using (var db = new dbContext())
            {
                var msg = new AppEmail();
                msg.EmailFrom = email_From;
                msg.EmailFromName = email_From;
                msg.EmailFromTo = email_To;
                msg.EmailFromCC = email_Cc;
                msg.EmailFromCCN = email_Bcc;
                msg.EmailSubject = subject;
                msg.EmailBody = body;
                msg.EmailSent = false;
                msg.Inserted = DateTime.Now;
                msg.InsertedBy = mySession.Current.Username;
                msg.Modified = DateTime.Now;
                msg.ModifiedBy = mySession.Current.Username;
                db.AppEmail.Add(msg);
                db.SaveChanges();
                try
                {
                    var app = db.App.First();
                    MailMessage mail = new MailMessage();
                    mail.IsBodyHtml = true;
                    SmtpClient SmtpServer = new SmtpClient(app.SmtpServer);

                    mail.From = new MailAddress(email_From);
                    mail.To.Add(email_To);
                    if (email_Cc != "") mail.CC.Add(email_Cc);
                    if (email_Bcc != "") mail.Bcc.Add(email_Bcc);
                    mail.Subject = subject;
                    mail.Body = app.EmailTemplate.Replace("#BODY", body);

                    SmtpServer.Port = app.SmtpPort.Value;
                    SmtpServer.Credentials = new System.Net.NetworkCredential(app.SmtpUsername, app.SmtpPassword);
                    SmtpServer.EnableSsl = false;
                    SmtpServer.Send(mail);
                    
                    msg.EmailSent = true;
                    msg.EmailSentTime = DateTime.Now;
                    msg.Modified = DateTime.Now;
                    msg.ModifiedBy = mySession.Current.Username;
                    db.SaveChanges();
                    return "OK";
                }
                catch(Exception ex)
                {
                    msg.EmailSent = false;
                    msg.EmailErrors = ex.Message;
                    msg.Modified = DateTime.Now;
                    msg.ModifiedBy = mySession.Current.Username;
                    db.SaveChanges();
                    return ex.Message;
                }

            }
        }


        public static string SendEmail_Attachment(string emailFrom, string emailTo, string emailCC, string subject, string body, List<AppEmailAttachment> Filenames)
        {
            //TODO : Gestione Email
            return "";
        }

    }
}
