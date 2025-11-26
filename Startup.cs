using CorporatePassBooking.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.OWIN;
using Microsoft.Identity.Web.TokenCacheProviders.InMemory;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OpenIdConnect;
using Owin;
using SMU.Security.DPAPI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using Microsoft.IdentityModel.Logging;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Threading.Tasks;

[assembly: OwinStartup(typeof(CorporatePassBooking.Startup))]
namespace CorporatePassBooking
{
    public class Startup
    {

    //    string OriginalFile = ConfigurationManager.AppSettings["MSALKeyFile"];
    //    string EncryptedFile = ConfigurationManager.AppSettings["EncryptedFile"];
    //    string RedirectURI = ConfigurationManager.AppSettings["RedirectURL"];
    //    string Instance = ConfigurationManager.AppSettings["Instance"];

    //    app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType);
    //        app.UseCookieAuthentication(new CookieAuthenticationOptions());


    //        //Create Encrypted File and Read data from decrypted content
    //        SecuredFileWriter.EncryptFileContent(OriginalFile, EncryptedFile);

    //        string a = SecuredFileWriter.DecryptFileContent(EncryptedFile).Trim();
    //    Dictionary<string, string> dAzureData = Helper.GetKeysFromEncryptedString(a.Trim(), ":");

    //    // Get an TokenAcquirerFactory specialized for OWIN
    //    OwinTokenAcquirerFactory owinTokenAcquirerFactory = TokenAcquirerFactory.GetDefaultInstance<OwinTokenAcquirerFactory>();
    //    owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:ClientId").Value = dAzureData["ClientId"];
    //        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:TenantId").Value = dAzureData["TenantId"];
    //        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:ClientSecret").Value = dAzureData["ClientSecret"];
    //        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:RedirectUri").Value = RedirectURI;
    //        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:Instance").Value = Instance;

    //        // Configure the web app.
    //        app.AddMicrosoftIdentityWebApp(owinTokenAcquirerFactory,
    //                                       updateOptions: options => { });
    //        // Add the services you need.
    //        owinTokenAcquirerFactory.Services
    //             .Configure<ConfidentialClientApplicationOptions>(options =>
    //             { options.RedirectUri = RedirectURI; })
    //            .AddMicrosoftGraph()
    //            .AddInMemoryTokenCaches();

    //owinTokenAcquirerFactory.Build();

    public void Configuration(IAppBuilder app)
    {
        IdentityModelEventSource.ShowPII = true;

            //string OriginalFile = ConfigurationManager.AppSettings["MSALKeyFile"];
        //string EncryptedFile = ConfigurationManager.AppSettings["MSALKeyFile"];
        string EncryptedFile = ConfigurationManager.AppSettings["EncryptedFile"];
        string RedirectURI = ConfigurationManager.AppSettings["RedirectURL"];
        string Instance = ConfigurationManager.AppSettings["Instance"];
        //string metadataFilePath = ConfigurationManager.AppSettings["OpenIdMetadataFile"];

        app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType);
        app.UseCookieAuthentication(new CookieAuthenticationOptions());

        // Create Encrypted File and Read data from decrypted content
        // SecuredFileWriter.EncryptFileContent(OriginalFile, EncryptedFile);

        string decyptedString = SecuredFileWriter.DecryptFileContent(EncryptedFile).Trim();
        Dictionary<string, string> dAzureData = GetKeysFromString(decyptedString, ":");
            //Dictionary<string, string> dAzureData = GetKeys(OriginalFile, ":");

            //// Load OpenID metadata from a local JSON file
            //string jsonMetadata = File.ReadAllText(metadataFilePath);
            //var openIdConfig = JsonConvert.DeserializeObject<OpenIdConnectConfiguration>(jsonMetadata);
            ////var openIdConfig = LoadOpenIdConfigurationAsync(metadataFilePath).GetAwaiter().GetResult();

            // Get an TokenAcquirerFactory specialized for OWIN
            OwinTokenAcquirerFactory owinTokenAcquirerFactory = TokenAcquirerFactory.GetDefaultInstance<OwinTokenAcquirerFactory>();

        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:ClientId").Value = dAzureData["ClientId"];
        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:TenantId").Value = dAzureData["TenantId"];
        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:ClientSecret").Value = dAzureData["ClientSecret"];
        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:RedirectUri").Value = RedirectURI;
        owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:Instance").Value = Instance;

            // Configure OpenID options
            //owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:Authority").Value = openIdConfig.Issuer;


            // Configure the web app
            app.AddMicrosoftIdentityWebApp(owinTokenAcquirerFactory,
                                           updateOptions: options => { });

            // Add the services you need.
            owinTokenAcquirerFactory.Services
                 .Configure<ConfidentialClientApplicationOptions>(options =>
                 { options.RedirectUri = RedirectURI; })
                .AddMicrosoftGraph()
                .AddInMemoryTokenCaches();

            owinTokenAcquirerFactory.Build();


            //////////////////////////NEW code/////////////////////////////////////////
            //app.SetDefaultSignInAsAuthenticationType(CookieAuthenticationDefaults.AuthenticationType);
            //app.UseCookieAuthentication(new CookieAuthenticationOptions());

            //// Load the OpenID metadata
            //var metadataFilePath = "path/to/your/openid-configuration.json";
            //var openIdConfig = LoadOpenIdConfigurationAsync(metadataFilePath).GetAwaiter().GetResult();

            //// Set the authority
            //var owinTokenAcquirerFactory = TokenAcquirerFactory.GetDefaultInstance<OwinTokenAcquirerFactory>();
            //owinTokenAcquirerFactory.Configuration.GetSection("AzureAD:Authority").Value = openIdConfig.Issuer;

            // Configure OpenID Connect
        //    app.UseOpenIdConnectAuthentication(new OpenIdConnectAuthenticationOptions
        //{
        //    ClientId = dAzureData["ClientId"],
        //    Authority = openIdConfig.Issuer,
        //    RedirectUri = RedirectURI,
        //    ClientSecret = dAzureData["ClientSecret"]
        //});
    }

    public static Dictionary<string, string> GetKeysFromString(string input, string separator)
     {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            string s = string.Empty;
            string[] lines = input.Split(Environment.NewLine.ToCharArray());
            foreach (string line in lines)
            {
                string[] fields = null;
                if (separator == ":")
                    fields = line.Split(':');
                else
                    fields = line.Split('=');
                if ((fields.Length == 2) && (fields[0].Trim() != string.Empty))
                {
                    keys.Add(fields[0].Trim(), fields[1].Trim());
                }
            }
            return keys;
    }
    public static Dictionary<string, string> GetKeys(string filename, string separator)
        {          
            Dictionary<string, string> keys = new Dictionary<string, string>();
            string s = string.Empty;
            using (StreamReader sr = new StreamReader(filename))
            {
                while (sr.Peek() >= 0)
                {
                    s += (char)sr.Read();
                }
            }
            string[] lines = s.Split(Environment.NewLine.ToCharArray());
            foreach (string line in lines)
            {
                string[] fields = null;
                if (separator == ":")
                    fields = line.Split(':');
                else
                    fields = line.Split('=');
                if ((fields.Length == 2) && (fields[0].Trim() != string.Empty))
                {
                    keys.Add(fields[0].Trim(), fields[1].Trim());
                }
            }
            return keys;
        }
    }
}
