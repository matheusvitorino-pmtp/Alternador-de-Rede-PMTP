using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace AlternadorRedePMTP.Service
{
    public class PipeServer
    {
        private readonly object _syncRoot = new object();
        private Thread _thread;
        private volatile bool _stopping;
        private NamedPipeServerStream _currentPipe;

        public void Start()
        {
            _stopping = false;
            _thread = new Thread(Run);
            _thread.IsBackground = true;
            _thread.Name = "AlternadorRedePMTP.Pipe";
            _thread.Start();
            Logger.Info("Servidor de pipe iniciado.");
        }

        public void Stop()
        {
            _stopping = true;

            NamedPipeServerStream pipe = _currentPipe;
            if (pipe != null)
            {
                try { pipe.Dispose(); } catch { }
            }

            if (_thread != null)
            {
                try { _thread.Join(3000); } catch { }
            }

            Logger.Info("Servidor de pipe parado.");
        }

        private void Run()
        {
            while (!_stopping)
            {
                NamedPipeServerStream pipe = null;

                try
                {
                    pipe = CreatePipe();
                    lock (_syncRoot)
                    {
                        _currentPipe = pipe;
                    }

                    IAsyncResult wait = pipe.BeginWaitForConnection(null, null);

                    while (!wait.AsyncWaitHandle.WaitOne(250))
                    {
                        if (_stopping)
                        {
                            break;
                        }
                    }

                    if (_stopping)
                    {
                        break;
                    }

                    pipe.EndWaitForConnection(wait);
                    Handle(pipe);
                }
                catch (Exception exception)
                {
                    if (!_stopping)
                    {
                        Logger.Error("Erro no pipe", exception);
                        Thread.Sleep(500);
                    }
                }
                finally
                {
                    lock (_syncRoot)
                    {
                        _currentPipe = null;
                    }

                    if (pipe != null)
                    {
                        try { pipe.Dispose(); } catch { }
                    }
                }
            }
        }

        private static NamedPipeServerStream CreatePipe()
        {
            PipeSecurity security = new PipeSecurity();
            security.AddAccessRule(new PipeAccessRule(
                new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null),
                PipeAccessRights.ReadWrite,
                AccessControlType.Allow));
            security.AddAccessRule(new PipeAccessRule(
                new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null),
                PipeAccessRights.FullControl,
                AccessControlType.Allow));
            security.AddAccessRule(new PipeAccessRule(
                new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null),
                PipeAccessRights.FullControl,
                AccessControlType.Allow));

            return new NamedPipeServerStream(
                AppConfig.DefaultPipeName,
                PipeDirection.InOut,
                1,
                PipeTransmissionMode.Byte,
                PipeOptions.Asynchronous,
                65536,
                65536,
                security);
        }

        private void Handle(NamedPipeServerStream pipe)
        {
            using (StreamReader reader = new StreamReader(pipe, Encoding.UTF8, false, 4096, true))
            using (StreamWriter writer = new StreamWriter(pipe, new UTF8Encoding(false), 4096, true))
            {
                writer.AutoFlush = true;

                string line = reader.ReadLine();
                if (string.IsNullOrEmpty(line))
                {
                    return;
                }

                ServiceResponse response;

                try
                {
                    ServiceRequest request = JsonHelper.Deserialize<ServiceRequest>(line);
                    response = Process(request);
                }
                catch (Exception exception)
                {
                    Logger.Error("Requisicao invalida", exception);
                    response = Error("Requisicao invalida: " + exception.Message);
                }

                writer.WriteLine(JsonHelper.Serialize(response));
            }
        }

        private ServiceResponse Process(ServiceRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Command))
            {
                return Error("Comando nao informado.");
            }

            switch (request.Command.ToLowerInvariant())
            {
                case "ping":
                    return new ServiceResponse { Ok = true, Message = "pong" };

                case "getstatus":
                    return GetStatus();

                case "listprofiles":
                    return ListProfiles();

                case "applyprofile":
                    return ApplyProfile(request);

                case "reloadconfig":
                    return ReloadConfig();

                default:
                    return Error("Comando desconhecido: " + request.Command);
            }
        }

        private ServiceResponse GetStatus()
        {
            try
            {
                AppConfig config = AppConfig.Load();
                return new ServiceResponse
                {
                    Ok = true,
                    Status = StatusProvider.GetStatus(config)
                };
            }
            catch (Exception exception)
            {
                Logger.Error("Falha ao obter status", exception);
                return Error(exception.Message);
            }
        }

        private ServiceResponse ListProfiles()
        {
            try
            {
                AppConfig config = AppConfig.Load();
                if (config == null)
                {
                    return Error("Configuracao ainda nao criada. Abra Configurar como administrador.");
                }

                List<string> errors = config.Validate();
                List<ProfileInfo> profiles = config.Profiles
                    .Where(p => p != null && p.Visible)
                    .Select(ProfileInfo.From)
                    .ToList();

                return new ServiceResponse
                {
                    Ok = true,
                    Message = errors.Count > 0 ? "Configuracao incompleta." : null,
                    Detail = errors.Count > 0 ? string.Join("\r\n", errors.ToArray()) : null,
                    Profiles = profiles,
                    Status = StatusProvider.GetStatus(config)
                };
            }
            catch (Exception exception)
            {
                Logger.Error("Falha ao listar perfis", exception);
                return Error(exception.Message);
            }
        }

        private ServiceResponse ApplyProfile(ServiceRequest request)
        {
            if (string.IsNullOrEmpty(request.ProfileId))
            {
                return Error("Perfil nao informado.");
            }

            try
            {
                AppConfig config = AppConfig.Load();
                if (config == null)
                {
                    return Error("Configuracao ainda nao criada.");
                }

                NetworkProfile profile = config.Find(request.ProfileId);
                if (profile == null)
                {
                    return Error("Perfil nao encontrado.");
                }
                if (!profile.Visible)
                {
                    Logger.Info("Tentativa de aplicar perfil oculto: " + profile.Id);
                    return Error("Este perfil nao esta disponivel para o usuario.");
                }

                List<string> errors = config.Validate();
                if (errors.Count > 0)
                {
                    return new ServiceResponse
                    {
                        Ok = false,
                        Message = "Configuracao invalida.",
                        Detail = string.Join("\r\n", errors.ToArray())
                    };
                }

                Logger.Info("Aplicando perfil " + profile.Id + " solicitado por " + (request.UserName ?? "?"));
                ApplyResult result = NetworkApplier.Apply(profile, false);

                if (!result.Ok)
                {
                    return new ServiceResponse
                    {
                        Ok = false,
                        Message = result.Message,
                        Detail = result.Detail
                    };
                }

                StateStore.Save(new AppState
                {
                    ProfileId = profile.Id,
                    ProfileName = profile.Name,
                    AppliedAt = DateTime.Now,
                    UserName = request.UserName
                });

                return new ServiceResponse
                {
                    Ok = true,
                    Message = result.Message,
                    Detail = result.Detail,
                    Status = StatusProvider.GetStatus(config)
                };
            }
            catch (Exception exception)
            {
                Logger.Error("Falha ao aplicar perfil", exception);
                return Error(exception.Message);
            }
        }

        private ServiceResponse ReloadConfig()
        {
            try
            {
                AppConfig config = AppConfig.Load();
                if (config == null)
                {
                    return Error("Configuracao ainda nao criada.");
                }

                List<string> errors = config.Validate();
                if (errors.Count > 0)
                {
                    return new ServiceResponse
                    {
                        Ok = false,
                        Message = "Configuracao invalida.",
                        Detail = string.Join("\r\n", errors.ToArray())
                    };
                }

                return new ServiceResponse { Ok = true, Message = "Configuracao recarregada." };
            }
            catch (Exception exception)
            {
                return Error(exception.Message);
            }
        }

        private static ServiceResponse Error(string message)
        {
            return new ServiceResponse { Ok = false, Message = message };
        }
    }
}
