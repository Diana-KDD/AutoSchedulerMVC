using System.Collections.Concurrent;

namespace AutoSchedulerMVC.Services
{
    public class TaskState
    {
        // Pending, Running, Completed, Failed
        public string Status { get; set; } = "Pending";
        public int Progress { get; set; }
        public object? Result { get; set; }
        public string? Error { get; set; }
    }

    public class TaskStateStore
    {
        private readonly ConcurrentDictionary<Guid, TaskState> _states = new();

        public void Create(Guid taskId)
        {
            _states[taskId] = new TaskState { Status = "Pending" };
        }

        public void SetRunning(Guid taskId)
        {
            if (_states.TryGetValue(taskId, out var state))
                state.Status = "Running";
        }

        public void SetProgress(Guid taskId, int progress)
        {
            if (_states.TryGetValue(taskId, out var state))
                state.Progress = progress;
        }

        public void SetCompleted(Guid taskId, object result)
        {
            if (_states.TryGetValue(taskId, out var state))
            {
                state.Status = "Completed";
                state.Result = result;
            }
        }

        public void SetFailed(Guid taskId, string error)
        {
            if (_states.TryGetValue(taskId, out var state))
            {
                state.Status = "Failed";
                state.Error = error;
            }
        }

        public void SetCancelled(Guid taskId)
        {
            if (_states.TryGetValue(taskId, out var state))
            {
                state.Status = "Cancelled";
            }
        }

        public TaskState? Get(Guid taskId)
        {
            _states.TryGetValue(taskId, out var state);
            return state;
        }
    }
}
