using MailKit.Net.Smtp;
using MimeKit;
using myProjectStartCore.Data;
using myProjectStartCore.Models;

namespace myProjectStartCore.AppsCore
{
    public static class CodeEmailService
    {
        public static string SendEmail(AppDbContext db, string emailFrom, string emailTo,
                                     string emailCc, string emailBcc, string subject, string body)
        {
            var msg = new AppEmail();
            msg.EmailFrom = emailFrom;
            msg.EmailFromName = emailFrom;
            msg.EmailFromTo = emailTo;
            msg.EmailFromCC = emailCc;
            msg.EmailFromCCN = emailBcc;
            msg.EmailSubject = subject;
            msg.EmailBody = body;
            msg.EmailSent = false;
            msg.Inserted = DateTime.Now;
            msg.InsertedBy = MySession.Current?.Username ?? "system";
            msg.Modified = DateTime.Now;
            msg.ModifiedBy = MySession.Current?.Username ?? "system";
            db.AppEmail.Add(msg);
            db.SaveChanges();
            try
            {
                var app = db.App.First();
                if (string.IsNullOrEmpty(app.SmtpServer) || app.SmtpPort == null)
                {
                    msg.EmailSent = false;
                    msg.EmailErrors = "SMTP server not configured";
                    msg.Modified = DateTime.Now;
                    msg.ModifiedBy = MySession.Current?.Username ?? "system";
                    db.SaveChanges();
                    return "SMTP server not configured";
                }

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(emailFrom, emailFrom));
                message.To.Add(new MailboxAddress(emailTo, emailTo));
                if (!string.IsNullOrEmpty(emailCc)) message.Cc.Add(new MailboxAddress(emailCc, emailCc));
                if (!string.IsNullOrEmpty(emailBcc)) message.Bcc.Add(new MailboxAddress(emailBcc, emailBcc));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder();
                var emailBody = app.EmailTemplate?.Replace("#BODY", body) ?? body;
                bodyBuilder.HtmlBody = emailBody;
                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    client.Connect(app.SmtpServer, app.SmtpPort.Value, false);
                    if (!string.IsNullOrEmpty(app.SmtpUsername) && !string.IsNullOrEmpty(app.SmtpPassword))
                    {
                        client.Authenticate(app.SmtpUsername, app.SmtpPassword);
                    }
                    client.Send(message);
                    client.Disconnect(true);
                }

                msg.EmailSent = true;
                msg.EmailSentTime = DateTime.Now;
                msg.Modified = DateTime.Now;
                msg.ModifiedBy = MySession.Current?.Username ?? "system";
                db.SaveChanges();
                return "OK";
            }
            catch (Exception ex)
            {
                msg.EmailSent = false;
                msg.EmailErrors = ex.Message;
                msg.Modified = DateTime.Now;
                msg.ModifiedBy = MySession.Current?.Username ?? "system";
                db.SaveChanges();
                return ex.Message;
            }
        }

        public static string SendEmail_Attachment(AppDbContext db, string emailFrom, string emailTo, string emailCC, string subject, string body, List<AppEmailAttachment> filenames)
        {
            //TODO : Gestione Email
            return "";
        }
    }
}
