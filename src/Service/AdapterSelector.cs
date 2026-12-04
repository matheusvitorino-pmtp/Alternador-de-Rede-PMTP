using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;

namespace AlternadorRedePMTP.Service
{
    public static class AdapterSelector
    {
        public static NetworkInterface Select(NetworkProfile profile, out string error)
        {
            error = null;

            List<NetworkInterface> candidates = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up)
                .Where(n => n.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                            n.NetworkInterfaceType == NetworkInterfaceType.GigabitEthernet ||
                            n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                .Where(n => !NetworkInfo.IsVirtual(n))
                .ToList();

            if (string.Equals(profile.AdapterType, "ethernet", StringComparison.OrdinalIgnoreCase))
            {
                candidates = candidates.Where(n => n.NetworkInterfaceType != NetworkInterfaceType.Wireless80211).ToList();
            }
            else if (string.Equals(profile.AdapterType, "wifi", StringComparison.OrdinalIgnoreCase))
            {
                candidates = candidates.Where(n => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211).ToList();
            }

            if (!string.IsNullOrEmpty(profile.AdapterMatch))
            {
                string match = profile.AdapterMatch.Trim();
                List<NetworkInterface> filtered = candidates
                    .Where(n => Contains(n.Description, match) || Contains(n.Name, match))
                    .ToList();

                if (filtered.Count > 0)
                {
                    candidates = filtered;
                }
                else
                {
                    error = "Nenhum adaptador ativo corresponde a \"" + match + "\".";
                    return null;
                }
            }

            if (candidates.Count == 0)
            {
                error = "Nenhum adaptador fisico ativo foi encontrado. Verifique o cabo/Wi-Fi.";
                return null;
            }

            List<NetworkInterface> withGateway = candidates.Where(NetworkInfo.HasGateway).ToList();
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

        public static List<NetworkInterface> SelectAllPhysical(NetworkProfile profile, out string error)
        {
            error = null;

            List<NetworkInterface> candidates = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                            n.NetworkInterfaceType == NetworkInterfaceType.GigabitEthernet ||
                            n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                .Where(n => !NetworkInfo.IsVirtual(n))
                .ToList();

            if (string.Equals(profile.AdapterType, "ethernet", StringComparison.OrdinalIgnoreCase))
            {
                candidates = candidates.Where(n => n.NetworkInterfaceType != NetworkInterfaceType.Wireless80211).ToList();
            }
            else if (string.Equals(profile.AdapterType, "wifi", StringComparison.OrdinalIgnoreCase))
            {
                candidates = candidates.Where(n => n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211).ToList();
            }

            if (!string.IsNullOrEmpty(profile.AdapterMatch))
            {
                string match = profile.AdapterMatch.Trim();
                List<NetworkInterface> filtered = candidates
                    .Where(n => Contains(n.Description, match) || Contains(n.Name, match))
                    .ToList();

                if (filtered.Count > 0)
                {
                    candidates = filtered;
                }
                else
                {
                    error = "Nenhum adaptador fisico corresponde a \"" + match + "\".";
                    return new List<NetworkInterface>();
                }
            }

            if (candidates.Count == 0)
            {
                error = "Nenhum adaptador fisico foi encontrado.";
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

            return candidates;
        }

        public static NetworkInterface SelectPrimary()
        {
            return NetworkInfo.SelectPrimary();
        }

        private static bool Contains(string text, string value)
        {
            return text != null && text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
