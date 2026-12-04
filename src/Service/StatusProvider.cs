using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Reflection;

namespace AlternadorRedePMTP.Service
{
    public static class StatusProvider
    {
        public static ServiceStatus GetStatus(AppConfig config)
        {
            ServiceStatus status = new ServiceStatus();
            status.ComputerName = Environment.MachineName;
            status.ServiceVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();
            status.ConfigVersion = config == null ? "0" : config.ConfigVersion.ToString();
            status.ConfigPath = AppConfig.ConfigPath;
            status.LogPath = AppConfig.LogDirectory;

            AppState state = StateStore.Load();
            if (state != null)
            {
                status.CurrentProfileId = state.ProfileId;
                status.LastApplied = state.AppliedAt.ToString("dd/MM/yyyy HH:mm");
                if (config != null)
                {
                    NetworkProfile profile = config.Find(state.ProfileId);
                    if (profile != null)
                    {
                        status.CurrentProfileName = profile.Name;
                    }
                }
            }

            NetworkInterface nic = AdapterSelector.SelectPrimary();
            if (nic != null)
            {
                status.AdapterName = nic.Name;
                status.AdapterDescription = nic.Description;

                try
                {
                    IPInterfaceProperties properties = nic.GetIPProperties();
                    List<string> ipAddresses = properties.UnicastAddresses
                        .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                        .Select(a => a.Address.ToString())
                        .ToList();
                    List<string> masks = properties.UnicastAddresses
                        .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork && a.IPv4Mask != null)
                        .Select(a => a.IPv4Mask.ToString())
                        .ToList();
                    List<string> gateways = properties.GatewayAddresses
                        .Where(g => g.Address != null && g.Address.AddressFamily == AddressFamily.InterNetwork)
                        .Select(g => g.Address.ToString())
                        .ToList();
                    List<string> dns = properties.DnsAddresses
                        .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                        .Select(a => a.ToString())
                        .ToList();

                    status.Ip = string.Join(", ", ipAddresses.ToArray());
                    status.Mask = string.Join(", ", masks.ToArray());
                    status.Gateway = string.Join(", ", gateways.ToArray());
                    status.Dns = string.Join(", ", dns.ToArray());

                    int index = NetworkInfo.GetIPv4Index(nic);
                    bool? dhcp = NetworkInfo.IsDhcpEnabled(index);
                    status.DhcpEnabled = dhcp.HasValue ? (dhcp.Value ? "Sim" : "Nao") : "?";

                    if (config != null && state == null)
                    {
                        InferProfile(status, config, ipAddresses, dhcp);
                    }
                }
                catch (Exception exception)
                {
                    Logger.Error("Falha ao obter status do adaptador", exception);
                }
            }
            else
            {
                status.Ip = "";
                status.DhcpEnabled = "?";
            }

            status.WinHttpProxy = WinHttpProxy.GetCurrent();
            if (string.IsNullOrEmpty(status.CurrentProfileName))
            {
                status.CurrentProfileName = "Personalizado";
            }

            return status;
        }

        private static void InferProfile(
            ServiceStatus status,
            AppConfig config,
            List<string> addresses,
            bool? dhcp)
        {
            foreach (NetworkProfile profile in config.Profiles)
            {
                if (profile == null || !profile.Visible)
                {
                    continue;
                }

                if (profile.IsDhcp && dhcp.HasValue && dhcp.Value)
                {
                    status.CurrentProfileId = profile.Id;
                    status.CurrentProfileName = profile.Name;
                    return;
                }

                if (!profile.IsDhcp && addresses.Contains(profile.Ip))
                {
                    status.CurrentProfileId = profile.Id;
                    status.CurrentProfileName = profile.Name;
                    return;
                }
            }
        }
    }
}
