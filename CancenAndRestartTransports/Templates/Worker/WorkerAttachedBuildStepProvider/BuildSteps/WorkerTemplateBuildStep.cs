using EtriccAbstractions.Builder.Core.Configuration;
using EtriccAbstractions.Builder.Domains.IO;
using EtriccAbstractions.Builder.Domains.Location;
using EtriccAbstractions.Builder.Domains.Nats;
using EtriccAbstractions.Builder.Domains.Transport;
using EtriccAbstractions.Builder.Domains.TransportTypes;

namespace CancenAndRestartTransports.Templates.Worker.WorkerAttachedBuildStepProvider.BuildSteps
{
    public class WorkerTemplateBuildStep : IBuildStep
    {
        public WorkerTemplateBuildStep(IFieldFunctionBuilderService fieldFunctionBuilderService,
            IFieldIOBuilderService fieldIOBuilderService,
            ILocationManagerBuilderService locationManagerBuilderService,
            INatsPortBuilderService natsPortBuilderService,
            ITransportManagerBuilderService transportManagerBuilderService,
            ITransportTypeBuilderService transportTypeBuilderService)
        {
            FieldFunctionBuilderService = fieldFunctionBuilderService;
            FieldIOBuilderService = fieldIOBuilderService;
            LocationManagerBuilderService = locationManagerBuilderService;
            NatsPortBuilderService = natsPortBuilderService;
            TransportManagerBuilderService = transportManagerBuilderService;
            TransportTypeBuilderService = transportTypeBuilderService;
        }

        public IFieldFunctionBuilderService FieldFunctionBuilderService { get; }
        public IFieldIOBuilderService FieldIOBuilderService { get; }
        public ILocationManagerBuilderService LocationManagerBuilderService { get; }
        public INatsPortBuilderService NatsPortBuilderService { get; }
        public ITransportManagerBuilderService TransportManagerBuilderService { get; }
        public ITransportTypeBuilderService TransportTypeBuilderService { get; }

        public void Execute()
        {
            //Any build step logic using any of the services above
            //Or any of your own registered services
        }
    }
}
