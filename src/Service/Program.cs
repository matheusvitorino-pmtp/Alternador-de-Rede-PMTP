using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.ServiceProcess;

namespace AlternadorRedePMTP.Service
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            if (args.Length > 0 && string.Equals(args[0], "--console", StringComparison.OrdinalIgnoreCase))
            {
                RunConsole();
                return;
            }

            if (args.Length > 0 && string.Equals(args[0], "--diagnose", StringComparison.OrdinalIgnoreCase))
            {
                RunDiagnose();
                return;
            }

            ServiceBase.Run(new ServiceHost());
        }

        private static void RunConsole()
        {
            Console.WriteLine("Alternador de Rede PMTP - servico em modo console");
            Console.WriteLine("Pressione ENTER para encerrar.");
            Console.WriteLine();

            PipeServer server = new PipeServer();
            server.Start();

            try
            {
                Console.ReadLine();
            }
            finally
            {
                server.Stop();
            }
        }

        private static void RunDiagnose()
        {
            Console.WriteLine("Alternador de Rede PMTP - diagnostico");
            Console.WriteLine("Config: " + AppConfig.ConfigPath);
            Console.WriteLine("Logs:   " + AppConfig.LogDirectory);
            Console.WriteLine();

            try
            {
                AppConfig config = AppConfig.Load();
                if (config == null)
                {
                    Console.WriteLine("Configuracao: NAO ENCONTRADA");
                    return;
                }

                Console.WriteLine("ConfigVersion: " + config.ConfigVersion);
                List<string> errors = config.Validate();
                if (errors.Count > 0)
                {
                    Console.WriteLine("Validacao: " + errors.Count + " erro(s)");
                    foreach (string error in errors)
                    {
                        Console.WriteLine("  - " + error);
                    }
                }
                else
                {
                    Console.WriteLine("Validacao: OK");
                }

                foreach (NetworkProfile profile in config.Profiles)
                {
                    Console.WriteLine();
                    Console.WriteLine("Perfil: " + profile.Name + " (" + profile.Id + ")");
                    Console.WriteLine("  Modo: " + profile.ModeDisplay);
                    Console.WriteLine("  IP: " + profile.Ip + " / " + profile.Mask + " / gw " + profile.Gateway);
                    Console.WriteLine("  Proxy: " + (profile.ProxyEnabled ? profile.ProxyServer : "desligado"));

                    string error;
                    NetworkInterface nic = AdapterSelector.Select(profile, out error);
                    Console.WriteLine("  Adaptador: " + (nic == null ? "ERRO: " + error : nic.Name + " - " + nic.Description));
                    Console.WriteLine("  WMI: " + NetworkApplier.Inspect(profile));
                }

                Console.WriteLine();
                ServiceStatus status = StatusProvider.GetStatus(config);
                Console.WriteLine("Status atual:");
                Console.WriteLine("  Perfil: " + status.CurrentProfileName);
                Console.WriteLine("  IP: " + status.Ip);
                Console.WriteLine("  DHCP: " + status.DhcpEnabled);
                Console.WriteLine("  WinHTTP: " + status.WinHttpProxy);
            }
            catch (Exception exception)
            {
                Console.WriteLine("ERRO: " + exception);
            }
        }
    }
}
