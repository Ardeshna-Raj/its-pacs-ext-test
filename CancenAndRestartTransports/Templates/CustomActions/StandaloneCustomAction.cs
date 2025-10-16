using EtriccAbstractions.Domains.Logging;
using System;
using System.Threading.Tasks;
using TiliaLightAbstractions.Configuration.ActionScreen;
using TiliaLightAbstractions.Configuration.ActionScreen.Standalone;

namespace CancenAndRestartTransports.Templates.CustomActions
{
    public class StandaloneCustomAction : IStandaloneCustomAction
    {
        private readonly IWorkerLogger _workerLogger;
        Random random = new Random();

        public StandaloneCustomAction(IWorkerLogger workerLogger)
        {
            _workerLogger = workerLogger;
        }

        public string Subject => "standalone.custom.action.subject";
        public string Name => "Standalone-LogRandomNumber";
        public string Description => "Logs a random number between 0 and 500";

        public async Task<ReplyMessage> ExecuteAction()
        {
            _workerLogger.Log($"Random number: {random.Next(0, 500)}");
            return await Task.FromResult(new ReplyMessage(true, "Message from StandaloneCustomAction"));
        }
    }
}
