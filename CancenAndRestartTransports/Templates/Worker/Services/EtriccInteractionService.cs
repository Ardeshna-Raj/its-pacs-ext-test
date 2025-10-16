using EtriccAbstractions.Domains.ApplicationParameter;
using EtriccAbstractions.Domains.Facility;
using EtriccAbstractions.Domains.FieldFunction;
using EtriccAbstractions.Domains.Group;
using EtriccAbstractions.Domains.IO;
using EtriccAbstractions.Domains.Layout;
using EtriccAbstractions.Domains.Load;
using EtriccAbstractions.Domains.Location;
using EtriccAbstractions.Domains.Logging;
using EtriccAbstractions.Domains.Mutex;
using EtriccAbstractions.Domains.Nats;
using EtriccAbstractions.Domains.Project;
using EtriccAbstractions.Domains.Router;
using EtriccAbstractions.Domains.Transport;
using EtriccAbstractions.Domains.Vehicle;

namespace CancenAndRestartTransports.Templates.Worker.Services
{
    public interface IEtriccInteractionService
    {

    }

    /// <summary>
    /// This class just stands as an example of the different services you can inject to interact with Etricc Core
    /// </summary>
    public class EtriccInteractionService : IEtriccInteractionService
    {
        public EtriccInteractionService(
            IApplicationParameterService applicationParameterService,
            IFacilityService facilityService,
            IFieldFunctionService fieldFunctionService,
            IGroupService groupService,
            IFieldIOService fieldIOService,
            ILayoutService layoutService,
            ILoadService loadService,
            ILocationService locationService,
            IWorkerLogger workerLogger,
            IMutexService mutexService,
            INatsService natsService,
            IProject project,
            IRouterService routerService,
            ITransportService transportService,
            IVehicleService vehicleService)
        {
            ApplicationParameterService = applicationParameterService;
            FacilityService = facilityService;
            FieldFunctionService = fieldFunctionService;
            GroupService = groupService;
            FieldIOService = fieldIOService;
            LayoutService = layoutService;
            LoadService = loadService;
            LocationService = locationService;
            WorkerLogger = workerLogger;
            MutexService = mutexService;
            NatsService = natsService;
            Project = project;
            RouterService = routerService;
            TransportService = transportService;
            VehicleService = vehicleService;
        }

        public IApplicationParameterService ApplicationParameterService { get; }
        public IFacilityService FacilityService { get; }
        public IFieldFunctionService FieldFunctionService { get; }
        public IGroupService GroupService { get; }
        public IFieldIOService FieldIOService { get; }
        public ILayoutService LayoutService { get; }
        public ILoadService LoadService { get; }
        public ILocationService LocationService { get; }
        public IWorkerLogger WorkerLogger { get; }
        public IMutexService MutexService { get; }
        public INatsService NatsService { get; }
        public IProject Project { get; }
        public IRouterService RouterService { get; }
        public ITransportService TransportService { get; }
        public IVehicleService VehicleService { get; }
    }
}
