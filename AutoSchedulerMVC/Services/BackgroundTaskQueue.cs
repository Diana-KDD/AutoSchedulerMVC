
using System.Collections.Concurrent;

namespace AutoSchedulerMVC.Services
{
    public class BackgroundTaskQueue : IBackgroundTaskQueue
    {
        private readonly ConcurrentQueue<Guid> _queue = new();

        public void Enqueue(Guid taskId)
        {
            _queue.Enqueue(taskId);
        }

        public bool TryDequeue(out Guid taskId)
        {
            return _queue.TryDequeue(out taskId);
        }
    }
}
