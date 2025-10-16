using CancenAndRestartTransports.Templates.Worker.WorkerAttachedBuildStepProvider.BuildSteps;
using EtriccAbstractions.Builder.Core.Configuration;
using EtriccAbstractions.Builder.Core.Injection;
using System.Collections.Generic;

namespace CancenAndRestartTransports.Templates.Worker.WorkerAttachedBuildStepProvider
{
    public class WorkerTemplateBuildStepProvider : BuildStepProvider<WorkerTemplate>
    {
        public WorkerTemplateBuildStepProvider(IContainer container) : base(container)
        {
        }

        public override string Name => "WorkerTemplateAttachedBuildStepProvider";
        public override string Description => "A build step provider linked to the Worker: WorkerTemplate";

        public override IEnumerable<IBuildStep> Provide()
        {
            //Resolve registered build steps
            yield return Resolve<WorkerTemplateBuildStep>();
        }
    }
}
