using EtriccAbstractions.Builder.Core.Configuration;
using EtriccAbstractions.Builder.Domains.IO;
using EtriccAbstractions.Builder.Domains.Location;
using EtriccAbstractions.Builder.Domains.Nats;
using EtriccAbstractions.Builder.Domains.Schedule;
using EtriccAbstractions.Builder.Domains.Transport;
using EtriccAbstractions.Builder.Domains.TransportTypes;

namespace CancenAndRestartTransports.Templates.BuildStepProvider.BuildSteps
{
    public class StandaloneTemplateBuildStep : IBuildStep
    {
        private readonly IFieldFunctionBuilderService _fieldFunctionBuilderService;
        private readonly IFieldIOBuilderService _fieldIOBuilderService;
        private readonly ILocationManagerBuilderService _locationManagerBuilderService;
        private readonly INatsPortBuilderService _natsPortBuilderService;
        private readonly ITransportManagerBuilderService _transportManagerBuilderService;
        private readonly ITransportTypeBuilderService _transportTypeBuilderService;
        private readonly IScheduleService _scheduleService;

        public StandaloneTemplateBuildStep(IFieldFunctionBuilderService fieldFunctionBuilderService,
            IFieldIOBuilderService fieldIOBuilderService,
            ILocationManagerBuilderService locationManagerBuilderService,
            INatsPortBuilderService natsPortBuilderService,
            ITransportManagerBuilderService transportManagerBuilderService,
            ITransportTypeBuilderService transportTypeBuilderService,
            IScheduleService scheduleService)
        {
            _fieldFunctionBuilderService = fieldFunctionBuilderService;
            _fieldIOBuilderService = fieldIOBuilderService;
            _locationManagerBuilderService = locationManagerBuilderService;
            _natsPortBuilderService = natsPortBuilderService;
            _transportManagerBuilderService = transportManagerBuilderService;
            _transportTypeBuilderService = transportTypeBuilderService;
            _scheduleService = scheduleService;
        }

        public void Execute()
        {
            //Any build step logic using any of the services above
            //Or any of your own registered services
        }
    }
}
