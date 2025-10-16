using System.Threading.Tasks;
using EtriccAbstractions.Domains.Logging;
using TiliaLightAbstractions.Configuration.ActionScreen;
using TiliaLightAbstractions.Configuration.ActionScreen.Application;

namespace Contourcheck.Templates.Worker.WorkerAttachedCustomActions
{
    public class ApplicationCustomAction : IApplicationCustomAction<WorkerTemplate>
    {
        private readonly IWorkerLogger _workerLogger;
        private readonly ICustomActionCustomService _customActionCustomService;

        public ApplicationCustomAction(IWorkerLogger workerLogger, ICustomActionCustomService customActionCustomService)
        {
            _workerLogger = workerLogger;
            _customActionCustomService = customActionCustomService;
        }

        public string Subject => "application.custom.action.subject";
        public string Name => "Application-LogCustomServiceInfo";
        public string Description => "Logs a message from a custom service";

        public async Task<ReplyMessage> ExecuteAction()
        {
            var message = _customActionCustomService.GetCustomServiceMessage();
            _workerLogger.Log($"Custom service message: {message}");
            return await Task.FromResult(new ReplyMessage(true, "Message from ApplicationCustomAction"));
        }
    }
}
