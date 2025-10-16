using EtriccAbstractions.Core.TiliaLightConfiguration;

namespace CancenAndRestartTransports.Templates.Worker
{
    public class WorkerTemplateTiliaLightConfigurator : ITiliaLightConfigurator<WorkerTemplate>
    {
        private ITiliaLightConfiguratorParameters _parameters;
        public WorkerTemplateTiliaLightConfigurator()
        {
            _parameters = new TiliaLightConfiguratorParameters("workerName", "workerDescription", "DEFAULT");
        }

        public ITiliaLightConfiguratorParameters Parameters => _parameters;
    }
}
