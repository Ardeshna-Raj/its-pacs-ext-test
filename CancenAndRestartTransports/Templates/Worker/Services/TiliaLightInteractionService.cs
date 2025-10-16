using TiliaLightAbstractions.Domains.Milkruns;
using TiliaLightAbstractions.Domains.Notifications;
using TiliaLightAbstractions.Domains.TransportFlows;

namespace CancenAndRestartTransports.Templates.Worker.Services
{
    public interface ITiliaLightInteractionService
    {

    }

    /// <summary>
    /// This class just stands as an example of the different services you can inject to interact with Tilia Light
    /// </summary>
    public class TiliaLightInteractionService : ITiliaLightInteractionService
    {
        public TiliaLightInteractionService(
            INotificationService notificationService,
            IMilkrunService milkrunService,
            ITransportFlowService transportFlowService,
            ITransportFlowInstanceService transportFlowInstanceService)
        {
            NotificationService = notificationService;
            MilkrunService = milkrunService;
            TransportFlowService = transportFlowService;
            TransportFlowInstanceService = transportFlowInstanceService;
        }

        public INotificationService NotificationService { get; }
        public IMilkrunService MilkrunService { get; }
        public ITransportFlowService TransportFlowService { get; }
        public ITransportFlowInstanceService TransportFlowInstanceService { get; }
    }
}
