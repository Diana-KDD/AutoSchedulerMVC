namespace AutoSchedulerMVC.Services
{
    public interface IBackgroundTaskQueue
    {
        void Enqueue(Guid taskId);
        bool TryDequeue(out Guid taskId);
    }
}
