using EtriccAbstractions.Domains.Logging;
using System;
using System.Threading.Tasks;
using TiliaLightAbstractions.Configuration.ActionScreen;
using TiliaLightAbstractions.Configuration.ActionScreen.Standalone;

namespace CancenAndRestartTransports.Templates.CustomActions
{
    public class StandaloneCustomJsonAction : IStandaloneCustomJsonAction<StandaloneMessage>
    {
        private readonly IWorkerLogger _workerLogger;
        Random random = new Random();

        public StandaloneCustomJsonAction(IWorkerLogger workerLogger)
        {
            _workerLogger = workerLogger;
        }

        public string Subject => "standalone.custom.json.action.subject";
        public string Name => "Standalone-LogJsonMessage";
        public string Description => "Logs a random number between 0 and 500";

        public async Task<ReplyMessage> ExecuteAction(StandaloneMessage message)
        {
            _workerLogger.Log($"JsonMessage: {message.Message}, integer: {message.IntegerToLog}");
            return await Task.FromResult(new ReplyMessage(true, "Message from StandaloneCustomJsonAction"));
        }
    }

    public class StandaloneMessage
    {
        public string Message { get; set; }
        public int IntegerToLog { get; set; }
    }
}
