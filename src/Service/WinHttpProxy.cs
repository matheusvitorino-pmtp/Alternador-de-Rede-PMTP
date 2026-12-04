using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace AlternadorRedePMTP.Service
{
    public static class WinHttpProxy
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WINHTTP_PROXY_INFO
        {
            public int AccessType;
            public IntPtr Proxy;
            public IntPtr ProxyBypass;
        }

        [DllImport("winhttp.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool WinHttpGetDefaultProxyConfiguration(ref WINHTTP_PROXY_INFO info);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GlobalFree(IntPtr hMem);

        public static string GetCurrent()
        {
            try
            {
                WINHTTP_PROXY_INFO info = new WINHTTP_PROXY_INFO();
                if (!WinHttpGetDefaultProxyConfiguration(ref info))
                {
                    return "Indisponivel";
                }

                try
                {
                    if (info.AccessType == 0 || info.AccessType == 1)
                    {
                        return "Direto";
                    }
                    if (info.AccessType == 2 || info.AccessType == 3)
                    {
                        string proxy = info.Proxy == IntPtr.Zero ? "" : Marshal.PtrToStringUni(info.Proxy);
                        return string.IsNullOrEmpty(proxy) ? "Proxy" : "Proxy " + proxy;
                    }
                    if (info.AccessType == 4)
                    {
                        return "Automatico";
                    }
                    return "Desconhecido";
                }
                finally
                {
                    if (info.Proxy != IntPtr.Zero)
                    {
                        GlobalFree(info.Proxy);
                    }
                    if (info.ProxyBypass != IntPtr.Zero)
                    {
                        GlobalFree(info.ProxyBypass);
                    }
                }
            }
            catch
            {
                return "Indisponivel";
            }
        }

        public static void Set(string proxyServer, string bypassList)
        {
            string arguments = "winhttp set proxy proxy-server=\"" + proxyServer + "\"";
            if (!string.IsNullOrEmpty(bypassList))
            {
                arguments += " bypass-list=\"" + bypassList + "\"";
            }
            RunNetsh(arguments);
        }

        public static void Reset()
        {
            RunNetsh("winhttp reset proxy");
        }

        private static void RunNetsh(string arguments)
        {
            string netsh = Path.Combine(Environment.SystemDirectory, "netsh.exe");
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = netsh;
            startInfo.Arguments = arguments;
            startInfo.UseShellExecute = false;
            startInfo.CreateNoWindow = true;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;

            using (Process process = Process.Start(startInfo))
            {
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                if (!process.WaitForExit(15000))
                {
                    try { process.Kill(); } catch { }
                    throw new InvalidOperationException("O netsh winhttp nao respondeu a tempo.");
                }
                if (process.ExitCode != 0)
                {
                    throw new InvalidOperationException(
                        "Falha ao configurar WinHTTP (codigo " + process.ExitCode + "). " +
                        (output + " " + error).Trim());
                }
            }
        }
    }
}
