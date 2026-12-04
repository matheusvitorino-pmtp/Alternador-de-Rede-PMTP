using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace AlternadorRedePMTP.Service
{
    internal static class ShortcutHelper
    {
        public static void EnsureCommonShortcuts()
        {
            try
            {
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string target = Path.Combine(baseDirectory, "AlternadorRedePMTP.exe");
                if (!File.Exists(target))
                {
                    return;
                }

                string programs = Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms);
                if (!string.IsNullOrEmpty(programs))
                {
                    string folder = Path.Combine(programs, "Alternador de Rede PMTP");
                    Directory.CreateDirectory(folder);
                    CreateShortcut(
                        Path.Combine(folder, "Alternador de Rede PMTP.lnk"),
                        target,
                        baseDirectory,
                        Path.Combine(baseDirectory, "brasao.ico"));
                }

                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
                if (!string.IsNullOrEmpty(desktop))
                {
                    CreateShortcut(
                        Path.Combine(desktop, "Alternador de Rede PMTP.lnk"),
                        target,
                        baseDirectory,
                        Path.Combine(baseDirectory, "brasao.ico"));
                }
            }
            catch (Exception exception)
            {
                Logger.Error("Falha ao criar atalhos", exception);
            }
        }

        private static void CreateShortcut(string shortcutPath, string target, string workingDirectory, string iconPath)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null)
            {
                return;
            }

            object shell = null;
            object shortcut = null;
            try
            {
                shell = Activator.CreateInstance(shellType);
                shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { shortcutPath });

                Type shortcutType = shortcut.GetType();
                shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { target });
                shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workingDirectory });
                shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { "Alterna entre a rede da Prefeitura e a rede de casa" });
                if (File.Exists(iconPath))
                {
                    shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { iconPath + ",0" });
                }
                shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
                Logger.Info("Atalho criado: " + shortcutPath);
            }
            catch (Exception exception)
            {
                Logger.Error("Falha ao criar atalho " + shortcutPath, exception);
            }
            finally
            {
                if (shortcut != null && Marshal.IsComObject(shortcut))
                {
                    Marshal.ReleaseComObject(shortcut);
                }
                if (shell != null && Marshal.IsComObject(shell))
                {
                    Marshal.ReleaseComObject(shell);
                }
            }
        }
    }
}
