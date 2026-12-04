using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace AlternadorRedePMTP.Service
{
    public class ApplyResult
    {
        public bool Ok { get; set; }
        public string Message { get; set; }
        public string Detail { get; set; }
    }

    public static class NetworkApplier
    {
        public static ApplyResult Apply(NetworkProfile profile, bool dryRun)
        {
            string error;
            List<NetworkInterface> adapters = new List<NetworkInterface>();

            if (profile.IsDhcp)
            {
                adapters = AdapterSelector.SelectAllPhysical(profile, out error);
            }
            else
            {
                NetworkInterface nic = AdapterSelector.Select(profile, out error);
                if (nic != null)
                {
                    adapters.Add(nic);
                }
            }

            if (adapters.Count == 0)
            {
                return Fail(error ?? "Nenhum adaptador fisico encontrado.");
            }

            if (dryRun)
            {
                StringBuilder simulation = new StringBuilder();
                simulation.AppendLine("Modo: " + profile.ModeDisplay);
                simulation.AppendLine("Proxy: " + (profile.ProxyEnabled ? profile.ProxyServer : "desligado"));
                foreach (NetworkInterface adapter in adapters)
                {
                    simulation.AppendLine("Adaptador: " + adapter.Name + " (" + adapter.Description + ")");
                }

                return new ApplyResult
                {
                    Ok = true,
                    Message = "Simulacao concluida.",
                    Detail = simulation.ToString().Trim()
                };
            }

            List<NetworkSnapshot> snapshots = new List<NetworkSnapshot>();

            try
            {
                StringBuilder detail = new StringBuilder();
                int appliedCount = 0;

                foreach (NetworkInterface nic in adapters)
                {
                    int index = NetworkInfo.GetIPv4Index(nic);
                    if (index < 0)
                    {
                        if (profile.IsDhcp)
                        {
                            Logger.Info("Adaptador sem IPv4 ignorado no perfil DHCP: " + nic.Name);
                            continue;
                        }

                        throw new InvalidOperationException(
                            "Nao foi possivel obter o indice IPv4 do adaptador " + nic.Name + ".");
                    }

                    using (ManagementObject configuration = FindConfiguration(index))
                    {
                        if (configuration == null)
                        {
                            throw new InvalidOperationException(
                                "Configuracao WMI do adaptador " + nic.Name + " nao encontrada.");
                        }

                        snapshots.Add(NetworkSnapshot.Capture(index, configuration));

                        if (profile.IsDhcp)
                        {
                            Check(Invoke(configuration, "EnableDHCP", null), "DHCP em " + nic.Name);
                            TryInvoke(configuration, "SetDNSServerSearchOrder", new object[] { null });
                            TryInvoke(configuration, "SetDNSDomain", new object[] { null });
                        }
                        else
                        {
                            string[] dns = GetDnsArray(profile);

                            Check(Invoke(configuration, "EnableStatic",
                                new object[] { new string[] { profile.Ip }, new string[] { profile.Mask } }),
                                "IP fixo em " + nic.Name);
                            Check(Invoke(configuration, "SetGateways",
                                new object[] { new string[] { profile.Gateway }, new ushort[] { 1 } }),
                                "gateway em " + nic.Name);
                            if (dns.Length == 0)
                            {
                                TryInvoke(configuration, "SetDNSServerSearchOrder", new object[] { null });
                            }
                            else
                            {
                                Check(Invoke(configuration, "SetDNSServerSearchOrder",
                                    new object[] { dns }), "DNS em " + nic.Name);
                            }
                            TryInvoke(configuration, "SetDNSDomain",
                                new object[] { string.IsNullOrEmpty(profile.DnsSuffix) ? null : profile.DnsSuffix });
                        }
                    }

                    detail.AppendLine("Adaptador: " + nic.Name + " (" + nic.Description + ")");
                    appliedCount++;
                }

                if (appliedCount == 0)
                {
                    throw new InvalidOperationException("Nenhum adaptador pode ser configurado.");
                }

                if (profile.IsDhcp)
                {
                    // O release/renew e feito depois de todos os adaptadores serem
                    // colocados em DHCP. Em notebooks com Ethernet + Wi-Fi, os dois
                    // precisam ficar realmente em DHCP.
                    RunIpconfig("/release", 15000);
                    RunIpconfig("/renew", 30000);
                }

                if (profile.ProxyEnabled)
                {
                    WinHttpProxy.Set(profile.ProxyServer, profile.ProxyBypass);
                }
                else
                {
                    WinHttpProxy.Reset();
                }

                RunIpconfig("/flushdns");
                if (!profile.IsDhcp)
                {
                    RunIpconfig("/registerdns");
                }

                Thread.Sleep(1800);

                foreach (NetworkInterface nic in adapters)
                {
                    int index = NetworkInfo.GetIPv4Index(nic);
                    detail.AppendLine(Verify(profile, index));
                }

                Logger.Info("Perfil aplicado: " + profile.Id + " / " + profile.Name +
                            " / " + adapters.Count + " adaptador(es)");

                return new ApplyResult
                {
                    Ok = true,
                    Message = "Perfil \"" + profile.Name + "\" aplicado.",
                    Detail = "Modo: " + (profile.IsDhcp ? "DHCP" : "IP fixo " + profile.Ip) + "\r\n" +
                             "Proxy: " + (profile.ProxyEnabled ? profile.ProxyServer : "desligado") + "\r\n" +
                             detail.ToString().Trim()
                };
            }
            catch (Exception exception)
            {
                Logger.Error("Falha ao aplicar perfil " + profile.Id, exception);

                int restored = 0;
                for (int i = snapshots.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        snapshots[i].Restore();
                        restored++;
                    }
                    catch (Exception rollbackException)
                    {
                        Logger.Error("Falha ao restaurar adaptador " + snapshots[i].InterfaceIndex, rollbackException);
                    }
                }

                string rollbackMessage = restored > 0
                    ? "\r\nA configuracao anterior foi restaurada em " + restored + " adaptador(es)."
                    : "\r\nAtencao: nao foi possivel restaurar a configuracao anterior.";

                return Fail(exception.Message + rollbackMessage);
            }
        }

        public static string Inspect(NetworkProfile profile)
        {
            string error;
            NetworkInterface nic = AdapterSelector.Select(profile, out error);
            if (nic == null)
            {
                return "ERRO: " + error;
            }

            int index = NetworkInfo.GetIPv4Index(nic);
            if (index < 0)
            {
                return "ERRO: indice IPv4 indisponivel para " + nic.Name + ".";
            }

            using (ManagementObject configuration = FindConfiguration(index))
            {
                if (configuration == null)
                {
                    return "ERRO: configuracao WMI nao encontrada para " + nic.Name + ".";
                }

                return "OK: " + nic.Name + " (indice " + index + "), DHCP=" +
                       Convert.ToString(configuration["DHCPEnabled"]) +
                       ", IP=" + JoinArray(configuration["IPAddress"]);
            }
        }

        private static string JoinArray(object value)
        {
            string[] values = value as string[];
            if (values == null)
            {
                return Convert.ToString(value ?? "");
            }
            return string.Join(", ", values);
        }

        private static ManagementObject FindConfiguration(int interfaceIndex)
        {
            using (ManagementClass managementClass = new ManagementClass("Win32_NetworkAdapterConfiguration"))
            using (ManagementObjectCollection instances = managementClass.GetInstances())
            {
                foreach (ManagementObject instance in instances)
                {
                    object indexValue = instance["InterfaceIndex"];
                    if (indexValue != null && Convert.ToInt32(indexValue) == interfaceIndex)
                    {
                        return instance;
                    }

                    instance.Dispose();
                }
            }

            return null;
        }

        internal static uint InvokePublic(ManagementObject configuration, string method, object[] arguments)
        {
            return Invoke(configuration, method, arguments);
        }

        internal static void TryInvokePublic(ManagementObject configuration, string method, object[] arguments)
        {
            TryInvoke(configuration, method, arguments);
        }

        private static uint Invoke(ManagementObject configuration, string method, object[] arguments)
        {
            InvokeMethodOptions options = new InvokeMethodOptions();
            options.Timeout = TimeSpan.FromSeconds(20);

            ManagementBaseObject input = null;
            try
            {
                if (arguments != null && arguments.Length > 0)
                {
                    input = configuration.GetMethodParameters(method);
                    SetMethodParameter(input, method, arguments);
                }

                ManagementBaseObject output = configuration.InvokeMethod(method, input, options);
                if (output == null)
                {
                    return 0;
                }

                try
                {
                    object value = output["ReturnValue"];
                    return value == null ? 0 : Convert.ToUInt32(value);
                }
                finally
                {
                    output.Dispose();
                }
            }
            finally
            {
                if (input != null)
                {
                    input.Dispose();
                }
            }
        }

        private static void SetMethodParameter(ManagementBaseObject input, string method, object[] arguments)
        {
            if (string.Equals(method, "EnableStatic", StringComparison.OrdinalIgnoreCase))
            {
                input["IPAddress"] = arguments[0];
                input["SubnetMask"] = arguments[1];
                return;
            }
            if (string.Equals(method, "SetGateways", StringComparison.OrdinalIgnoreCase))
            {
                input["DefaultIPGateway"] = arguments[0];
                input["GatewayCostMetric"] = arguments[1];
                return;
            }
            if (string.Equals(method, "SetDNSServerSearchOrder", StringComparison.OrdinalIgnoreCase))
            {
                input["DNSServerSearchOrder"] = arguments[0];
                return;
            }
            if (string.Equals(method, "SetDNSDomain", StringComparison.OrdinalIgnoreCase))
            {
                input["DNSDomain"] = arguments[0];
            }
        }

        private static void TryInvoke(ManagementObject configuration, string method, object[] arguments)
        {
            try
            {
                Invoke(configuration, method, arguments);
            }
            catch (Exception exception)
            {
                Logger.Info("Aviso: " + method + " falhou: " + exception.Message);
            }
        }

        private static void Check(uint result, string step)
        {
            if (result == 0 || result == 1)
            {
                return;
            }

            throw new InvalidOperationException(
                "Falha ao aplicar " + step + " (codigo WMI " + result + ").");
        }

        private static string[] GetDnsArray(NetworkProfile profile)
        {
            List<string> values = new List<string>();
            if (!string.IsNullOrEmpty(profile.Dns1))
            {
                values.Add(profile.Dns1.Trim());
            }
            if (!string.IsNullOrEmpty(profile.Dns2))
            {
                values.Add(profile.Dns2.Trim());
            }
            return values.ToArray();
        }

        private static string Verify(NetworkProfile profile, int interfaceIndex)
        {
            try
            {
                NetworkInterface nic = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(n => NetworkInfo.GetIPv4Index(n) == interfaceIndex);

                if (nic == null)
                {
                    return "Aviso: nao foi possivel reler o adaptador.";
                }

                List<string> addresses = nic.GetIPProperties().UnicastAddresses
                    .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                    .Select(a => a.Address.ToString())
                    .ToList();

                bool? dhcp = NetworkInfo.IsDhcpEnabled(interfaceIndex);
                string mode = dhcp.HasValue ? (dhcp.Value ? "DHCP: Sim" : "DHCP: Nao") : "DHCP: ?";

                if (profile.IsDhcp)
                {
                    if (addresses.Count == 0 || addresses.All(a => a.StartsWith("169.254.", StringComparison.Ordinal)))
                    {
                        return "Aviso: " + mode + "; o DHCP nao obteve um endereco valido. Verifique a rede.";
                    }
                    return mode + "; IP atual: " + string.Join(", ", addresses.ToArray());
                }

                if (!addresses.Contains(profile.Ip))
                {
                    return "Aviso: " + mode + "; o IP atual (" + string.Join(", ", addresses.ToArray()) +
                           ") ainda nao confere com o configurado (" + profile.Ip + ").";
                }

                return mode + "; IP confirmado: " + profile.Ip;
            }
            catch (Exception exception)
            {
                return "Aviso ao verificar: " + exception.Message;
            }
        }

        private static void RunIpconfig(string arguments)
        {
            RunIpconfig(arguments, 10000);
        }

        private static void RunIpconfig(string arguments, int timeoutMilliseconds)
        {
            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = "ipconfig.exe";
                startInfo.Arguments = arguments;
                startInfo.UseShellExecute = false;
                startInfo.CreateNoWindow = true;

                using (Process process = Process.Start(startInfo))
                {
                    if (!process.WaitForExit(timeoutMilliseconds))
                    {
                        try { process.Kill(); } catch { }
                        Logger.Info("Aviso: ipconfig " + arguments + " excedeu " +
                                    (timeoutMilliseconds / 1000) + "s e foi encerrado.");
                    }
                }
            }
            catch (Exception exception)
            {
                Logger.Info("Aviso ao executar ipconfig " + arguments + ": " + exception.Message);
            }
        }

        private static ApplyResult Fail(string message)
        {
            return new ApplyResult
            {
                Ok = false,
                Message = "Nao foi possivel aplicar o perfil.",
                Detail = message
            };
        }
    }

    internal class NetworkSnapshot
    {
        public int InterfaceIndex { get; set; }
        public bool DhcpEnabled { get; set; }
        public string[] IpAddresses { get; set; }
        public string[] SubnetMasks { get; set; }
        public string[] Gateways { get; set; }
        public string[] DnsServers { get; set; }
        public string DnsDomain { get; set; }

        public static NetworkSnapshot Capture(int interfaceIndex, ManagementObject configuration)
        {
            NetworkSnapshot snapshot = new NetworkSnapshot();
            snapshot.InterfaceIndex = interfaceIndex;
            snapshot.DhcpEnabled = Convert.ToBoolean(configuration["DHCPEnabled"] ?? false);
            snapshot.IpAddresses = ToStringArray(configuration["IPAddress"]);
            snapshot.SubnetMasks = ToStringArray(configuration["IPSubnet"]);
            snapshot.Gateways = ToStringArray(configuration["DefaultIPGateway"]);
            snapshot.DnsServers = ToStringArray(configuration["DNSServerSearchOrder"]);
            snapshot.DnsDomain = Convert.ToString(configuration["DNSDomain"] ?? "");
            return snapshot;
        }

        public void Restore()
        {
            using (ManagementClass managementClass = new ManagementClass("Win32_NetworkAdapterConfiguration"))
            using (ManagementObjectCollection instances = managementClass.GetInstances())
            {
                foreach (ManagementObject instance in instances)
                {
                    object indexValue = instance["InterfaceIndex"];
                    if (indexValue == null || Convert.ToInt32(indexValue) != InterfaceIndex)
                    {
                        instance.Dispose();
                        continue;
                    }

                    using (instance)
                    {
                        if (DhcpEnabled)
                        {
                            NetworkApplier.InvokePublic(instance, "EnableDHCP", null);
                            NetworkApplier.TryInvokePublic(instance, "SetDNSServerSearchOrder", new object[] { null });
                            NetworkApplier.TryInvokePublic(instance, "SetDNSDomain", new object[] { null });
                        }
                        else
                        {
                            if (IpAddresses != null && IpAddresses.Length > 0 &&
                                SubnetMasks != null && SubnetMasks.Length > 0)
                            {
                                NetworkApplier.InvokePublic(instance, "EnableStatic",
                                    new object[] { IpAddresses, SubnetMasks });
                            }
                            if (Gateways != null && Gateways.Length > 0)
                            {
                                NetworkApplier.InvokePublic(instance, "SetGateways",
                                    new object[] { Gateways, new ushort[] { 1 } });
                            }
                            NetworkApplier.TryInvokePublic(instance, "SetDNSServerSearchOrder",
                                new object[] { DnsServers == null || DnsServers.Length == 0 ? null : DnsServers });
                            NetworkApplier.TryInvokePublic(instance, "SetDNSDomain",
                                new object[] { string.IsNullOrEmpty(DnsDomain) ? null : DnsDomain });
                        }
                    }

                    return;
                }
            }

            throw new InvalidOperationException("Adaptador nao encontrado para rollback.");
        }

        private static string[] ToStringArray(object value)
        {
            string[] values = value as string[];
            if (values == null)
            {
                if (value == null)
                {
                    return new string[0];
                }
                values = new string[] { Convert.ToString(value) };
            }

            // A configuracao WMI pode devolver IPv6 junto com IPv4.
            // O EnableStatic/SetGateways usado aqui trabalha somente com IPv4.
            List<string> ipv4 = new List<string>();
            foreach (string item in values)
            {
                if (!string.IsNullOrEmpty(item) && item.IndexOf(':') < 0)
                {
                    ipv4.Add(item);
                }
            }
            return ipv4.ToArray();
        }
    }
}
