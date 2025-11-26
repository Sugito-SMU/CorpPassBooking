using System;
using System.Configuration;
using Microsoft.IdentityModel.Claims;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Collections;
using System.Collections.Generic;
using log4net;




namespace CorporatePassBooking
{
    public static class Utility
    {
        public static void SendEmail(MailMessage mm)
        {
            int maxTry = 5;
            SmtpClient smtp = new SmtpClient();
            for (int i = 0; i < 5; i++)
            {
                try
                {
                    smtp.Send(mm);
                    i = maxTry;
                }
                catch (Exception ex)
                {
                    if (i == maxTry - 1)
                        throw ex;
                    Thread.Sleep(500);
                }
            }
            mm.Dispose();
        }


        public static string GetRandomString(int strength)
        {
            RNGCryptoServiceProvider Gen = new RNGCryptoServiceProvider();
            byte[] rnd = new byte[strength];
            Gen.GetBytes(rnd);
            string str = Convert.ToBase64String(rnd).Replace("+", "").Replace("=", "").Replace("/", "");
            return str;
        }

        public static string GetSessionRandomKey()
        {
            string key = (string)HttpContext.Current.Session["SessionRandomKey"];
            if (string.IsNullOrEmpty(key))
            {
                key = GetRandomString(64);
                HttpContext.Current.Session["SessionRandomKey"] = key;
            }
            return key;
        }
        /*
        public static string GetUserId()
        {
            string userId = AdfsSsoNet35.Helper.GetUserId();
            return userId;

        }
        */
        static ICollection _log4netConfiguration = null;
        static ILog _logger = null;

        public static ILog GetLogger
        {
            get
            {
                if (_log4netConfiguration == null)
                {
                    _log4netConfiguration = log4net.Config.XmlConfigurator.Configure();
                    _logger = LogManager.GetLogger("Logger");
                }
                return _logger;
            }
        }
       

    }
}
