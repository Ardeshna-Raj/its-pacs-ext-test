using CancenAndRestartTransports.Templates.Worker.WorkerAttachedBuildStepProvider.BuildSteps;
using EtriccAbstractions.Builder.Core.Configuration;
using EtriccAbstractions.Builder.Core.Injection;

namespace CancenAndRestartTransports.Templates.Worker.WorkerAttachedBuildStepProvider
{
    public class WorkerTemplateBuildStepCondigurator : IBuildStepProviderConfigurator<WorkerTemplateBuildStepProvider>
    {
        public void Configure(IContainerBuilder builder)
        {
            //Register build steps and your own custom services
            builder.RegisterSingleton<WorkerTemplateBuildStep>();
        }
    }
}
