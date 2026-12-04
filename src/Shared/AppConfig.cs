using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace AlternadorRedePMTP
{
    /// <summary>
    /// Configuracao do Alternador de Rede PMTP.
    /// Fica em C:\ProgramData\AlternadorRedePMTP\config.json.
    /// </summary>
    public class AppConfig
    {
        public const string DefaultPipeName = "AlternadorRedePMTP";

        public int SchemaVersion { get; set; }
        public int ConfigVersion { get; set; }
        public string PipeName { get; set; }
        public List<NetworkProfile> Profiles { get; set; }

        public AppConfig()
        {
            SchemaVersion = 1;
            ConfigVersion = 1;
            PipeName = DefaultPipeName;
            Profiles = new List<NetworkProfile>();
        }

        public static string DataDirectory
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "AlternadorRedePMTP");
            }
        }

        public static string ConfigPath
        {
            get { return Path.Combine(DataDirectory, "config.json"); }
        }

        public static string StatePath
        {
            get { return Path.Combine(DataDirectory, "state.json"); }
        }

        public static string LogDirectory
        {
            get { return Path.Combine(DataDirectory, "logs"); }
        }

        public static AppConfig Load()
        {
            if (!File.Exists(ConfigPath))
            {
                return null;
            }

            string json = File.ReadAllText(ConfigPath, Encoding.UTF8);
            AppConfig config = JsonHelper.Deserialize<AppConfig>(json);

            if (config == null)
            {
                throw new InvalidOperationException("A configuracao esta vazia ou invalida.");
            }

            config.Normalize();
            return config;
        }

        public static AppConfig LoadOrCreateDefault()
        {
            AppConfig config = Load();
            if (config == null)
            {
                config = CreateDefault();
            }
            return config;
        }

        public void Normalize()
        {
            if (SchemaVersion <= 0)
            {
                SchemaVersion = 1;
            }
            if (ConfigVersion <= 0)
            {
                ConfigVersion = 1;
            }
            if (string.IsNullOrEmpty(PipeName))
            {
                PipeName = DefaultPipeName;
            }
            if (Profiles == null)
            {
                Profiles = new List<NetworkProfile>();
            }

            foreach (NetworkProfile profile in Profiles)
            {
                if (profile == null)
                {
                    continue;
                }
                if (string.IsNullOrEmpty(profile.Id))
                {
                    profile.Id = profile.Name;
                }
                if (string.IsNullOrEmpty(profile.Mode))
                {
                    profile.Mode = "static";
                }
                if (string.IsNullOrEmpty(profile.AdapterType))
                {
                    profile.AdapterType = "any";
                }
                if (string.IsNullOrEmpty(profile.Mask))
                {
                    profile.Mask = "255.255.255.0";
                }
                if (profile.ProxyBypass == null)
                {
                    profile.ProxyBypass = DefaultBypass;
                }
            }
        }

        public NetworkProfile Find(string id)
        {
            if (Profiles == null || string.IsNullOrEmpty(id))
            {
                return null;
            }

            foreach (NetworkProfile profile in Profiles)
            {
                if (profile != null && string.Equals(profile.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return profile;
                }
            }
            return null;
        }

        public void Save()
        {
            Directory.CreateDirectory(DataDirectory);

            string json = JsonHelper.Serialize(this);
            string tempPath = ConfigPath + ".tmp";

            File.WriteAllText(tempPath, json, new UTF8Encoding(false));

            if (File.Exists(ConfigPath))
            {
                try
                {
                    File.Replace(tempPath, ConfigPath, null);
                }
                catch (Exception)
                {
                    File.Copy(tempPath, ConfigPath, true);
                    File.Delete(tempPath);
                }
            }
            else
            {
                File.Move(tempPath, ConfigPath);
            }
        }

        public List<string> Validate()
        {
            List<string> errors = new List<string>();

            if (Profiles == null || Profiles.Count == 0)
            {
                errors.Add("Nenhum perfil foi configurado.");
                return errors;
            }

            HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool hasVisible = false;

            foreach (NetworkProfile profile in Profiles)
            {
                if (profile == null)
                {
                    errors.Add("Existe um perfil nulo na configuracao.");
                    continue;
                }

                if (string.IsNullOrEmpty(profile.Id))
                {
                    errors.Add("Existe um perfil sem identificador.");
                }
                else if (!ids.Add(profile.Id))
                {
                    errors.Add("O identificador de perfil '" + profile.Id + "' esta repetido.");
                }

                if (string.IsNullOrEmpty(profile.Name))
                {
                    errors.Add("O perfil '" + profile.Id + "' esta sem nome.");
                }

                if (profile.Visible)
                {
                    hasVisible = true;
                }

                if (!profile.IsDhcp)
                {
                    IPAddress ip;
                    IPAddress mask;
                    IPAddress gateway;

                    if (!TryParseIPv4(profile.Ip, out ip))
                    {
                        errors.Add("Perfil '" + profile.Name + "': endereco IP invalido.");
                    }
                    if (!TryParseIPv4(profile.Mask, out mask) || MaskToPrefix(mask) < 0)
                    {
                        errors.Add("Perfil '" + profile.Name + "': mascara de sub-rede invalida.");
                    }
                    if (!TryParseIPv4(profile.Gateway, out gateway))
                    {
                        errors.Add("Perfil '" + profile.Name + "': gateway invalido.");
                    }

                    if (ip != null && mask != null && gateway != null && MaskToPrefix(mask) >= 0)
                    {
                        if (!SameSubnet(ip, gateway, mask))
                        {
                            errors.Add("Perfil '" + profile.Name + "': o gateway nao pertence a mesma sub-rede do IP.");
                        }
                        if (IsNetworkOrBroadcast(ip, mask))
                        {
                            errors.Add("Perfil '" + profile.Name + "': o IP informado e endereco de rede ou broadcast.");
                        }
                    }

                    ValidateDns(profile.Dns1, profile.Name, "DNS 1", errors);
                    ValidateDns(profile.Dns2, profile.Name, "DNS 2", errors);
                }

                if (profile.ProxyEnabled)
                {
                    string proxyError;
                    if (!TryValidateProxy(profile.ProxyServer, out proxyError))
                    {
                        errors.Add("Perfil '" + profile.Name + "': " + proxyError);
                    }
                    if (profile.ProxyBypass != null &&
                        (profile.ProxyBypass.IndexOf('"') >= 0 ||
                         profile.ProxyBypass.IndexOf('\r') >= 0 ||
                         profile.ProxyBypass.IndexOf('\n') >= 0))
                    {
                        errors.Add("Perfil '" + profile.Name + "': a lista de bypass contem caracteres invalidos.");
                    }
                }

                if (profile.AdapterType != null &&
                    profile.AdapterType != "any" &&
                    profile.AdapterType != "ethernet" &&
                    profile.AdapterType != "wifi")
                {
                    errors.Add("Perfil '" + profile.Name + "': tipo de adaptador invalido.");
                }
            }

            if (!hasVisible)
            {
                errors.Add("Pelo menos um perfil precisa estar visivel para o usuario.");
            }

            return errors;
        }

        private static void ValidateDns(string value, string profileName, string field, List<string> errors)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            IPAddress address;
            if (!TryParseIPv4(value, out address))
            {
                errors.Add("Perfil '" + profileName + "': " + field + " invalido.");
            }
        }

        public static bool TryValidateProxy(string value, out string error)
        {
            error = null;

            if (string.IsNullOrEmpty(value))
            {
                error = "servidor de proxy nao informado.";
                return false;
            }
            if (value.IndexOf('@') >= 0 || value.IndexOf('/') >= 0 || value.IndexOf(' ') >= 0)
            {
                error = "servidor de proxy deve estar no formato host:porta, sem usuario/senha.";
                return false;
            }

            int colon = value.LastIndexOf(':');
            if (colon <= 0 || colon == value.Length - 1)
            {
                error = "servidor de proxy deve estar no formato host:porta.";
                return false;
            }

            string host = value.Substring(0, colon);
            string portText = value.Substring(colon + 1);
            int port;

            if (host.Length == 0 || portText.Length == 0 || !int.TryParse(portText, out port))
            {
                error = "servidor de proxy deve estar no formato host:porta.";
                return false;
            }
            if (port < 1 || port > 65535)
            {
                error = "porta do proxy invalida.";
                return false;
            }

            return true;
        }

        public static bool TryParseIPv4(string value, out IPAddress address)
        {
            address = null;
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            IPAddress parsed;
            if (!IPAddress.TryParse(value.Trim(), out parsed))
            {
                return false;
            }
            if (parsed.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return false;
            }

            address = parsed;
            return true;
        }

        public static int MaskToPrefix(IPAddress mask)
        {
            if (mask == null)
            {
                return -1;
            }

            byte[] bytes = mask.GetAddressBytes();
            int prefix = 0;
            bool zeroSeen = false;

            foreach (byte b in bytes)
            {
                for (int bit = 7; bit >= 0; bit--)
                {
                    bool one = (b & (1 << bit)) != 0;
                    if (one)
                    {
                        if (zeroSeen)
                        {
                            return -1;
                        }
                        prefix++;
                    }
                    else
                    {
                        zeroSeen = true;
                    }
                }
            }

            if (prefix < 8 || prefix > 30)
            {
                return -1;
            }

            return prefix;
        }

        public static bool SameSubnet(IPAddress ip, IPAddress other, IPAddress mask)
        {
            byte[] ipBytes = ip.GetAddressBytes();
            byte[] otherBytes = other.GetAddressBytes();
            byte[] maskBytes = mask.GetAddressBytes();

            for (int i = 0; i < 4; i++)
            {
                if ((ipBytes[i] & maskBytes[i]) != (otherBytes[i] & maskBytes[i]))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool IsNetworkOrBroadcast(IPAddress ip, IPAddress mask)
        {
            byte[] ipBytes = ip.GetAddressBytes();
            byte[] maskBytes = mask.GetAddressBytes();
            bool allZero = true;
            bool allOne = true;

            for (int i = 0; i < 4; i++)
            {
                byte hostPart = (byte)(ipBytes[i] & ~maskBytes[i]);
                if (hostPart != 0)
                {
                    allZero = false;
                }
                if (hostPart != (byte)~maskBytes[i])
                {
                    allOne = false;
                }
            }

            return allZero || allOne;
        }

        public static string PrefixToMask(int prefix)
        {
            if (prefix < 0 || prefix > 32)
            {
                throw new ArgumentOutOfRangeException("prefix");
            }

            uint mask = prefix == 0 ? 0 : uint.MaxValue << (32 - prefix);
            byte[] bytes = new byte[4];
            bytes[0] = (byte)(mask >> 24);
            bytes[1] = (byte)(mask >> 16);
            bytes[2] = (byte)(mask >> 8);
            bytes[3] = (byte)mask;
            return new IPAddress(bytes).ToString();
        }

        public const string DefaultBypass =
            "<local>;localhost;127.*;10.*;172.16.*;172.17.*;172.18.*;172.19.*;172.20.*;172.21.*;172.22.*;172.23.*;172.24.*;172.25.*;172.26.*;172.27.*;172.28.*;172.29.*;172.30.*;172.31.*;192.168.*";

        public static AppConfig CreateDefault()
        {
            AppConfig config = new AppConfig();
            config.Profiles = new List<NetworkProfile>();

            NetworkProfile prefeitura = new NetworkProfile();
            prefeitura.Id = "prefeitura";
            prefeitura.Name = "Prefeitura";
            prefeitura.Description = "Rede corporativa - IP fixo, DNS interno e proxy";
            prefeitura.Mode = "static";
            prefeitura.Ip = "";
            prefeitura.Mask = "255.255.255.0";
            prefeitura.Gateway = "";
            prefeitura.Dns1 = "";
            prefeitura.Dns2 = "";
            prefeitura.DnsSuffix = "";
            prefeitura.AdapterType = "ethernet";
            prefeitura.AdapterMatch = "";
            prefeitura.ProxyEnabled = true;
            prefeitura.ProxyServer = "192.168.9.119:8080";
            prefeitura.ProxyBypass = DefaultBypass;
            prefeitura.Visible = true;

            NetworkProfile casa = new NetworkProfile();
            casa.Id = "casa";
            casa.Name = "Casa";
            casa.Description = "Rede particular - DHCP, sem proxy";
            casa.Mode = "dhcp";
            casa.Ip = "";
            casa.Mask = "";
            casa.Gateway = "";
            casa.Dns1 = "";
            casa.Dns2 = "";
            casa.DnsSuffix = "";
            casa.AdapterType = "any";
            casa.AdapterMatch = "";
            casa.ProxyEnabled = false;
            casa.ProxyServer = "";
            casa.ProxyBypass = DefaultBypass;
            casa.Visible = true;

            config.Profiles.Add(prefeitura);
            config.Profiles.Add(casa);
            return config;
        }
    }

    public class NetworkProfile
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Mode { get; set; }
        public string Ip { get; set; }
        public string Mask { get; set; }
        public string Gateway { get; set; }
        public string Dns1 { get; set; }
        public string Dns2 { get; set; }
        public string DnsSuffix { get; set; }
        public string AdapterType { get; set; }
        public string AdapterMatch { get; set; }
        public bool ProxyEnabled { get; set; }
        public string ProxyServer { get; set; }
        public string ProxyBypass { get; set; }
        public bool Visible { get; set; }

        public NetworkProfile()
        {
            Visible = true;
            AdapterType = "any";
            Mask = "255.255.255.0";
            Mode = "static";
        }

        public bool IsDhcp
        {
            get { return string.Equals(Mode, "dhcp", StringComparison.OrdinalIgnoreCase); }
        }

        public string ModeDisplay
        {
            get { return IsDhcp ? "DHCP" : "IP fixo"; }
        }
    }
}
