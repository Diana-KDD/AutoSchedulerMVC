using System.Collections.Concurrent;

namespace AutoSchedulerMVC.Services
{
    public class GenerationCancellationStore
    {
        private readonly ConcurrentDictionary<Guid, CancellationTokenSource> _sources = new();

        public void Register(Guid taskId, CancellationTokenSource cts)
        {
            _sources[taskId] = cts;
        }

        public bool Cancel(Guid taskId)
        {
            if (_sources.TryGetValue(taskId, out var cts))
            {
                cts.Cancel();
                return true;
            }
            return false;
        }

        public void Remove(Guid taskId)
        {
            if (_sources.TryRemove(taskId, out var cts))
                cts.Dispose();
        }
    }
}
