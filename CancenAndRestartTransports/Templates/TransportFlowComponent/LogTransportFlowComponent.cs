using EtriccAbstractions.Domains.Logging;
using TiliaLightAbstractions.Configuration.TransportFlowStep;
using TiliaLightAbstractions.Domains.TransportFlows;
using TiliaLightAbstractions.Domains.TransportFlows.Models;

namespace CancenAndRestartTransports.Templates.TransportFlowComponent
{
    public class LogTransportFlowComponent : ICustomTransportFlowComponent
    {
        private readonly ITransportFlowInstanceService _transportFlowInstanceService;
        private readonly IWorkerLogger _workerLogger;

        public string Name => "LogVehicle";

        public string Description => "";

        public LogTransportFlowComponent(ITransportFlowInstanceService transportFlowInstanceService, IWorkerLogger workerLogger)
        {
            _transportFlowInstanceService = transportFlowInstanceService;
            _workerLogger = workerLogger;
        }

        public void StartComponent(ITransportFlow transportFlow, ITransportFlowInstance transportFlowInstance, ITransportFlowComponent transportFlowComponent)
        {
            //act
            _workerLogger.LogInformation($"An instance of {transportFlow.Name} is currently being executed by {transportFlowInstance.MoverId}");

            //call to end component (if the action takes a long time, execute it on a separate thread to no block the transport flow execution engine)
            _transportFlowInstanceService.FinishCustomTransportFlowComponent(transportFlowInstance.Id);
        }
    }
}
