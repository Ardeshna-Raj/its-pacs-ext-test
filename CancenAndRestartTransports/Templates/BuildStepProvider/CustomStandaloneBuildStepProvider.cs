using CancenAndRestartTransports.Templates.BuildStepProvider.BuildSteps;
using EtriccAbstractions.Builder.Core.Configuration;
using EtriccAbstractions.Builder.Core.Injection;
using System.Collections.Generic;

namespace CancenAndRestartTransports.Templates.BuildStepProvider
{
    public class CustomStandaloneBuildStepProvider : StandaloneBuildStepProvider
    {
        public CustomStandaloneBuildStepProvider(IContainer container) : base(container)
        {
            //configure parameters
            _parameters = new TiliaLightBuildStepParameters();
        }

        public override string Name => "CustomStandaloneBuildStepProvider";
        public override string Description => "A standalone build step provider";

        private ITiliaLightBuildStepParameters _parameters;
        public override ITiliaLightBuildStepParameters Parameters => _parameters;

        public override IEnumerable<IBuildStep> Provide()
        {
            //Resolve registered build steps
            yield return Resolve<StandaloneTemplateBuildStep>();
        }
    }
}
