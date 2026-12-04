using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace AlternadorRedePMTP.UI
{
    public class UpdateInfo
    {
        public string Version { get; set; }
        public string Url { get; set; }
        public string Sha256 { get; set; }
        public string Notes { get; set; }
    }

    public class GitHubContent
    {
        public string Content { get; set; }
        public string Encoding { get; set; }
    }

    public class ProxyAuthRequiredException : Exception
    {
        public ProxyAuthRequiredException()
            : base("O proxy da Prefeitura exige autenticacao.")
        {
        }
    }

    public static class UpdateChecker
    {
        static UpdateChecker()
        {
            try
            {
                // O GitHub exige TLS 1.2. O .NET Framework 4.0, por padrao,
                // ainda pode tentar TLS 1.0/1.1 e falhar com "canal seguro".
                ServicePointManager.SecurityProtocol =
                    (SecurityProtocolType)(3072 | 768 | 192); // TLS 1.2 | TLS 1.1 | TLS 1.0
            }
            catch
            {
            }
        }

        public const string ManifestUrl =
            "https://raw.githubusercontent.com/matheusvitorino-pmtp/Alternador-de-Rede-PMTP/main/version.json";

        public const string ApiUrl =
            "https://api.github.com/repos/matheusvitorino-pmtp/Alternador-de-Rede-PMTP/contents/version.json?ref=main";

        public static Version GetCurrentVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version;
        }

        public static UpdateInfo GetLatest(NetworkCredential proxyCredential = null)
        {
            try
            {
                return GetLatestFromApi(proxyCredential);
            }
            catch (ProxyAuthRequiredException)
            {
                throw;
            }
            catch
            {
                // Fallback para o arquivo bruto caso a API esteja limitada/bloqueada.
                return GetLatestFromRaw(proxyCredential);
            }
        }

        private static UpdateInfo GetLatestFromApi(NetworkCredential proxyCredential)
        {
            HttpWebRequest request = CreateRequest(ApiUrl, proxyCredential);
            request.Accept = "application/vnd.github+json";

            using (HttpWebResponse response = GetResponse(request))
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                string json = reader.ReadToEnd();
                GitHubContent content = JsonHelper.Deserialize<GitHubContent>(json);
                if (content == null || string.IsNullOrEmpty(content.Content))
                {
                    throw new InvalidOperationException("Resposta da API sem conteudo.");
                }

                string payload = Encoding.UTF8.GetString(Convert.FromBase64String(content.Content));
                return ParseManifest(payload);
            }
        }

        private static UpdateInfo GetLatestFromRaw(NetworkCredential proxyCredential)
        {
            // Evita cache do CDN do GitHub logo apos uma publicacao.
            string requestUrl = ManifestUrl + "?t=" + DateTime.UtcNow.Ticks.ToString();
            HttpWebRequest request = CreateRequest(requestUrl, proxyCredential);

            using (HttpWebResponse response = GetResponse(request))
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                return ParseManifest(reader.ReadToEnd());
            }
        }

        private static UpdateInfo ParseManifest(string json)
        {
            UpdateInfo info = JsonHelper.Deserialize<UpdateInfo>(json);
            if (info == null || string.IsNullOrEmpty(info.Version) || string.IsNullOrEmpty(info.Url))
            {
                throw new InvalidOperationException("Manifesto de atualizacao invalido.");
            }
            return info;
        }

        private static HttpWebRequest CreateRequest(string url, NetworkCredential proxyCredential)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "AlternadorRedePMTP/" + GetCurrentVersion();
            request.Timeout = 15000;
            request.ReadWriteTimeout = 15000;
            request.Proxy = WebRequest.DefaultWebProxy;
            if (request.Proxy != null)
            {
                request.Proxy.Credentials = proxyCredential ?? CredentialCache.DefaultCredentials;
            }
            return request;
        }

        private static HttpWebResponse GetResponse(HttpWebRequest request)
        {
            try
            {
                return (HttpWebResponse)request.GetResponse();
            }
            catch (WebException exception)
            {
                HttpWebResponse response = exception.Response as HttpWebResponse;
                if (response != null && response.StatusCode == HttpStatusCode.ProxyAuthenticationRequired)
                {
                    response.Close();
                    throw new ProxyAuthRequiredException();
                }
                throw;
            }
        }

        public static string Download(UpdateInfo info, NetworkCredential proxyCredential = null)
        {
            string directory = Path.Combine(Path.GetTempPath(), "AlternadorRedePMTP");
            Directory.CreateDirectory(directory);
            string file = Path.Combine(directory, "AlternadorRedePMTP-" + info.Version + ".msi");

            HttpWebRequest request = CreateRequest(info.Url, proxyCredential);
            request.Timeout = 30000;
            request.ReadWriteTimeout = 60000;

            using (HttpWebResponse response = GetResponse(request))
            using (Stream input = response.GetResponseStream())
            using (FileStream output = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                byte[] buffer = new byte[81920];
                int read;
                while ((read = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    output.Write(buffer, 0, read);
                }
            }

            if (!string.IsNullOrEmpty(info.Sha256))
            {
                string actual = ComputeSha256(file);
                if (!string.Equals(actual, info.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    try { File.Delete(file); } catch { }
                    throw new InvalidOperationException(
                        "O arquivo baixado nao confere com o hash informado. Atualizacao cancelada.");
                }
            }

            return file;
        }

        public static void LaunchInstaller(string msiPath)
        {
            string msiexec = Path.Combine(Environment.SystemDirectory, "msiexec.exe");
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.FileName = msiexec;
            startInfo.Arguments = "/i \"" + msiPath + "\" /passive /norestart";
            startInfo.UseShellExecute = true;
            startInfo.Verb = "runas";
            Process.Start(startInfo);
        }

        private static string ComputeSha256(string file)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(file))
            {
                byte[] hash = sha.ComputeHash(stream);
                StringBuilder text = new StringBuilder();
                foreach (byte value in hash)
                {
                    text.Append(value.ToString("x2"));
                }
                return text.ToString();
            }
        }
    }
}
