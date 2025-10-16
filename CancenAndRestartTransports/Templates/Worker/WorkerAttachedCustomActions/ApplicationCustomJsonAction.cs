using EtriccAbstractions.Domains.Logging;
using System.Threading.Tasks;
using TiliaLightAbstractions.Configuration.ActionScreen;
using TiliaLightAbstractions.Configuration.ActionScreen.Application;

namespace CancenAndRestartTransports.Templates.Worker.WorkerAttachedCustomActions
{
    public class ApplicationCustomJsonAction : IApplicationCustomJsonAction<WorkerTemplate, ApplicationCustomJsonActionMessage>
    {
        private readonly IWorkerLogger _workerLogger;
        private readonly ICustomActionCustomService _customActionCustomService;

        public ApplicationCustomJsonAction(IWorkerLogger workerLogger, ICustomActionCustomService customActionCustomService)
        {
            _workerLogger = workerLogger;
            _customActionCustomService = customActionCustomService;
        }

        public string Subject => "application.custom.json.action.subject";
        public string Name => "Application-LogCustomServiceInfo-Json";
        public string Description => "Logs a message from a custom service";

        public async Task<ReplyMessage> ExecuteAction(ApplicationCustomJsonActionMessage message)
        {
            var customMessage = _customActionCustomService.GetCustomServiceMessage();
            _workerLogger.Log($"Custom service message: {customMessage} + json: {message.ReceiveThis} + second: {message.SecondMessage}");
            return await Task.FromResult(new ReplyMessage(true, "Message from ApplicationCustomJsonAction"));
        }
    }

    public class ApplicationCustomJsonActionMessage
    {
        public string ReceiveThis { get; set; }
        public string SecondMessage { get; set; }
    }
}
