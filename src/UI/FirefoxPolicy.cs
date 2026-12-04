using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AlternadorRedePMTP.UI
{
    public static class FirefoxPolicy
    {
        public static string Configure()
        {
            List<string> candidates = new List<string>();
            string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

            if (!string.IsNullOrEmpty(programFiles))
            {
                candidates.Add(Path.Combine(programFiles, "Mozilla Firefox", "distribution", "policies.json"));
            }
            if (!string.IsNullOrEmpty(programFilesX86))
            {
                candidates.Add(Path.Combine(programFilesX86, "Mozilla Firefox", "distribution", "policies.json"));
            }

            string target = null;
            foreach (string candidate in candidates)
            {
                string directory = Path.GetDirectoryName(candidate);
                if (Directory.Exists(Path.GetDirectoryName(directory)) || Directory.Exists(directory))
                {
                    target = candidate;
                    break;
                }
            }

            if (target == null)
            {
                return "Firefox nao encontrado em Program Files. Configure manualmente para usar o proxy do sistema.";
            }

            Directory.CreateDirectory(Path.GetDirectoryName(target));

            if (File.Exists(target))
            {
                string backup = target + ".bak";
                if (!File.Exists(backup))
                {
                    File.Copy(target, backup);
                }
            }

            Dictionary<string, object> root = null;
            if (File.Exists(target))
            {
                try
                {
                    root = JsonHelper.Deserialize<Dictionary<string, object>>(File.ReadAllText(target, Encoding.UTF8));
                }
                catch
                {
                    root = null;
                }
            }
            if (root == null)
            {
                root = new Dictionary<string, object>();
            }

            Dictionary<string, object> policies;
            object policiesObject;
            if (root.TryGetValue("policies", out policiesObject) && policiesObject is Dictionary<string, object>)
            {
                policies = (Dictionary<string, object>)policiesObject;
            }
            else
            {
                policies = new Dictionary<string, object>();
                root["policies"] = policies;
            }

            Dictionary<string, object> proxy = new Dictionary<string, object>();
            proxy["Mode"] = "system";
            policies["ProxySettings"] = proxy;

            File.WriteAllText(target, JsonHelper.Serialize(root), new UTF8Encoding(false));
            return "Firefox configurado para usar o proxy do sistema.\r\n\r\nArquivo:\r\n" + target +
                   "\r\n\r\nFeche e abra o Firefox para aplicar.";
        }
    }
}
