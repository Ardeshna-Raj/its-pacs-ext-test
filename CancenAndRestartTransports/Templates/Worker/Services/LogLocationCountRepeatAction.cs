using EtriccAbstractions.Core.Repeater;
using EtriccAbstractions.Domains.Location;
using EtriccAbstractions.Domains.Logging;
using System.Linq;

namespace CancenAndRestartTransports.Templates.Worker.Services
{
    public class LogLocationCountRepeatAction : IRepeatAction
    {
        private readonly ILocationService _locationService;
        private readonly IWorkerLogger _workerLogger;

        public RepeaterSettings Settings => new RepeaterSettings() { Seconds = 5 };

        public LogLocationCountRepeatAction(ILocationService locationService, IWorkerLogger workerLogger)
        {
            _locationService = locationService;
            _workerLogger = workerLogger;
        }

        public void Execute()
        {
            _workerLogger.LogInformation($"This project contains {_locationService.GetAll().Count()} locations");
        }
    }
}
