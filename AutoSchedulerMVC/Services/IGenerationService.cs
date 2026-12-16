namespace AutoSchedulerMVC.Services
{
    public interface IGenerationService
    {
        Task RunAsync(Guid taskId, CancellationToken ct);
    }
}
