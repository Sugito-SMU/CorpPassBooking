using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CorporatePassBooking.Common
{
    public static class Helper
    {

        public static Dictionary<string, string> GetKeysFromEncryptedString(string encryptedString, string separator)
        {
            Dictionary<string, string> keys = new Dictionary<string, string>();
            string s = string.Empty;
            string[] lines = encryptedString.Split(Environment.NewLine.ToCharArray());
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