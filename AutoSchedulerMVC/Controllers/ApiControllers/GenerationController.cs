using AutoSchedulerMVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoSchedulerMVC.Controllers.ApiControllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class GenerationController : ControllerBase
    {
        private readonly IBackgroundTaskQueue _backgroundQueue;
        private readonly TaskStateStore _stateStore;
        private readonly GenerationCancellationStore _cancellationStore;
        public GenerationController(IBackgroundTaskQueue backgroundQueue, TaskStateStore taskState, GenerationCancellationStore cancellationStore)
        {
            _backgroundQueue = backgroundQueue;
            _stateStore = taskState;
            _cancellationStore = cancellationStore;
        }
        // POST: api/Generation/stage1/start-generation
        [HttpPost("stage1/start-generation")]
        public ActionResult StartGeneration()
        {
            var taskId = Guid.NewGuid();
            _stateStore.Create(taskId);
            // Поместить задачу в фоновую очередь
            _backgroundQueue.Enqueue(taskId);

            // Фронтенд использует taskId для опроса
            return Accepted(new { taskId, message = "Генерация запущена" });
        }

        // GET: api/Generation/stage1/generation-status/{taskId}
        [HttpGet("stage1/generation-status/{taskId}")]
        public IActionResult GetStatus(Guid taskId)
        {
            var state = _stateStore.Get(taskId);
            if (state == null)
                return NotFound(new { message = "Задача не найдена" });

            return Ok(new
            {
                status = state.Status,
                progress = state.Progress,
                result = state.Result,
                error = state.Error
            });
        }
        // POST: api/Generation/stage1/cancel/{taskId}
        [HttpPost("stage1/cancel/{taskId}")]
        public IActionResult Cancel(Guid taskId)
        {
            var cancelled = _cancellationStore.Cancel(taskId);
            if (!cancelled)
                return NotFound(new { message = "Задача не найдена или уже завершена" });

            return Ok(new { message = "Генерация отменена" });
        }
    }
}
