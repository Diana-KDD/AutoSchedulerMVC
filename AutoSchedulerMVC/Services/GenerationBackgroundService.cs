
namespace AutoSchedulerMVC.Services
{
    public class GenerationBackgroundService : BackgroundService
    {
        private readonly IBackgroundTaskQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;

        public GenerationBackgroundService(
            IBackgroundTaskQueue queue,
            IServiceScopeFactory scopeFactory)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_queue.TryDequeue(out var taskId))
                {
                    // здесь генерация
                    //Создаем область видимости
                    using var scope = _scopeFactory.CreateScope();
                    //Подключаем генератор
                    var generator = scope.ServiceProvider.GetRequiredService<IGenerationService>();
                    await generator.RunAsync(taskId, stoppingToken);
                }
                else
                {
                    await Task.Delay(1000, stoppingToken); // подождать секунду
                }
            }
        }
    }
}
