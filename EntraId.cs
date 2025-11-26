using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using log4net;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace CorporatePassBooking
{
   
    public class EntraId
    {
        private string[] claimnameArr;
        private string Claimname;
        private string[] usernameArr;
        private string username;

       public string GetEntraUserId(HttpRequest request, System.Web.UI.Page page)
       {
        if (!request.IsAuthenticated)
        {
                Utility.GetLogger.Info("GetEntraUserId");

               string RedirectURI = System.Configuration.ConfigurationManager.AppSettings["RedirectURL"];
            HttpContext.Current.GetOwinContext().Authentication.Challenge(
                new AuthenticationProperties { RedirectUri = RedirectURI },
                OpenIdConnectAuthenticationDefaults.AuthenticationType);
                page.Response.End();

        }
        else
        {                
                    var userClaims = page.User.Identity as System.Security.Claims.ClaimsIdentity;

                    // Get the ClaimsIdentity from User.Identity

                    // You get the user’s first and last name below:

                    string Claimname = userClaims?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value.Replace("live.com#", "");
                    if (!string.IsNullOrEmpty(Claimname))
                    {
                        claimnameArr = Claimname.Split('@');
                        if (claimnameArr.Length > 0)
                        {
                            username = claimnameArr[0];
                        }
                        Utility.GetLogger.Info("Step 3: username " + username);
                        if (IsValidUserID(username))
                        {
                            Utility.GetLogger.Info("Step 4: IsValidUserID(username) " + IsValidUserID(username));
                           
                        }
                    }
              

            }
            return username;
         
       }

        public static bool IsValidUserID(string userID)
        {
            Regex _ReUserID = new Regex("^[a-zA-Z0-9\x2E\x5F]+$");
            if (_ReUserID.IsMatch(userID))
                return true;
            else
                throw new ArgumentException("Invalid user ID format");
        }

    }

}