using DVLD_Business;
using Microsoft.Win32;
using System;

namespace DVLD
{
    public class clsGlobal
    {
        private static string _KeyPath = @"HKEY_CURRENT_USER\Software\DVLD";
        
        public static clsUser CurrentUser { get; set; }


        public static bool SaveCredtialsToRegistery(string Username, string Password)
        {
            try
            {
                Registry.SetValue(_KeyPath, "Username", Username);
                Registry.SetValue(_KeyPath, "Password", Password);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool GetStoredCredentials(ref string Username, ref string Password)
        {
            try
            {
                Username = Registry.GetValue(_KeyPath, "Username", null) as string;
                Password = Registry.GetValue(_KeyPath, "Password", null) as string;

                return !string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Password);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static void ClearStoredCredentials()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\DVLD", true))
                {
                    if (key != null)
                    {
                        key.DeleteValue("Username", false);
                        key.DeleteValue("Password", false);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

    }
}
