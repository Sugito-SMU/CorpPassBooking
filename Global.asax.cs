using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Xml.Linq;
using System.Net.Mail;
using System.Collections.Generic;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.IdentityModel.Web.Configuration;
using System.Security.Cryptography;
using System.IO;
using log4net;
using Microsoft.Owin.Security.Cookies;
using Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OpenIdConnect;
using System.Net;

namespace CorporatePassBooking
{
    public class Global : System.Web.HttpApplication
    {

        protected void Application_Start(object sender, EventArgs e)
        {
 
            ServicePointManager.SecurityProtocol = SecurityProtocolType.SystemDefault;
            
        }

        protected void Session_Start(object sender, EventArgs e)
        {

        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {

        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {

        }

        protected void Application_Error(object sender, EventArgs e)
        {

            // Get the error details 
            HttpException lastErrorWrapper = Server.GetLastError() as HttpException;
            if (lastErrorWrapper != null)
            {
                if (lastErrorWrapper.GetHttpCode() != 404)
                {
                    Exception lastError = lastErrorWrapper;
                    if (lastErrorWrapper.InnerException != null)
                        lastError = lastErrorWrapper.InnerException;

                    string lastErrorTypeName = lastError.GetType().ToString();
                    string lastErrorMessage = lastError.Message;
                    string lastErrorStackTrace = lastError.StackTrace;

                    string ErrorMsgToAddress = ConfigurationManager.AppSettings["ErrorMsgToAddress"];
                    string ErrorMsgFromAddress = ConfigurationManager.AppSettings["ErrorMsgFromAddress"];
                    string Subject = ConfigurationManager.AppSettings["ErrorMsgSubject"];
                    // Create the MailMessage object 
                    MailMessage mm = new MailMessage(ErrorMsgFromAddress, ErrorMsgToAddress);
                    mm.Subject = Subject;
                    mm.IsBodyHtml = true;
                    mm.Body = string.Format(@" 
                  <html> 
                  <body> 
                  <table cellpadding=""5"" cellspacing=""0"" border=""1""> 
                  <tr> 
                  <tdtext-align: right;font-weight: bold"">URL:</td> 
                  <td>{0}</td> 
                  </tr> 
                  <tr> 
                  <tdtext-align: right;font-weight: bold"">User:</td> 
                  <td>{1}</td> 
                  </tr> 
                  <tr> 
                  <tdtext-align: right;font-weight: bold"">Exception Type:</td> 
                  <td>{2}</td> 
                  </tr> 
                  <tr> 
                  <tdtext-align: right;font-weight: bold"">Message:</td> 
                  <td>{3}</td> 
                  </tr> 
                  <tr> 
                  <tdtext-align: right;font-weight: bold"">Stack Trace:</td> 
                  <td>{4}</td> 
                  </tr>  
                  </table> 
                </body> 
                </html>",
                        Request.Url,
                        User.Identity.Name,
                        lastErrorTypeName,
                        lastErrorMessage,
                        lastErrorStackTrace.Replace(Environment.NewLine, "<br />"));


                    // Send the email 
                    SmtpClient smtp = new SmtpClient();

                    Utility.SendEmail(mm); //Temp Abbas
                }
            }
        }

        protected void Session_End(object sender, EventArgs e)
        {

        }

        protected void Application_End(object sender, EventArgs e)
        {

        }
        private void OnServiceConfigurationCreated(object sender, ServiceConfigurationCreatedEventArgs e)
        {

            List<CookieTransform> sessionTransforms = new List<CookieTransform>
            (new CookieTransform[] { new DeflateCookieTransform(), new EncryptionCookieTransform(), new SignatureCookieTransform() }
            );
            SessionSecurityTokenHandler sessionHandler = new SessionSecurityTokenHandler(sessionTransforms.AsReadOnly());
            e.ServiceConfiguration.SecurityTokenHandlers.AddOrReplace(sessionHandler);
        } 
    }

    public class CustomCookieTransform : CookieTransform
    {
        public override byte[] Decode(byte[] encoded)
        {
            try
            {
                string encryptionKey = ConfigurationManager.AppSettings["EncyptionKey"];
                byte[] decoded = DecryptToBytes(encoded, encryptionKey);
                return decoded;
            }
            catch (Exception ex)
            {
                Utility.GetLogger.Error(string.Format("CustomCookieTransform Error Occured in Decode : {0}\r\n", Convert.ToBase64String(encoded)), ex);
                throw ex;
            }
        }
        public override byte[] Encode(byte[] value)
        {
            try
            {
                string encryptionKey = ConfigurationManager.AppSettings["EncyptionKey"];
                byte[] encoded = EncryptToBytes(value, encryptionKey);
                return encoded;
            }
            catch (Exception ex)
            {
                Utility.GetLogger.Error(string.Format("CustomCookieTransform Error Occured in Encode : {0}\r\n", Convert.ToBase64String(value)), ex);
                throw ex;
            }
        }

        private byte[] EncryptToBytes(byte[] encryptData, string encryptionKey)
        {
            if (encryptData == null)
                throw new ArgumentNullException("AESCrypto", "Encryption String");

            if (encryptionKey == null || encryptionKey.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "Encryption Key");

            MemoryStream buffer = null;
            byte[] encryptedByte = null;
            RijndaelManaged rijnDeal = null;
            CryptoStream cryptoStream = null;
            try
            {
                rijnDeal = new RijndaelManaged();
                //Define encryption options
                rijnDeal.BlockSize = 128;
                rijnDeal.Padding = PaddingMode.PKCS7;
                rijnDeal.Mode = CipherMode.CBC;
                rijnDeal.KeySize = 128;
                rijnDeal.Key = Encoding.ASCII.GetBytes(encryptionKey);
                rijnDeal.IV = System.Text.Encoding.ASCII.GetBytes("0000000000000000");

                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = rijnDeal.CreateEncryptor(rijnDeal.Key, rijnDeal.IV);

                //Create Memory Stream & Encryptor
                buffer = new MemoryStream();

                cryptoStream = new CryptoStream(buffer, encryptor, CryptoStreamMode.Write);
                cryptoStream.Write(encryptData, 0, encryptData.Length);
                cryptoStream.FlushFinalBlock();
                encryptor.Dispose();

            }
            catch (Exception ex)
            {
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

                Utility.GetLogger.Error("CustomCookieTransform Error Occured in EncryptToBytes", ex);
                throw ex;
            }
            finally
            {
                encryptedByte = buffer.ToArray();
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

            }
            return encryptedByte;
        }

        private byte[] DecryptToBytes(byte[] cipherData, string encryptionkey)
        {
            if (cipherData == null || cipherData.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "cipherData");

            if (encryptionkey == null || encryptionkey.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "key");

            RijndaelManaged rijnDeal = null;
            MemoryStream buffer = null;
            CryptoStream cryptoStream = null;
            byte[] decryptedByte = null;
            try
            {
                rijnDeal = new RijndaelManaged();

                //Define encryption options
                rijnDeal.BlockSize = 128;
                rijnDeal.Padding = PaddingMode.PKCS7;
                rijnDeal.Mode = CipherMode.CBC;
                rijnDeal.KeySize = 128;
                rijnDeal.Key = Encoding.ASCII.GetBytes(encryptionkey);
                rijnDeal.IV = System.Text.Encoding.ASCII.GetBytes("0000000000000000");
                //Create Memory Stream & Decryptor
                ICryptoTransform decryptor = rijnDeal.CreateDecryptor(rijnDeal.Key, rijnDeal.IV);
                buffer = new MemoryStream();
                cryptoStream = new CryptoStream(buffer, decryptor, CryptoStreamMode.Write);
                cryptoStream.Write(cipherData, 0, cipherData.Length);
                cryptoStream.FlushFinalBlock();
                decryptor.Dispose();

            }
            catch (Exception ex)
            {
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

                Utility.GetLogger.Error("CustomCookieTransform Error Occured in DecryptToBytes", ex);
                throw ex;
            }
            finally
            {
                decryptedByte = buffer.ToArray();
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

            }
            return decryptedByte;
        }

    }

    public class EncryptionCookieTransform : CookieTransform
    {
        public override byte[] Decode(byte[] encoded)
        {
            try
            {
                string encryptionKey = ConfigurationManager.AppSettings["EncyptionKey"];
                byte[] decoded = DecryptToBytes(encoded, encryptionKey);
                return decoded;
            }
            catch (Exception ex)
            {
                Utility.GetLogger.Error(string.Format("EncryptionCookieTransform Error Occured in Decode : {0}\r\n", Convert.ToBase64String(encoded)), ex);
                throw ex;
            }
        }
        public override byte[] Encode(byte[] value)
        {
            try
            {
                string encryptionKey = ConfigurationManager.AppSettings["EncyptionKey"];
                byte[] encoded = EncryptToBytes(value, encryptionKey);
                return encoded;
            }
            catch (Exception ex)
            {
                Utility.GetLogger.Error(string.Format("EncryptionCookieTransform Error Occured in Encode : {0}\r\n", Convert.ToBase64String(value)), ex);
                throw ex;
            }
        }
        private byte[] EncryptToBytes(byte[] encryptData, string encryptionKey)
        {
            if (encryptData == null)
                throw new ArgumentNullException("AESCrypto", "Encryption String");

            if (encryptionKey == null || encryptionKey.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "Encryption Key");

            MemoryStream buffer = null;
            byte[] encryptedByte = null;
            RijndaelManaged rijnDeal = null;
            CryptoStream cryptoStream = null;
            try
            {
                rijnDeal = new RijndaelManaged();
                //Define encryption options
                rijnDeal.BlockSize = 128;
                rijnDeal.Padding = PaddingMode.PKCS7;
                rijnDeal.Mode = CipherMode.CBC;
                rijnDeal.KeySize = 128;
                rijnDeal.Key = Encoding.ASCII.GetBytes(encryptionKey);
                rijnDeal.IV = System.Text.Encoding.ASCII.GetBytes("0000000000000000");

                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = rijnDeal.CreateEncryptor(rijnDeal.Key, rijnDeal.IV);

                //Create Memory Stream & Encryptor
                buffer = new MemoryStream();

                cryptoStream = new CryptoStream(buffer, encryptor, CryptoStreamMode.Write);
                cryptoStream.Write(encryptData, 0, encryptData.Length);
                cryptoStream.FlushFinalBlock();
                encryptor.Dispose();

            }
            catch (Exception ex)
            {
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

                Utility.GetLogger.Error("EncryptionCookieTransform Error Occured in EncryptToBytes", ex);
                throw ex;
            }
            finally
            {
                encryptedByte = buffer.ToArray();
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

            }
            return encryptedByte;
        }

        private byte[] DecryptToBytes(byte[] cipherData, string encryptionkey)
        {
            if (cipherData == null || cipherData.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "cipherData");

            if (encryptionkey == null || encryptionkey.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "key");

            RijndaelManaged rijnDeal = null;
            MemoryStream buffer = null;
            CryptoStream cryptoStream = null;
            byte[] decryptedByte = null;
            try
            {
                rijnDeal = new RijndaelManaged();

                //Define encryption options
                rijnDeal.BlockSize = 128;
                rijnDeal.Padding = PaddingMode.PKCS7;
                rijnDeal.Mode = CipherMode.CBC;
                rijnDeal.KeySize = 128;
                rijnDeal.Key = Encoding.ASCII.GetBytes(encryptionkey);
                rijnDeal.IV = System.Text.Encoding.ASCII.GetBytes("0000000000000000");
                //Create Memory Stream & Decryptor
                ICryptoTransform decryptor = rijnDeal.CreateDecryptor(rijnDeal.Key, rijnDeal.IV);
                buffer = new MemoryStream();
                cryptoStream = new CryptoStream(buffer, decryptor, CryptoStreamMode.Write);
                cryptoStream.Write(cipherData, 0, cipherData.Length);
                cryptoStream.FlushFinalBlock();
                decryptor.Dispose();

            }
            catch (Exception ex)
            {
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

                Utility.GetLogger.Error("EncryptionCookieTransform Error Occured in DecryptToBytes", ex);
                throw ex;
            }
            finally
            {
                decryptedByte = buffer.ToArray();
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

            }
            return decryptedByte;
        }

    }
    public class SignatureCookieTransform : CookieTransform
    {
        public override byte[] Decode(byte[] encoded)
        {
            try
            {
                string encryptionKey = ConfigurationManager.AppSettings["EncyptionKey"];
                byte[] decoded = DecryptToBytes(encoded, encryptionKey);
                return decoded;
            }
            catch (Exception ex)
            {
                Utility.GetLogger.Error(string.Format("SignatureCookieTransform Error Occured in Decode : {0}\r\n", Convert.ToBase64String(encoded)), ex);
                throw ex;
            }
        }
        public override byte[] Encode(byte[] value)
        {
            try
            {
                string encryptionKey = ConfigurationManager.AppSettings["EncyptionKey"];
                byte[] encoded = EncryptToBytes(value, encryptionKey);
                return encoded;
            }
            catch (Exception ex)
            {
                Utility.GetLogger.Error(string.Format("SignatureCookieTransform Error Occured in Encode : {0}\r\n", Convert.ToBase64String(value)), ex);
                throw ex;
            }
        }
        private byte[] EncryptToBytes(byte[] encryptData, string encryptionKey)
        {
            if (encryptData == null)
                throw new ArgumentNullException("AESCrypto", "Encryption String");

            if (encryptionKey == null || encryptionKey.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "Encryption Key");

            MemoryStream buffer = null;
            byte[] encryptedByte = null;
            RijndaelManaged rijnDeal = null;
            CryptoStream cryptoStream = null;
            try
            {
                rijnDeal = new RijndaelManaged();
                //Define encryption options
                rijnDeal.BlockSize = 128;
                rijnDeal.Padding = PaddingMode.PKCS7;
                rijnDeal.Mode = CipherMode.CBC;
                rijnDeal.KeySize = 128;
                rijnDeal.Key = Encoding.ASCII.GetBytes(encryptionKey);
                rijnDeal.IV = System.Text.Encoding.ASCII.GetBytes("0000000000000000");

                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = rijnDeal.CreateEncryptor(rijnDeal.Key, rijnDeal.IV);

                //Create Memory Stream & Encryptor
                buffer = new MemoryStream();

                cryptoStream = new CryptoStream(buffer, encryptor, CryptoStreamMode.Write);
                cryptoStream.Write(encryptData, 0, encryptData.Length);
                cryptoStream.FlushFinalBlock();
                encryptor.Dispose();

            }
            catch (Exception ex)
            {
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

                Utility.GetLogger.Error("SignatureCookieTransform Error Occured in EncryptToBytes", ex);
                throw ex;
            }
            finally
            {
                encryptedByte = buffer.ToArray();
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }
            }
            return encryptedByte;
        }

        private byte[] DecryptToBytes(byte[] cipherData, string encryptionkey)
        {
            if (cipherData == null || cipherData.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "cipherData");

            if (encryptionkey == null || encryptionkey.Length <= 0)
                throw new ArgumentNullException("AESCrypto", "key");

            RijndaelManaged rijnDeal = null;
            MemoryStream buffer = null;
            CryptoStream cryptoStream = null;
            byte[] decryptedByte = null;
            try
            {
                rijnDeal = new RijndaelManaged();

                //Define encryption options
                rijnDeal.BlockSize = 128;
                rijnDeal.Padding = PaddingMode.PKCS7;
                rijnDeal.Mode = CipherMode.CBC;
                rijnDeal.KeySize = 128;
                rijnDeal.Key = Encoding.ASCII.GetBytes(encryptionkey);
                rijnDeal.IV = System.Text.Encoding.ASCII.GetBytes("0000000000000000");
                //Create Memory Stream & Decryptor
                ICryptoTransform decryptor = rijnDeal.CreateDecryptor(rijnDeal.Key, rijnDeal.IV);
                buffer = new MemoryStream();
                cryptoStream = new CryptoStream(buffer, decryptor, CryptoStreamMode.Write);
                cryptoStream.Write(cipherData, 0, cipherData.Length);
                cryptoStream.FlushFinalBlock();
                decryptor.Dispose();

            }
            catch (Exception ex)
            {
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

                Utility.GetLogger.Error("SignatureCookieTransform Error Occured in DecryptToBytes", ex);
                throw ex;
            }
            finally
            {
                decryptedByte = buffer.ToArray();
                if (rijnDeal != null)
                    rijnDeal.Clear();

                if (cryptoStream != null)
                {
                    cryptoStream.Close();
                    cryptoStream.Dispose();
                }
                if (buffer != null)
                {
                    buffer.Close();
                    buffer.Dispose();
                }

            }
            return decryptedByte;
        }

    }
}