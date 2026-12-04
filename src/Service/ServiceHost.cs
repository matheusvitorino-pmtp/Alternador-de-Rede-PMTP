using System.ServiceProcess;

namespace AlternadorRedePMTP.Service
{
    public class ServiceHost : ServiceBase
    {
        private PipeServer _pipeServer;

        public ServiceHost()
        {
            ServiceName = "AlternadorRedePMTP";
            CanStop = true;
            CanPauseAndContinue = false;
            AutoLog = true;
        }

        protected override void OnStart(string[] args)
        {
            Logger.Info("Servico iniciado.");
            ShortcutHelper.EnsureCommonShortcuts();
            _pipeServer = new PipeServer();
            _pipeServer.Start();
        }

        protected override void OnStop()
        {
            Logger.Info("Servico parando.");
            if (_pipeServer != null)
            {
                _pipeServer.Stop();
                _pipeServer = null;
            }
            Logger.Info("Servico parado.");
        }
    }
}
