using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace AlternadorRedePMTP
{
    public static class NetworkInfo
    {
        public static NetworkInterface SelectPrimary()
        {
            List<NetworkInterface> candidates = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up)
                .Where(n => n.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                            n.NetworkInterfaceType == NetworkInterfaceType.GigabitEthernet ||
                            n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                .Where(n => !IsVirtual(n))
                .ToList();

            if (candidates.Count == 0)
            {
                return null;
            }

            List<NetworkInterface> withGateway = candidates.Where(HasGateway).ToList();
            if (withGateway.Count > 0)
            {
                candidates = withGateway;
            }

            candidates.Sort(delegate(NetworkInterface a, NetworkInterface b)
            {
                int aType = a.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ? 1 : 0;
                int bType = b.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ? 1 : 0;
                if (aType != bType)
                {
                    return aType.CompareTo(bType);
                }
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });

            return candidates[0];
        }

        public static bool IsVirtual(NetworkInterface nic)
        {
            if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                nic.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
            {
                return true;
            }

            string text = ((nic.Description ?? "") + " " + (nic.Name ?? "")).ToLowerInvariant();
            string[] markers = new string[]
            {
                "virtual", "vmware", "hyper-v", "vethernet", "loopback", "pseudo",
                "tunnel", "vpn", "tap-", "wireguard", "zerotier", "tailscale",
                "bluetooth", "wan miniport", "teredo", "isatap", "docker", "npcap"
            };

            foreach (string marker in markers)
            {
                if (text.IndexOf(marker, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool HasGateway(NetworkInterface nic)
        {
            try
            {
                return nic.GetIPProperties().GatewayAddresses
                    .Any(g => g.Address != null &&
                              g.Address.AddressFamily == AddressFamily.InterNetwork &&
                              !g.Address.Equals(IPAddress.Any));
            }
            catch
            {
                return false;
            }
        }

        public static int GetIPv4Index(NetworkInterface nic)
        {
            try
            {
                IPv4InterfaceProperties properties = nic.GetIPProperties().GetIPv4Properties();
                return properties == null ? -1 : properties.Index;
            }
            catch
            {
                return -1;
            }
        }

        public static bool TryGetCurrentIPv4(
            NetworkInterface nic,
            out string ip,
            out string mask,
            out string gateway,
            out string dns)
        {
            ip = "";
            mask = "";
            gateway = "";
            dns = "";

            if (nic == null)
            {
                return false;
            }

            try
            {
                IPInterfaceProperties properties = nic.GetIPProperties();
                List<UnicastIPAddressInformation> addresses = properties.UnicastAddresses
                    .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                    .ToList();

                if (addresses.Count == 0)
                {
                    return false;
                }

                ip = addresses[0].Address.ToString();
                if (addresses[0].IPv4Mask != null)
                {
                    mask = addresses[0].IPv4Mask.ToString();
                }

                GatewayIPAddressInformation gatewayInfo = properties.GatewayAddresses
                    .FirstOrDefault(g => g.Address != null &&
                                         g.Address.AddressFamily == AddressFamily.InterNetwork);
                if (gatewayInfo != null)
                {
                    gateway = gatewayInfo.Address.ToString();
                }

                dns = string.Join(", ", properties.DnsAddresses
                    .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                    .Select(a => a.ToString())
                    .ToArray());

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool? IsDhcpEnabled(int interfaceIndex)
        {
            if (interfaceIndex < 0)
            {
                return null;
            }

            try
            {
                using (ManagementClass managementClass = new ManagementClass("Win32_NetworkAdapterConfiguration"))
                using (ManagementObjectCollection instances = managementClass.GetInstances())
                {
                    foreach (ManagementObject instance in instances)
                    {
                        using (instance)
                        {
                            object indexValue = instance["InterfaceIndex"];
                            if (indexValue == null || Convert.ToInt32(indexValue) != interfaceIndex)
                            {
                                continue;
                            }

                            object dhcp = instance["DHCPEnabled"];
                            if (dhcp == null)
                            {
                                return null;
                            }
                            return Convert.ToBoolean(dhcp);
                        }
                    }
                }
            }
            catch
            {
            }

            return null;
        }

        public static string GetDnsSummary(NetworkInterface nic)
        {
            if (nic == null)
            {
                return "";
            }

            try
            {
                return string.Join(", ", nic.GetIPProperties().DnsAddresses
                    .Where(a => a.AddressFamily == AddressFamily.InterNetwork)
                    .Select(a => a.ToString())
                    .ToArray());
            }
            catch
            {
                return "";
            }
        }
    }
}
