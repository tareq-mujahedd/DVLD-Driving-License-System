using DVLD_Buisness;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace DVLD.Classes
{
    internal static  class clsGlobal
    {
        public static clsUser CurrentUser;

        
        

        
        

        



        


        
        
        
        

        


        


        
        

        

        
        
        
        
        
        
        
        

        

        
        

        
        

        


        


        
        

        
        

        
        
        
        
        

        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        


        public static bool RememberUsernameAndPassword(string Username, string Password)
        {


            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";

            try
            {
                Registry.SetValue(keyPath, "Username", Username, RegistryValueKind.String);
                Registry.SetValue(keyPath, "Password", Password, RegistryValueKind.String);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;

            }


        }


        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD";

            try
            {
                string UserNameValue = Registry.GetValue(keyPath, "UserName", null) as string;
                string PasswordValue = Registry.GetValue(keyPath, "Password", null) as string;

                if (UserNameValue != null && PasswordValue != null)
                {
                    Username = UserNameValue;
                    Password = PasswordValue;
                    return true;
                }

                return false;

            }

            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }


        public static void RegisterEventLog(string message, EventLogEntryType type)
        {
            string sourceName = "DVLDApp";



            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
            }

            EventLog.WriteEntry(sourceName, message, type);

        }
    }
}
