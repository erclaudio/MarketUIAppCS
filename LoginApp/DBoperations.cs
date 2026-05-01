using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using System.Windows.Forms;
using Microsoft.SqlServer.Server;
using System.Globalization;
using System.Reflection;

namespace LoginApp
{
    internal class DBoperations
    {
        static string profilesPath = AppDomain.CurrentDomain.BaseDirectory + @"\Database\Profiles.json";
        static string usersPath = AppDomain.CurrentDomain.BaseDirectory + @"\Database\Users.json";
        #region Profili
        public static ResponseModel.Response_Profiles GetListProfiles()
        {
            ResponseModel.Response_Profiles responseProfiles = new ResponseModel.Response_Profiles();
            try
            {
                if (File.Exists(profilesPath))
                {
                    string infoListProfiles = File.ReadAllText(profilesPath);
                    responseProfiles.ListProfiles = JsonConvert.DeserializeObject<List<Models.Profile>>(infoListProfiles);
                    responseProfiles.Info = string.Empty;

                }
                else
                {
                    responseProfiles.ListProfiles = null;
                    responseProfiles.Info = "No profiles exist ...";
                }
            }
            catch (Exception e)
            {
                //MessageBox.Show(string.Format("Warning: {0}\n{1}",e.Message, e.StackTrace), "Reading Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                responseProfiles.ListProfiles = new List<Models.Profile>();
                responseProfiles.Info = e.Message + "\n" + e.StackTrace;
            }
            return responseProfiles;
        }

        public static void CreateProfile(Models.Profile profile, out string info)
        {            
            info = string.Empty ;
            try
            {
                if (File.Exists(profilesPath))
                {
                    string infoListProfiles = File.ReadAllText(profilesPath);
                    var readingFile = JsonConvert.DeserializeObject<List<Models.Profile>>(infoListProfiles);                    

                    var exists = readingFile.Exists(lf => lf.Type.ToLower() == profile.Type.ToLower());
                    if (exists)
                    {
                        info = $"Profile Already Exists of Type{profile.Type} ";
                    }
                    else
                    {
                        readingFile.Add(profile);
                        using (StreamWriter sw = new StreamWriter(profilesPath, false))
                        {
                            sw.WriteLine(JsonConvert.SerializeObject(readingFile));
                            sw.Close();
                        }
                    }                  
                    
                }
                
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(profilesPath));
                    File.Create(profilesPath).Close();
                    List<Models.Profile> ListProfiles = new List<Models.Profile>();
                    ListProfiles.Add(profile);
                    using (StreamWriter sw = new StreamWriter(profilesPath, false))
                    {
                        sw.WriteLine(JsonConvert.SerializeObject(ListProfiles));
                        sw.Close();
                    }                    
                }                
            }
            catch (Exception ex)
            {
               info = $"Error: {ex.Message}\n {ex.StackTrace}";
                
            }            
        }

        public static void EditProfile(Models.Profile profile, out string info)
        {
            info = string.Empty;
            try
            {
                string infoListProfiles = File.ReadAllText(profilesPath);
                var readingFile = JsonConvert.DeserializeObject<List<Models.Profile>>(infoListProfiles);

                var existing = readingFile.FirstOrDefault(lf => lf.ID == profile.ID);
                if (existing != null)
                {
                    existing.Type = profile.Type;
                    existing.Description = profile.Description;
                    using (StreamWriter sw = new StreamWriter(profilesPath, false))
                    {
                        sw.WriteLine(JsonConvert.SerializeObject(readingFile));
                        sw.Close();
                    }
                }
                else
                {
                    info = "Profile not found";
                }
            }
            catch (Exception ex)
            {
                info = $"Error: {ex.Message}\n{ex.StackTrace}";
            }
        }

        public static void DeleteProfile(int id, out string info)
        {
            info = string.Empty;
            try
            {
                string infoListProfiles = File.ReadAllText(profilesPath);
                var readingFile = JsonConvert.DeserializeObject<List<Models.Profile>>(infoListProfiles);

                var existing = readingFile.FirstOrDefault(lf => lf.ID == id);
                if (existing != null)
                {
                    readingFile.Remove(existing);
                    using (StreamWriter sw = new StreamWriter(profilesPath, false))
                    {
                        sw.WriteLine(JsonConvert.SerializeObject(readingFile));
                        sw.Close();
                    }
                }
                else
                {
                    info = "Profile not found";
                }
            }
            catch (Exception ex)
            {
                info = $"Error: {ex.Message}\n{ex.StackTrace}";
            }
        }
        public static int GetProfileId()
        {
            int Id = 0;
            if (File.Exists(profilesPath))
            {
                string infoListProfiles = File.ReadAllText(profilesPath);
                List<Models.Profile> list = JsonConvert.DeserializeObject<List<Models.Profile>>(infoListProfiles);
                if (File.Exists(profilesPath) && list!=null && list.Count > 0)
                    Id = list.Max(l => l.ID);
            }
            return Id + 1;
        }

        #endregion

        #region Store
        public static ResponseModel.Response_Products GetListProducts()
        {
            // TODO: implement this method following the same pattern as GetListProfiles
            throw new NotImplementedException();
        }

        public static void CreateProduct(Models.Product product, out string info)
        {
            // TODO: implement this method following the same pattern as CreateProfile
            throw new NotImplementedException();
        }

        public static void EditProduct(Models.Product product, out string info)
        {
            // TODO: implement this method following the same pattern as EditProfile
            throw new NotImplementedException();
        }

        public static void DeleteProduct(int id, out string info)
        {
            // TODO: implement this method following the same pattern as DeleteProfile
            throw new NotImplementedException();
        }

        #endregion
    }
}
