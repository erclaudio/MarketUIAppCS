using LoginApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LoginApp;

internal class DBoperations
{
    static string profilePath = AppDomain.CurrentDomain.BaseDirectory + @"\Database\Profili.json";
    static string userPath = AppDomain.CurrentDomain.BaseDirectory + @"\Database\Utenti.json";

    #region Profile
    public static ResponseProfile GetProfileList()
    {
        ResponseProfile responseProfile = new ResponseProfile();
        try
        {
            if (File.Exists(profilePath))
            {
                string infoProfileList = File.ReadAllText(profilePath);
                responseProfile.Profiles = JsonConvert.DeserializeObject<List<Profile>>(infoProfileList);
                responseProfile.Info = string.Empty;

            }
            else
            {
                responseProfile.Profiles = null;
                responseProfile.Info = "No profile exists ...";
            }
        }
        catch (Exception e)
        {
            //MessageBox.Show(string.Format("Attention: {0}\n{1}",e.Message, e.StackTrace), "Read error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            responseProfile.Profiles = new List<Profile>();
            responseProfile.Info = e.Message + "\n" + e.StackTrace;
        }
        return responseProfile;
    }

    public static void CreateProfile(Profile profile, out string info)
    {            
        info = string.Empty ;
        try
        {
            if (File.Exists(profilePath))
            {
                string infoProfileList = File.ReadAllText(profilePath);
                var readFile = JsonConvert.DeserializeObject<List<Profile>>(infoProfileList);                    

                var exists = readFile.Exists(lf => lf.Type.ToLower() == profile.Type.ToLower());
                if (exists)
                {
                    info = $"Profile Already Exists of Type{profile.Type} ";
                }
                else
                {
                    readFile.Add(profile);
                    using (StreamWriter sw = new StreamWriter(profilePath, false))
                    {
                        sw.WriteLine(JsonConvert.SerializeObject(readFile));
                        sw.Close();
                    }
                }                  
                
            }
            
            else
            {
                if (!Directory.Exists(Path.GetDirectoryName(profilePath)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(profilePath));
                }

                File.Create(profilePath).Close();
                List<Profile> profileList = new List<Profile>();
                profileList.Add(profile);
                using (StreamWriter sw = new StreamWriter(profilePath, false))
                {
                    sw.WriteLine(JsonConvert.SerializeObject(profileList));
                    sw.Close();
                }                    
            }                
        }
        catch (Exception ex)
        {
           info = $"Errore: {ex.Message}\n {ex.StackTrace}";
            
        }            
    }

    public static int GetProfileId()
    {
        int Id = 0;
        if (File.Exists(profilePath))
        {
            string infoProfileList = File.ReadAllText(profilePath);
            List<Profile> profileList = JsonConvert.DeserializeObject<List<Profile>>(infoProfileList);
            Id = profileList.Max(l => l.ID + 1);
        }
        return Id + 1;
    }

    #endregion
}
