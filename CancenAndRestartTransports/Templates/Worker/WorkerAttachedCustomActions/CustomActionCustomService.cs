namespace CancenAndRestartTransports.Templates.Worker.WorkerAttachedCustomActions
{
    public interface ICustomActionCustomService
    {
        string GetCustomServiceMessage();
    }

    public class CustomActionCustomService : ICustomActionCustomService
    {
        public string GetCustomServiceMessage()
        {
            return "this is a message from the custom action application";
        }
    }
}
