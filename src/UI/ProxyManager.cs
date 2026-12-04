using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace AlternadorRedePMTP.UI
{
    public static class ProxyManager
    {
        private const string InternetSettingsPath =
            @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";

        [DllImport("wininet.dll", SetLastError = true)]
        private static extern bool InternetSetOption(
            IntPtr hInternet,
            int dwOption,
            IntPtr lpBuffer,
            int dwBufferLength);

        private const int INTERNET_OPTION_SETTINGS_CHANGED = 39;
        private const int INTERNET_OPTION_REFRESH = 37;

        public static void Apply(ProfileInfo profile)
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(InternetSettingsPath, true))
            {
                if (key == null)
                {
                    throw new InvalidOperationException("Nao foi possivel abrir as configuracoes de internet do usuario.");
                }

                if (profile.ProxyEnabled)
                {
                    key.SetValue("ProxyEnable", 1, RegistryValueKind.DWord);
                    key.SetValue("ProxyServer", profile.ProxyServer ?? "", RegistryValueKind.String);
                    key.SetValue("ProxyOverride", profile.ProxyBypass ?? "", RegistryValueKind.String);
                    key.DeleteValue("AutoConfigURL", false);
                    key.SetValue("AutoDetect", 0, RegistryValueKind.DWord);
                }
                else
                {
                    key.SetValue("ProxyEnable", 0, RegistryValueKind.DWord);
                    key.DeleteValue("ProxyServer", false);
                    key.DeleteValue("ProxyOverride", false);
                    key.DeleteValue("AutoConfigURL", false);
                    key.SetValue("AutoDetect", 0, RegistryValueKind.DWord);
                }
            }

            InternetSetOption(IntPtr.Zero, INTERNET_OPTION_SETTINGS_CHANGED, IntPtr.Zero, 0);
            InternetSetOption(IntPtr.Zero, INTERNET_OPTION_REFRESH, IntPtr.Zero, 0);
        }

        public static string GetSummary()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(InternetSettingsPath, false))
                {
                    if (key == null)
                    {
                        return "Indisponivel";
                    }

                    object enabled = key.GetValue("ProxyEnable");
                    object server = key.GetValue("ProxyServer");
                    bool isEnabled = enabled != null && Convert.ToInt32(enabled) != 0;

                    if (!isEnabled)
                    {
                        return "Desligado";
                    }
                    return server == null ? "Ligado" : "Ligado (" + server + ")";
                }
            }
            catch
            {
                return "Indisponivel";
            }
        }
    }
}
