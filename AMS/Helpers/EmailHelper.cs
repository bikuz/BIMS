using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace AMS.Helpers
{
    public class EmailHelper
    {
        public static bool Send(string to, string subject, string body, bool isBodyHtml)
        {
            var isSuccess = false;

            try
            {
                string from = "bikuzsmtp@gmail.com";
                string pass = "smtp@123";

                var smtp = new SmtpClient("smtp.gmail.com");

                //smtp.Port = 587; // Gmail can use ports 25, 465 & 587; but must be 25 for medium trust environment.

                smtp.Port = 587;// 2096; 
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(from, pass);

                var msg = new MailMessage(from, to, subject, body);
                msg.IsBodyHtml = isBodyHtml;

                smtp.Send(msg);
                isSuccess = true;
            }
            catch (Exception ex)
            {
                //Log exception
                Debug.Write(ex.Message);
            }

            return isSuccess;
        }

        public async static Task SendAsync(string to, string subject, string body, bool isBodyHtml)
        {
            try
            {

                //string from = "bikuzsmtp @gmail.com";
                //string pass = "smtp@123";

                //smtp.Port = 587; // Gmail can use ports 25, 465 & 587; but must be 25 for medium trust environment.
                //smtp.EnableSsl = true;
                //smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                //smtp.UseDefaultCredentials = false;
                //smtp.Credentials = new NetworkCredential(from, pass);

                //var msg = new MailMessage(from, to, subject, body);
                //msg.IsBodyHtml = isBodyHtml;

                string from = "bikuzsmtp@gmail.com";
                string pass = "smtp@123";

                var smtp = new SmtpClient("smtp.gmail.com");

                smtp.Port = 587;// 2096;
                smtp.EnableSsl = true;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(from, pass);

                var msg = new MailMessage(from, to, subject, body);
                msg.IsBodyHtml = isBodyHtml;

                await smtp.SendMailAsync(msg);
                // isSuccess = true;
            }
            catch (Exception ex)
            {
                //Log exception
                Debug.Write(ex.Message);
            }
        }

        public static bool IsValidEmail(string email)
        {
            // Return true if strIn is in valid e-mail format.
            var v = Regex.IsMatch(email, @"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");

            if (v)
            {
                try
                {
                    var addr = new System.Net.Mail.MailAddress(email);
                    return addr.Address == email;
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }
    }
}