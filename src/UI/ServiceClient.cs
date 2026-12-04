using System;
using System.IO;
using System.IO.Pipes;
using System.Text;

namespace AlternadorRedePMTP.UI
{
    public class ServiceClient
    {
        public ServiceResponse GetStatus()
        {
            return Send(new ServiceRequest { Command = "getstatus" });
        }

        public ServiceResponse ListProfiles()
        {
            return Send(new ServiceRequest { Command = "listprofiles" });
        }

        public ServiceResponse ApplyProfile(string profileId, string userName)
        {
            return Send(new ServiceRequest
            {
                Command = "applyprofile",
                ProfileId = profileId,
                UserName = userName
            });
        }

        public ServiceResponse Send(ServiceRequest request)
        {
            try
            {
                using (NamedPipeClientStream pipe = new NamedPipeClientStream(
                    ".",
                    AppConfig.DefaultPipeName,
                    PipeDirection.InOut,
                    PipeOptions.None))
                {
                    pipe.Connect(3000);

                    using (StreamReader reader = new StreamReader(pipe, Encoding.UTF8, false, 4096, true))
                    using (StreamWriter writer = new StreamWriter(pipe, new UTF8Encoding(false), 4096, true))
                    {
                        writer.AutoFlush = true;
                        writer.WriteLine(JsonHelper.Serialize(request));

                        string line = reader.ReadLine();
                        if (string.IsNullOrEmpty(line))
                        {
                            throw new IOException("O servico nao respondeu.");
                        }

                        return JsonHelper.Deserialize<ServiceResponse>(line);
                    }
                }
            }
            catch (TimeoutException)
            {
                throw new InvalidOperationException(
                    "O servico AlternadorRedePMTP nao esta respondendo. " +
                    "Execute Instalar.ps1 como administrador ou inicie o servico.");
            }
            catch (IOException exception)
            {
                throw new InvalidOperationException(
                    "Nao foi possivel falar com o servico AlternadorRedePMTP. " +
                    "Verifique se ele esta instalado e iniciado. Detalhe: " + exception.Message);
            }
        }
    }
}
