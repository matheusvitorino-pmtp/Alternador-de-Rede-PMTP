using System.Collections.Generic;
using System.Linq;

namespace AlternadorRedePMTP
{
    public class ServiceRequest
    {
        public string Command { get; set; }
        public string ProfileId { get; set; }
        public string UserName { get; set; }
    }

    public class ServiceResponse
    {
        public bool Ok { get; set; }
        public string Message { get; set; }
        public string Detail { get; set; }
        public ServiceStatus Status { get; set; }
        public List<ProfileInfo> Profiles { get; set; }
    }

    public class ServiceStatus
    {
        public string ComputerName { get; set; }
        public string CurrentProfileId { get; set; }
        public string CurrentProfileName { get; set; }
        public string LastApplied { get; set; }
        public string AdapterName { get; set; }
        public string AdapterDescription { get; set; }
        public string Ip { get; set; }
        public string Mask { get; set; }
        public string Gateway { get; set; }
        public string Dns { get; set; }
        public string DhcpEnabled { get; set; }
        public string WinHttpProxy { get; set; }
        public string ServiceVersion { get; set; }
        public string ConfigVersion { get; set; }
        public string ConfigPath { get; set; }
        public string LogPath { get; set; }
    }

    public class ProfileInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Mode { get; set; }
        public string Ip { get; set; }
        public string Mask { get; set; }
        public string Gateway { get; set; }
        public string Dns { get; set; }
        public string DnsSuffix { get; set; }
        public string AdapterType { get; set; }
        public string AdapterMatch { get; set; }
        public bool ProxyEnabled { get; set; }
        public string ProxyServer { get; set; }
        public string ProxyBypass { get; set; }

        public static ProfileInfo From(NetworkProfile profile)
        {
            ProfileInfo info = new ProfileInfo();
            info.Id = profile.Id;
            info.Name = profile.Name;
            info.Description = profile.Description;
            info.Mode = profile.Mode;
            info.Ip = profile.Ip;
            info.Mask = profile.Mask;
            info.Gateway = profile.Gateway;
            info.Dns = string.Join(", ", new string[] { profile.Dns1, profile.Dns2 }
                .Where(value => !string.IsNullOrEmpty(value)).ToArray());
            info.DnsSuffix = profile.DnsSuffix;
            info.AdapterType = profile.AdapterType;
            info.AdapterMatch = profile.AdapterMatch;
            info.ProxyEnabled = profile.ProxyEnabled;
            info.ProxyServer = profile.ProxyServer;
            info.ProxyBypass = profile.ProxyBypass;
            return info;
        }
    }
}
