using CancenAndRestartTransports.Templates.BuildStepProvider.BuildSteps;
using EtriccAbstractions.Builder.Core.Configuration;
using EtriccAbstractions.Builder.Core.Injection;

namespace CancenAndRestartTransports.Templates.BuildStepProvider
{
    public class CustomStandaloneBuildStepCondigurator : IBuildStepProviderConfigurator<CustomStandaloneBuildStepProvider>
    {
        public void Configure(IContainerBuilder builder)
        {
            //Register build steps and your own custom services
            builder.RegisterSingleton<StandaloneTemplateBuildStep>();
        }
    }
}
