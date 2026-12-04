using System;
using System.IO;
using System.Text;

namespace AlternadorRedePMTP.Service
{
    public class AppState
    {
        public string ProfileId { get; set; }
        public string ProfileName { get; set; }
        public DateTime AppliedAt { get; set; }
        public string UserName { get; set; }
    }

    public static class StateStore
    {
        public static AppState Load()
        {
            try
            {
                if (!File.Exists(AppConfig.StatePath))
                {
                    return null;
                }

                string json = File.ReadAllText(AppConfig.StatePath, Encoding.UTF8);
                return JsonHelper.Deserialize<AppState>(json);
            }
            catch
            {
                return null;
            }
        }

        public static void Save(AppState state)
        {
            try
            {
                Directory.CreateDirectory(AppConfig.DataDirectory);
                string json = JsonHelper.Serialize(state);
                string tempPath = AppConfig.StatePath + ".tmp";
                File.WriteAllText(tempPath, json, new UTF8Encoding(false));

                if (File.Exists(AppConfig.StatePath))
                {
                    try
                    {
                        File.Replace(tempPath, AppConfig.StatePath, null);
                    }
                    catch
                    {
                        File.Copy(tempPath, AppConfig.StatePath, true);
                        File.Delete(tempPath);
                    }
                }
                else
                {
                    File.Move(tempPath, AppConfig.StatePath);
                }
            }
            catch (Exception exception)
            {
                Logger.Error("Falha ao salvar estado", exception);
            }
        }
    }
}
