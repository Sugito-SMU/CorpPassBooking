using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CorporatePassBooking
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated)
            {
                if(Page.IsPostBack)
                {
                    login_Click(btnLogin, EventArgs.Empty);
                }
                
                

            }
        }
        protected void login_Click(object sender, EventArgs e)
        {
            if (!Request.IsAuthenticated)
            {
                // HttpContext.Current.GetOwinContext().Authentication.Challenge();
               
                HttpContext.Current.GetOwinContext().Authentication.Challenge(
                    new AuthenticationProperties { RedirectUri = "/Login.aspx" },
                    OpenIdConnectAuthenticationDefaults.AuthenticationType);
                //Response.Redirect("Login.aspx");



            }
            else
            {
                var userClaims = User.Identity as System.Security.Claims.ClaimsIdentity;

                // You get the user’s first and last name below:

                lblName.Text = userClaims?.FindFirst("name")?.Value;
                string Claimname = userClaims?.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value.Replace("live.com#", "");
                    Session["Username"] = Claimname;
                 Response.Redirect("Default.aspx");

            }
        }

        protected void Unnamed_LoggingOut(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated)
            {
               // ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                Context.GetOwinContext().Authentication.SignOut(OpenIdConnectAuthenticationDefaults.AuthenticationType, CookieAuthenticationDefaults.AuthenticationType);

            }
        }

    }
}