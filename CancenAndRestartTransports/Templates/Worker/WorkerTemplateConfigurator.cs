using CancenAndRestartTransports.Templates.Worker.Services;
using CancenAndRestartTransports.Templates.Worker.WorkerAttachedCustomActions;
using EtriccAbstractions.Core.Injection;
using EtriccAbstractions.Core.Repeater;
using EtriccAbstractions.Core.Worker;

namespace CancenAndRestartTransports.Templates.Worker
{
    public class WorkerTemplateConfigurator : IWorkerConfigurator<WorkerTemplate>
    {
        public void Configure(IWorkerContainerBuilder<WorkerTemplate> workerContainerBuilder)
        {
            workerContainerBuilder.RegisterSingleton<IRepeatAction, LogLocationCountRepeatAction>();
            workerContainerBuilder.RegisterSingleton<ITiliaLightInteractionService, TiliaLightInteractionService>();
            workerContainerBuilder.RegisterSingleton<IEtriccInteractionService, EtriccInteractionService>();

            workerContainerBuilder.RegisterSingleton<ICustomActionCustomService, CustomActionCustomService>();
            workerContainerBuilder.RegisterSingleton<ApplicationCustomAction>();
            workerContainerBuilder.RegisterSingleton<ApplicationCustomJsonAction>();
        }

        public void Initialize(IInitializeContainer container)
        {

        }
    }
}
